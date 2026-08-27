<?php
declare(strict_types=1);
header('Content-Type: application/json; charset=utf-8');
header('Cache-Control: no-store');

$cfg = require '/etc/orphea/license.php';
$pdo = new PDO('mysql:host='.$cfg['db_host'].';dbname='.$cfg['db_name'].';charset=utf8mb4', $cfg['db_user'], $cfg['db_pass'], [
    PDO::ATTR_ERRMODE => PDO::ERRMODE_EXCEPTION,
    PDO::ATTR_DEFAULT_FETCH_MODE => PDO::FETCH_ASSOC,
]);

function reply(int $status, array $data): void { http_response_code($status); echo json_encode($data, JSON_UNESCAPED_UNICODE|JSON_UNESCAPED_SLASHES); exit; }
function body(): array { $v=json_decode((string)file_get_contents('php://input'),true); return is_array($v)?$v:[]; }
function b64u(string $v): string { return rtrim(strtr(base64_encode($v), '+/', '-_'), '='); }
function token(array $payload, string $key): string { $p=b64u(json_encode($payload,JSON_UNESCAPED_SLASHES)); return $p.'.'.b64u(hash_hmac('sha256',$p,$key,true)); }
function tokenPayload(string $value, string $key): ?array {
    $parts=explode('.',$value);if(count($parts)!==2)return null;
    [$payload,$signature]=$parts;$expected=b64u(hash_hmac('sha256',$payload,$key,true));
    if(!hash_equals($expected,$signature))return null;
    $decoded=base64_decode(strtr($payload,'-_','+/').str_repeat('=',(4-strlen($payload)%4)%4),true);
    $data=json_decode((string)$decoded,true);return is_array($data)?$data:null;
}
function audit(PDO $db, ?int $license, ?int $device, string $event, array $details=[]): void {
    $q=$db->prepare('INSERT INTO license_audit_log(license_id,device_id,event_type,remote_ip,details_json) VALUES(?,?,?,?,?)');
    $q->execute([$license,$device,$event,$_SERVER['REMOTE_ADDR']??null,json_encode($details,JSON_UNESCAPED_UNICODE)]);
}
function envFile(string $path): array { $out=[]; foreach(@file($path,FILE_IGNORE_NEW_LINES|FILE_SKIP_EMPTY_LINES)?:[] as $line){ if($line===''||$line[0]==='#'||strpos($line,'=')===false)continue; [$k,$v]=explode('=',$line,2);$out[trim($k)]=trim($v," \t\n\r\0\x0B\"'"); } return $out; }
function httpJson(string $url, array $headers): array {
    $c=curl_init($url);curl_setopt_array($c,[CURLOPT_RETURNTRANSFER=>true,CURLOPT_HTTPHEADER=>$headers,CURLOPT_TIMEOUT=>10]);$raw=curl_exec($c);$code=(int)curl_getinfo($c,CURLINFO_HTTP_CODE);curl_close($c);return [$code,json_decode((string)$raw,true)];
}
function requireSuperadmin(): string {
    $auth=$_SERVER['HTTP_AUTHORIZATION']??''; if(stripos($auth,'Bearer ')!==0)reply(401,['ok'=>false,'error'=>'unauthorized']);
    $jwt=substr($auth,7);
    [$localCode,$local]=httpJson('http://127.0.0.1/apicls/api_cls.php?action=panelAdminSession',['Authorization: Bearer '.$jwt,'X-Panel-Session: '.$jwt]);
    if($localCode===200&&is_array($local)&&!empty($local['authenticated'])&&(($local['user']['role']??'')==='super_admin'))return 'panel:'.($local['user']['username']??'admin');
    $env=envFile('/var/www/html/admin/admin-src/.env.production');
    $url=$env['VITE_SUPABASE_URL']??'';$key=$env['VITE_SUPABASE_PUBLISHABLE_KEY']??'';if(!$url||!$key)reply(503,['ok'=>false,'error'=>'auth_not_configured']);
    [$code,$user]=httpJson(rtrim($url,'/').'/auth/v1/user',['apikey: '.$key,'Authorization: Bearer '.$jwt]);
    if($code!==200||empty($user['id']))reply(401,['ok'=>false,'error'=>'invalid_session']);
    $rolesUrl=rtrim($url,'/').'/rest/v1/user_roles?select=role&user_id=eq.'.rawurlencode($user['id']).'&role=eq.superadmin';
    [$roleCode,$roles]=httpJson($rolesUrl,['apikey: '.$key,'Authorization: Bearer '.$jwt]);
    if($roleCode!==200||!is_array($roles)||count($roles)===0)reply(403,['ok'=>false,'error'=>'superadmin_required']);
    return $user['id'];
}
function normalizedKey(string $key): string { return strtoupper(trim($key)); }
function signRelease(string $version, string $channel, string $sha, int $size): string {
    $private=@file_get_contents('/etc/orphea/update_private.pem');
    if($private===false||$private==='')throw new RuntimeException('release_signing_key_unavailable');
    $canonical=$version.'|'.$channel.'|'.strtolower($sha).'|'.$size;$signature='';
    if(!openssl_sign($canonical,$signature,$private,OPENSSL_ALGO_SHA256))throw new RuntimeException('release_signing_failed');
    return base64_encode($signature);
}

$action=$_GET['action']??'';
try {
    if($action==='account-login'){
        $in=body();$deviceHash=strtolower(trim((string)($in['device_hash']??'')));$username=strtolower(trim((string)($in['username']??'')));$password=(string)($in['password']??'');
        if(!preg_match('/^[a-f0-9]{64}$/',$deviceHash)||$username===''||$password==='')reply(422,['ok'=>false,'error'=>'invalid_user_data']);
        $q=$pdo->prepare('SELECT u.*,l.status license_status,l.expires_at,l.max_devices,l.license_last4 FROM license_users u JOIN licenses l ON l.id=u.license_id WHERE u.username=?');$q->execute([$username]);$user=null;foreach($q->fetchAll() as $candidate){if(password_verify($password,$candidate['password_hash'])){$user=$candidate;break;}}
        if(!$user){audit($pdo,null,null,'login_failed',['username'=>$username]);reply(401,['ok'=>false,'error'=>'invalid_credentials']);}
        if($user['status']!=='active')reply(403,['ok'=>false,'error'=>'user_blocked']);if($user['license_status']!=='active')reply(403,['ok'=>false,'error'=>'license_'.$user['license_status']]);if($user['expires_at']!==null&&strtotime($user['expires_at'])<time()){$pdo->prepare("UPDATE licenses SET status='expired' WHERE id=?")->execute([$user['license_id']]);reply(403,['ok'=>false,'error'=>'license_expired']);}
        $pdo->beginTransaction();$q=$pdo->prepare('SELECT * FROM license_devices WHERE license_id=? AND device_hash=? LIMIT 1 FOR UPDATE');$q->execute([(int)$user['license_id'],$deviceHash]);$dev=$q->fetch();
        if($dev&&$dev['revoked_at']!==null){$pdo->rollBack();reply(403,['ok'=>false,'error'=>'device_revoked']);}
        if(!$dev){$q=$pdo->prepare('SELECT COUNT(*) FROM license_devices WHERE license_id=? AND revoked_at IS NULL');$q->execute([(int)$user['license_id']]);if((int)$q->fetchColumn()>=(int)$user['max_devices']){$pdo->rollBack();reply(409,['ok'=>false,'error'=>'device_limit_reached']);}$q=$pdo->prepare('INSERT INTO license_devices(license_id,device_hash,device_name,app_version) VALUES(?,?,?,?)');$q->execute([(int)$user['license_id'],$deviceHash,substr((string)($in['device_name']??''),0,190),substr((string)($in['app_version']??''),0,40)]);$deviceId=(int)$pdo->lastInsertId();}else{$deviceId=(int)$dev['id'];$pdo->prepare('UPDATE license_devices SET last_seen_at=NOW(),device_name=?,app_version=? WHERE id=?')->execute([substr((string)($in['device_name']??''),0,190),substr((string)($in['app_version']??''),0,40),$deviceId]);}
        $pdo->prepare('UPDATE license_users SET last_login_at=NOW() WHERE id=?')->execute([(int)$user['id']]);$pdo->commit();$until=time()+((int)$cfg['offline_hours']*3600);$licensePayload=['lid'=>(int)$user['license_id'],'did'=>$deviceId,'dh'=>$deviceHash,'exp'=>$until,'product'=>'orphea-core'];$authPayload=['lid'=>(int)$user['license_id'],'did'=>$deviceId,'uid'=>(int)$user['id'],'dh'=>$deviceHash,'exp'=>$until,'product'=>'orphea-core-user'];$editors=array_values(array_filter(explode(',',(string)$user['allowed_editors'])));
        audit($pdo,(int)$user['license_id'],$deviceId,'user_login',['username'=>$username,'role'=>$user['role'],'flow'=>'account_first']);reply(200,['ok'=>true,'session_token'=>token($licensePayload,$cfg['signing_key']),'offline_until'=>gmdate('c',$until),'expires_at'=>$user['expires_at'],'max_devices'=>(int)$user['max_devices'],'license_hint'=>$user['license_last4'],'auth_token'=>token($authPayload,$cfg['signing_key']),'auth_until'=>gmdate('c',$until),'user'=>['username'=>$user['username'],'display_name'=>$user['display_name'],'role'=>$user['role'],'allowed_editors'=>$editors]]);
    }
    if($action==='activate'){
        $in=body();$licenseKey=normalizedKey((string)($in['license_key']??''));$deviceHash=strtolower(trim((string)($in['device_hash']??'')));
        if(strlen($licenseKey)<16||!preg_match('/^[a-f0-9]{64}$/',$deviceHash))reply(422,['ok'=>false,'error'=>'invalid_request']);
        $q=$pdo->prepare('SELECT * FROM licenses WHERE license_hash=? LIMIT 1');$q->execute([hash('sha256',$licenseKey)]);$lic=$q->fetch();
        if(!$lic){audit($pdo,null,null,'activation_invalid_key');reply(404,['ok'=>false,'error'=>'invalid_license']);}
        if($lic['status']!=='active')reply(403,['ok'=>false,'error'=>'license_'.$lic['status']]);
        if($lic['expires_at']!==null && strtotime($lic['expires_at'])<time()){ $pdo->prepare("UPDATE licenses SET status='expired' WHERE id=?")->execute([$lic['id']]);reply(403,['ok'=>false,'error'=>'license_expired']); }
        $pdo->beginTransaction();
        $q=$pdo->prepare('SELECT * FROM license_devices WHERE license_id=? AND device_hash=? LIMIT 1 FOR UPDATE');$q->execute([$lic['id'],$deviceHash]);$dev=$q->fetch();
        if($dev && $dev['revoked_at']!==null){$pdo->rollBack();reply(403,['ok'=>false,'error'=>'device_revoked']);}
        if(!$dev){$q=$pdo->prepare('SELECT COUNT(*) FROM license_devices WHERE license_id=? AND revoked_at IS NULL');$q->execute([$lic['id']]);if((int)$q->fetchColumn()>=(int)$lic['max_devices']){$pdo->rollBack();reply(409,['ok'=>false,'error'=>'device_limit_reached','max_devices'=>(int)$lic['max_devices']]);}$q=$pdo->prepare('INSERT INTO license_devices(license_id,device_hash,device_name,app_version) VALUES(?,?,?,?)');$q->execute([$lic['id'],$deviceHash,substr((string)($in['device_name']??''),0,190),substr((string)($in['app_version']??''),0,40)]);$deviceId=(int)$pdo->lastInsertId();}else{$deviceId=(int)$dev['id'];$pdo->prepare('UPDATE license_devices SET last_seen_at=NOW(),device_name=?,app_version=? WHERE id=?')->execute([substr((string)($in['device_name']??''),0,190),substr((string)($in['app_version']??''),0,40),$deviceId]);}
        $pdo->commit();$offline=time()+((int)$cfg['offline_hours']*3600);$payload=['lid'=>(int)$lic['id'],'did'=>$deviceId,'dh'=>$deviceHash,'exp'=>$offline,'product'=>'orphea-core'];audit($pdo,(int)$lic['id'],$deviceId,'activated');reply(200,['ok'=>true,'session_token'=>token($payload,$cfg['signing_key']),'expires_at'=>$lic['expires_at'],'offline_until'=>gmdate('c',$offline),'max_devices'=>(int)$lic['max_devices']]);
    }
    if($action==='refresh'){
        $in=body();$session=(string)($in['session_token']??'');$deviceHash=strtolower(trim((string)($in['device_hash']??'')));
        $old=tokenPayload($session,$cfg['signing_key']);
        if(!$old||($old['product']??'')!=='orphea-core'||!hash_equals((string)($old['dh']??''),$deviceHash))reply(401,['ok'=>false,'error'=>'invalid_session']);
        $q=$pdo->prepare('SELECT l.*,d.id device_id,d.revoked_at FROM licenses l JOIN license_devices d ON d.license_id=l.id WHERE l.id=? AND d.id=? AND d.device_hash=? LIMIT 1');
        $q->execute([(int)($old['lid']??0),(int)($old['did']??0),$deviceHash]);$row=$q->fetch();
        if(!$row)reply(401,['ok'=>false,'error'=>'invalid_session']);
        if($row['revoked_at']!==null)reply(403,['ok'=>false,'error'=>'device_revoked']);
        if($row['status']!=='active')reply(403,['ok'=>false,'error'=>'license_'.$row['status']]);
        if($row['expires_at']!==null&&strtotime($row['expires_at'])<time()){$pdo->prepare("UPDATE licenses SET status='expired' WHERE id=?")->execute([$row['id']]);reply(403,['ok'=>false,'error'=>'license_expired']);}
        $pdo->prepare('UPDATE license_devices SET last_seen_at=NOW(),app_version=? WHERE id=?')->execute([substr((string)($in['app_version']??''),0,40),(int)$row['device_id']]);
        $offline=time()+((int)$cfg['offline_hours']*3600);$payload=['lid'=>(int)$row['id'],'did'=>(int)$row['device_id'],'dh'=>$deviceHash,'exp'=>$offline,'product'=>'orphea-core'];
        audit($pdo,(int)$row['id'],(int)$row['device_id'],'refreshed');reply(200,['ok'=>true,'session_token'=>token($payload,$cfg['signing_key']),'expires_at'=>$row['expires_at'],'offline_until'=>gmdate('c',$offline),'max_devices'=>(int)$row['max_devices']]);
    }
    if($action==='login'){
        $in=body();$session=(string)($in['session_token']??'');$deviceHash=strtolower(trim((string)($in['device_hash']??'')));$username=strtolower(trim((string)($in['username']??'')));$password=(string)($in['password']??'');
        $old=tokenPayload($session,$cfg['signing_key']);if(!$old||($old['product']??'')!=='orphea-core'||!hash_equals((string)($old['dh']??''),$deviceHash))reply(401,['ok'=>false,'error'=>'invalid_session']);
        $q=$pdo->prepare('SELECT u.*,l.status license_status,l.expires_at,d.revoked_at FROM license_users u JOIN licenses l ON l.id=u.license_id JOIN license_devices d ON d.license_id=l.id WHERE u.license_id=? AND u.username=? AND d.id=? AND d.device_hash=? LIMIT 1');
        $q->execute([(int)($old['lid']??0),$username,(int)($old['did']??0),$deviceHash]);$user=$q->fetch();
        if(!$user||!password_verify($password,$user['password_hash'])){audit($pdo,(int)($old['lid']??0),(int)($old['did']??0),'login_failed',['username'=>$username]);reply(401,['ok'=>false,'error'=>'invalid_credentials']);}
        if($user['status']!=='active')reply(403,['ok'=>false,'error'=>'user_blocked']);if($user['revoked_at']!==null)reply(403,['ok'=>false,'error'=>'device_revoked']);if($user['license_status']!=='active')reply(403,['ok'=>false,'error'=>'license_'.$user['license_status']]);if($user['expires_at']!==null&&strtotime($user['expires_at'])<time())reply(403,['ok'=>false,'error'=>'license_expired']);
        $authUntil=time()+((int)$cfg['offline_hours']*3600);$payload=['lid'=>(int)$user['license_id'],'did'=>(int)($old['did']??0),'uid'=>(int)$user['id'],'dh'=>$deviceHash,'exp'=>$authUntil,'product'=>'orphea-core-user'];
		$editors=array_values(array_filter(explode(',',(string)$user['allowed_editors'])));$pdo->prepare('UPDATE license_users SET last_login_at=NOW() WHERE id=?')->execute([$user['id']]);audit($pdo,(int)$user['license_id'],(int)($old['did']??0),'user_login',['username'=>$username,'role'=>$user['role']]);reply(200,['ok'=>true,'auth_token'=>token($payload,$cfg['signing_key']),'auth_until'=>gmdate('c',$authUntil),'user'=>['username'=>$user['username'],'display_name'=>$user['display_name'],'role'=>$user['role'],'allowed_editors'=>$editors]]);
    }
    if($action==='session-refresh'){
        $in=body();$auth=(string)($in['auth_token']??'');$deviceHash=strtolower(trim((string)($in['device_hash']??'')));$old=tokenPayload($auth,$cfg['signing_key']);
        if(!$old||($old['product']??'')!=='orphea-core-user'||!hash_equals((string)($old['dh']??''),$deviceHash))reply(401,['ok'=>false,'error'=>'invalid_user_session']);
        $q=$pdo->prepare('SELECT u.id,u.username,u.display_name,u.status,u.role,u.allowed_editors,l.status license_status,l.expires_at,l.max_devices,l.license_last4,d.revoked_at FROM license_users u JOIN licenses l ON l.id=u.license_id JOIN license_devices d ON d.id=? AND d.license_id=l.id WHERE u.id=? AND u.license_id=? AND d.device_hash=? LIMIT 1');$q->execute([(int)($old['did']??0),(int)($old['uid']??0),(int)($old['lid']??0),$deviceHash]);$user=$q->fetch();
        if(!$user)reply(401,['ok'=>false,'error'=>'invalid_user_session']);if($user['status']!=='active')reply(403,['ok'=>false,'error'=>'user_blocked']);if($user['revoked_at']!==null)reply(403,['ok'=>false,'error'=>'device_revoked']);if($user['license_status']!=='active')reply(403,['ok'=>false,'error'=>'license_'.$user['license_status']]);if($user['expires_at']!==null&&strtotime($user['expires_at'])<time())reply(403,['ok'=>false,'error'=>'license_expired']);
        $authUntil=time()+((int)$cfg['offline_hours']*3600);$payload=['lid'=>(int)($old['lid']??0),'did'=>(int)($old['did']??0),'uid'=>(int)$user['id'],'dh'=>$deviceHash,'exp'=>$authUntil,'product'=>'orphea-core-user'];$licensePayload=['lid'=>(int)($old['lid']??0),'did'=>(int)($old['did']??0),'dh'=>$deviceHash,'exp'=>$authUntil,'product'=>'orphea-core'];$editors=array_values(array_filter(explode(',',(string)$user['allowed_editors'])));reply(200,['ok'=>true,'session_token'=>token($licensePayload,$cfg['signing_key']),'offline_until'=>gmdate('c',$authUntil),'expires_at'=>$user['expires_at'],'max_devices'=>(int)$user['max_devices'],'license_hint'=>$user['license_last4'],'auth_token'=>token($payload,$cfg['signing_key']),'auth_until'=>gmdate('c',$authUntil),'user'=>['username'=>$user['username'],'display_name'=>$user['display_name'],'role'=>$user['role'],'allowed_editors'=>$editors]]);
    }
    if($action==='user-audit'){
        $in=body();$auth=(string)($in['auth_token']??'');$deviceHash=strtolower(trim((string)($in['device_hash']??'')));$old=tokenPayload($auth,$cfg['signing_key']);
        if(!$old||($old['product']??'')!=='orphea-core-user'||!hash_equals((string)($old['dh']??''),$deviceHash))reply(401,['ok'=>false,'error'=>'invalid_user_session']);
        $allowed=['save_all','elements_import','elements_clone','elements_delete','open_task','open_gshop','open_npcgen'];$event=(string)($in['event_type']??'');if(!in_array($event,$allowed,true))reply(422,['ok'=>false,'error'=>'invalid_event']);
        $details=is_array($in['details']??null)?$in['details']:[];$details=['user_id'=>(int)($old['uid']??0),'username_action'=>$event]+array_slice($details,0,10,true);audit($pdo,(int)($old['lid']??0),(int)($old['did']??0),'app_'.$event,$details);reply(200,['ok'=>true]);
    }
    if($action==='update-check'){
        $in=body();$auth=(string)($in['auth_token']??'');$deviceHash=strtolower(trim((string)($in['device_hash']??'')));$current=trim((string)($in['current_version']??'0.0.0'));$channel=(string)($in['channel']??'stable');
        if(!in_array($channel,['stable','beta'],true))$channel='stable';
        $old=tokenPayload($auth,$cfg['signing_key']);
        if(!$old||($old['product']??'')!=='orphea-core-user'||!hash_equals((string)($old['dh']??''),$deviceHash))reply(401,['ok'=>false,'error'=>'invalid_user_session']);
        $q=$pdo->prepare('SELECT u.status,l.status license_status,l.expires_at,d.revoked_at FROM license_users u JOIN licenses l ON l.id=u.license_id JOIN license_devices d ON d.id=? AND d.license_id=l.id WHERE u.id=? AND u.license_id=? AND d.device_hash=? LIMIT 1');
        $q->execute([(int)($old['did']??0),(int)($old['uid']??0),(int)($old['lid']??0),$deviceHash]);$access=$q->fetch();
        if(!$access||$access['status']!=='active'||$access['license_status']!=='active'||$access['revoked_at']!==null||($access['expires_at']!==null&&strtotime($access['expires_at'])<time()))reply(403,['ok'=>false,'error'=>'access_revoked']);
        $q=$pdo->prepare('SELECT id,version,channel,file_name,download_url,sha256,file_size,signature,changelog,mandatory,created_at FROM orphea_releases WHERE channel=? AND published=1 AND signature<>\'\' ORDER BY created_at DESC,id DESC LIMIT 1');$q->execute([$channel]);$release=$q->fetch();
        if(!$release)reply(200,['ok'=>true,'update_available'=>false,'current_version'=>$current]);
        $available=version_compare((string)$release['version'],$current,'>');$release['file_size']=(int)$release['file_size'];$release['mandatory']=(bool)$release['mandatory'];
        reply(200,['ok'=>true,'update_available'=>$available,'current_version'=>$current,'release'=>$available?$release:null]);
    }
    if($action==='release-notes'){
        $in=body();$auth=(string)($in['auth_token']??'');$deviceHash=strtolower(trim((string)($in['device_hash']??'')));$channel=(string)($in['channel']??'stable');
        if(!in_array($channel,['stable','beta'],true))$channel='stable';
        $old=tokenPayload($auth,$cfg['signing_key']);
        if(!$old||($old['product']??'')!=='orphea-core-user'||!hash_equals((string)($old['dh']??''),$deviceHash))reply(401,['ok'=>false,'error'=>'invalid_user_session']);
        $q=$pdo->prepare('SELECT u.status,l.status license_status,l.expires_at,d.revoked_at FROM license_users u JOIN licenses l ON l.id=u.license_id JOIN license_devices d ON d.id=? AND d.license_id=l.id WHERE u.id=? AND u.license_id=? AND d.device_hash=? LIMIT 1');
        $q->execute([(int)($old['did']??0),(int)($old['uid']??0),(int)($old['lid']??0),$deviceHash]);$access=$q->fetch();
        if(!$access||$access['status']!=='active'||$access['license_status']!=='active'||$access['revoked_at']!==null||($access['expires_at']!==null&&strtotime($access['expires_at'])<time()))reply(403,['ok'=>false,'error'=>'access_revoked']);
        $q=$pdo->prepare('SELECT version,channel,changelog,mandatory,created_at FROM orphea_releases WHERE channel=? AND published=1 AND signature<>\'\' ORDER BY created_at DESC,id DESC LIMIT 30');$q->execute([$channel]);$rows=$q->fetchAll();
        foreach($rows as &$row)$row['mandatory']=(bool)$row['mandatory'];unset($row);
        reply(200,['ok'=>true,'channel'=>$channel,'releases'=>$rows]);
    }
    if($action==='admin-release-upload'){
        requireSuperadmin();
        if(($_SERVER['REQUEST_METHOD']??'')!=='POST'||!isset($_FILES['package']))reply(422,['ok'=>false,'error'=>'package_required']);
        $file=$_FILES['package'];if(!is_array($file)||($file['error']??UPLOAD_ERR_NO_FILE)!==UPLOAD_ERR_OK)reply(422,['ok'=>false,'error'=>'upload_failed','upload_code'=>(int)($file['error']??-1)]);
        $version=trim((string)($_POST['version']??''));$channel=(string)($_POST['channel']??'stable');
        if(!preg_match('/^\d+(\.\d+){1,3}([-.][0-9A-Za-z.]+)?$/',$version)||!in_array($channel,['stable','beta'],true))reply(422,['ok'=>false,'error'=>'invalid_release']);
        $original=basename((string)($file['name']??''));if(strtolower(pathinfo($original,PATHINFO_EXTENSION))!=='zip')reply(422,['ok'=>false,'error'=>'zip_required']);
        $storage='/var/www/html/admin/downloads/orphea-core';if(!is_dir($storage)&&!mkdir($storage,0750,true))reply(500,['ok'=>false,'error'=>'storage_unavailable']);
        $safeVersion=preg_replace('/[^0-9A-Za-z._-]/','-',$version);$name='orphea-core-'.$safeVersion.'-'.$channel.'.zip';$target=$storage.'/'.$name;
        if(!move_uploaded_file((string)$file['tmp_name'],$target))reply(500,['ok'=>false,'error'=>'store_failed']);chmod($target,0644);
        $sha=hash_file('sha256',$target);$size=filesize($target);$url='https://admin.perfectworldold.com/admin/downloads/orphea-core/'.rawurlencode($name);$signature=signRelease($version,$channel,$sha,(int)$size);
        $values=[$version,$channel,$name,$url,$sha,$size,$signature,trim((string)($_POST['changelog']??''))?:null,!empty($_POST['mandatory'])?1:0,!isset($_POST['published'])||$_POST['published']!=='0'?1:0];
        $q=$pdo->prepare('INSERT INTO orphea_releases(version,channel,file_name,download_url,sha256,file_size,signature,changelog,mandatory,published) VALUES(?,?,?,?,?,?,?,?,?,?) ON DUPLICATE KEY UPDATE file_name=VALUES(file_name),download_url=VALUES(download_url),sha256=VALUES(sha256),file_size=VALUES(file_size),signature=VALUES(signature),changelog=VALUES(changelog),mandatory=VALUES(mandatory),published=VALUES(published),updated_at=NOW()');$q->execute($values);
        $id=(int)$pdo->lastInsertId();if($id===0){$q=$pdo->prepare('SELECT id FROM orphea_releases WHERE version=? AND channel=?');$q->execute([$version,$channel]);$id=(int)$q->fetchColumn();}
        reply(201,['ok'=>true,'id'=>$id,'release'=>['version'=>$version,'channel'=>$channel,'file_name'=>$name,'download_url'=>$url,'sha256'=>$sha,'file_size'=>(int)$size,'signature'=>$signature]]);
    }
    if($action==='admin-releases'){
        requireSuperadmin();$rows=$pdo->query('SELECT id,version,channel,file_name,download_url,sha256,file_size,signature,changelog,mandatory,published,created_at,updated_at FROM orphea_releases ORDER BY created_at DESC,id DESC')->fetchAll();reply(200,['ok'=>true,'releases'=>$rows]);
    }
    if($action==='admin-release-save'){
        requireSuperadmin();$in=body();$id=(int)($in['id']??0);$version=trim((string)($in['version']??''));$channel=(string)($in['channel']??'stable');$name=basename(trim((string)($in['file_name']??'')));$url=trim((string)($in['download_url']??''));$sha=strtolower(trim((string)($in['sha256']??'')));$size=max(0,(int)($in['file_size']??0));
        if(!preg_match('/^\d+(\.\d+){1,3}([-.][0-9A-Za-z.]+)?$/',$version)||!in_array($channel,['stable','beta'],true)||$name===''||!filter_var($url,FILTER_VALIDATE_URL)||!preg_match('/^[a-f0-9]{64}$/',$sha)||$size<1)reply(422,['ok'=>false,'error'=>'invalid_release']);
        $signature=signRelease($version,$channel,$sha,$size);$values=[$version,$channel,$name,$url,$sha,$size,$signature,trim((string)($in['changelog']??''))?:null,!empty($in['mandatory'])?1:0,!array_key_exists('published',$in)||!empty($in['published'])?1:0];
        if($id>0){$q=$pdo->prepare('UPDATE orphea_releases SET version=?,channel=?,file_name=?,download_url=?,sha256=?,file_size=?,signature=?,changelog=?,mandatory=?,published=? WHERE id=?');$values[]=$id;$q->execute($values);}else{$q=$pdo->prepare('INSERT INTO orphea_releases(version,channel,file_name,download_url,sha256,file_size,signature,changelog,mandatory,published) VALUES(?,?,?,?,?,?,?,?,?,?)');$q->execute($values);$id=(int)$pdo->lastInsertId();}
        reply(200,['ok'=>true,'id'=>$id]);
    }
    if($action==='admin-release-delete'){
        requireSuperadmin();$in=body();$id=(int)($in['id']??0);$q=$pdo->prepare('DELETE FROM orphea_releases WHERE id=?');$q->execute([$id]);reply(200,['ok'=>true,'deleted'=>$q->rowCount()]);
    }
    if($action==='admin-list'){
        requireSuperadmin();$rows=$pdo->query("SELECT l.*,(SELECT COUNT(*) FROM license_devices d WHERE d.license_id=l.id AND d.revoked_at IS NULL) devices_in_use FROM licenses l ORDER BY l.created_at DESC")->fetchAll();reply(200,['ok'=>true,'licenses'=>$rows]);
    }
    if($action==='admin-create'){
        requireSuperadmin();$in=body();$raw='ORPHEA-'.strtoupper(implode('-',str_split(bin2hex(random_bytes(12)),6)));$expires=empty($in['expires_at'])?null:date('Y-m-d H:i:s',strtotime((string)$in['expires_at']));$max=max(1,min(100,(int)($in['max_devices']??1)));$q=$pdo->prepare('INSERT INTO licenses(license_hash,license_last4,client_name,client_email,plan,status,expires_at,max_devices,notes) VALUES(?,?,?,?,?,?,?,?,?)');$q->execute([hash('sha256',$raw),substr($raw,-4),trim((string)($in['client_name']??'')),trim((string)($in['client_email']??''))?:null,(string)($in['plan']??'pro'),'active',$expires,$max,trim((string)($in['notes']??''))?:null]);$id=(int)$pdo->lastInsertId();audit($pdo,$id,null,'license_created');reply(201,['ok'=>true,'id'=>$id,'license_key'=>$raw]);
    }
	if($action==='admin-update'){
		requireSuperadmin();$in=body();$id=(int)($in['id']??0);if($id<1)reply(422,['ok'=>false,'error'=>'invalid_id']);
		$allowed=['active','suspended','revoked','expired'];$status=(string)($in['status']??'active');if(!in_array($status,$allowed,true))reply(422,['ok'=>false,'error'=>'invalid_status']);
		$expires=empty($in['expires_at'])?null:date('Y-m-d H:i:s',strtotime((string)$in['expires_at']));$max=max(1,min(100,(int)($in['max_devices']??1)));
		$q=$pdo->prepare('UPDATE licenses SET client_name=?,client_email=?,plan=?,status=?,expires_at=?,max_devices=?,notes=? WHERE id=?');
		$q->execute([trim((string)($in['client_name']??'')),trim((string)($in['client_email']??''))?:null,(string)($in['plan']??'pro'),$status,$expires,$max,trim((string)($in['notes']??''))?:null,$id]);
		if($q->rowCount()===0){$check=$pdo->prepare('SELECT 1 FROM licenses WHERE id=?');$check->execute([$id]);if(!$check->fetchColumn())reply(404,['ok'=>false,'error'=>'license_not_found']);}
		audit($pdo,$id,null,'license_updated',['status'=>$status,'max_devices'=>$max]);reply(200,['ok'=>true]);
	}
	if($action==='admin-regenerate-key'){
		requireSuperadmin();$in=body();$id=(int)($in['id']??0);if($id<1)reply(422,['ok'=>false,'error'=>'invalid_id']);
		$raw='ORPHEA-'.strtoupper(implode('-',str_split(bin2hex(random_bytes(12)),6)));
		$q=$pdo->prepare('UPDATE licenses SET license_hash=?,license_last4=? WHERE id=?');$q->execute([hash('sha256',$raw),substr($raw,-4),$id]);
		if($q->rowCount()===0)reply(404,['ok'=>false,'error'=>'license_not_found']);
		audit($pdo,$id,null,'license_key_regenerated');reply(200,['ok'=>true,'license_key'=>$raw]);
	}
	if($action==='admin-users'){
		requireSuperadmin();$rows=$pdo->query('SELECT u.id,u.license_id,u.username,u.display_name,u.status,u.role,u.allowed_editors,u.last_login_at,u.created_at,l.client_name,l.license_last4 FROM license_users u JOIN licenses l ON l.id=u.license_id ORDER BY u.created_at DESC')->fetchAll();foreach($rows as &$row)$row['allowed_editors']=array_values(array_filter(explode(',',(string)$row['allowed_editors'])));unset($row);reply(200,['ok'=>true,'users'=>$rows]);
	}
	if($action==='admin-user-create'){
		requireSuperadmin();$in=body();$licenseId=(int)($in['license_id']??0);$username=strtolower(trim((string)($in['username']??'')));$password=(string)($in['password']??'');$display=trim((string)($in['display_name']??''));$role=(string)($in['role']??'editor');$validEditors=['elements','task','gshop','npcgen'];$editors=array_values(array_intersect($validEditors,is_array($in['allowed_editors']??null)?$in['allowed_editors']:[]));
		if($licenseId<1||!preg_match('/^[a-z0-9._-]{3,80}$/',$username)||strlen($password)<8)reply(422,['ok'=>false,'error'=>'invalid_user_data']);
		if(!in_array($role,['administrator','editor','viewer'],true))reply(422,['ok'=>false,'error'=>'invalid_role']);if($role==='administrator')$editors=$validEditors;if($role==='viewer')$editors=[];
		$q=$pdo->prepare('SELECT 1 FROM license_users WHERE username=? LIMIT 1');$q->execute([$username]);if($q->fetchColumn())reply(409,['ok'=>false,'error'=>'username_already_exists']);
		$q=$pdo->prepare('INSERT INTO license_users(license_id,username,display_name,password_hash,role,allowed_editors) VALUES(?,?,?,?,?,?)');$q->execute([$licenseId,$username,$display?:$username,password_hash($password,PASSWORD_DEFAULT),$role,implode(',',$editors)]);$id=(int)$pdo->lastInsertId();audit($pdo,$licenseId,null,'user_created',['username'=>$username,'role'=>$role,'allowed_editors'=>$editors]);reply(201,['ok'=>true,'id'=>$id]);
	}
	if($action==='admin-user-update'){
		requireSuperadmin();$in=body();$id=(int)($in['id']??0);$status=(string)($in['status']??'active');$role=(string)($in['role']??'editor');$validEditors=['elements','task','gshop','npcgen'];$editors=array_values(array_intersect($validEditors,is_array($in['allowed_editors']??null)?$in['allowed_editors']:[]));if(!in_array($status,['active','blocked'],true))reply(422,['ok'=>false,'error'=>'invalid_status']);if(!in_array($role,['administrator','editor','viewer'],true))reply(422,['ok'=>false,'error'=>'invalid_role']);if($role==='administrator')$editors=$validEditors;if($role==='viewer')$editors=[];
		$password=(string)($in['password']??'');if($password!==''&&strlen($password)<8)reply(422,['ok'=>false,'error'=>'password_too_short']);
		if($password!==''){$q=$pdo->prepare('UPDATE license_users SET display_name=?,status=?,role=?,allowed_editors=?,password_hash=? WHERE id=?');$q->execute([trim((string)($in['display_name']??'')),$status,$role,implode(',',$editors),password_hash($password,PASSWORD_DEFAULT),$id]);}else{$q=$pdo->prepare('UPDATE license_users SET display_name=?,status=?,role=?,allowed_editors=? WHERE id=?');$q->execute([trim((string)($in['display_name']??'')),$status,$role,implode(',',$editors),$id]);}audit($pdo,null,null,'user_permissions_updated',['user_id'=>$id,'role'=>$role,'allowed_editors'=>$editors,'status'=>$status]);
		reply(200,['ok'=>true]);
	}
	if($action==='admin-user-delete'){
		requireSuperadmin();$in=body();$id=(int)($in['id']??0);$q=$pdo->prepare('DELETE FROM license_users WHERE id=?');$q->execute([$id]);reply(200,['ok'=>true,'deleted'=>$q->rowCount()]);
	}
	if($action==='admin-delete'){
		requireSuperadmin();$in=body();$id=(int)($in['id']??0);$q=$pdo->prepare('DELETE FROM licenses WHERE id=?');$q->execute([$id]);reply(200,['ok'=>true,'deleted'=>$q->rowCount()]);
	}
	if($action==='admin-devices'){
		requireSuperadmin();$id=(int)($_GET['license_id']??0);$q=$pdo->prepare('SELECT id,license_id,device_hash,device_name,app_version,first_seen_at,last_seen_at,revoked_at FROM license_devices WHERE license_id=? ORDER BY last_seen_at DESC');$q->execute([$id]);reply(200,['ok'=>true,'devices'=>$q->fetchAll()]);
	}
	if($action==='admin-all-devices'){
		requireSuperadmin();$rows=$pdo->query('SELECT d.id,d.license_id,d.device_hash,d.device_name,d.app_version,d.first_seen_at,d.last_seen_at,d.revoked_at,l.client_name,l.license_last4,l.status license_status,l.max_devices FROM license_devices d JOIN licenses l ON l.id=d.license_id ORDER BY d.last_seen_at DESC')->fetchAll();reply(200,['ok'=>true,'devices'=>$rows]);
	}
	if($action==='admin-device-revoke'){
		requireSuperadmin();$in=body();$id=(int)($in['id']??0);$find=$pdo->prepare('SELECT license_id FROM license_devices WHERE id=?');$find->execute([$id]);$licenseId=$find->fetchColumn();if(!$licenseId)reply(404,['ok'=>false,'error'=>'device_not_found']);$q=$pdo->prepare('UPDATE license_devices SET revoked_at=COALESCE(revoked_at,NOW()) WHERE id=?');$q->execute([$id]);audit($pdo,(int)$licenseId,$id,'device_revoked');reply(200,['ok'=>true]);
	}
	if($action==='admin-device-restore'){
		requireSuperadmin();$in=body();$id=(int)($in['id']??0);$pdo->beginTransaction();
		$q=$pdo->prepare('SELECT d.license_id,l.max_devices,l.status FROM license_devices d JOIN licenses l ON l.id=d.license_id WHERE d.id=? FOR UPDATE');$q->execute([$id]);$row=$q->fetch();if(!$row){$pdo->rollBack();reply(404,['ok'=>false,'error'=>'device_not_found']);}
		if($row['status']!=='active'){$pdo->rollBack();reply(409,['ok'=>false,'error'=>'license_'.$row['status']]);}
		$q=$pdo->prepare('SELECT COUNT(*) FROM license_devices WHERE license_id=? AND revoked_at IS NULL AND id<>?');$q->execute([$row['license_id'],$id]);if((int)$q->fetchColumn()>=(int)$row['max_devices']){$pdo->rollBack();reply(409,['ok'=>false,'error'=>'device_limit_reached']);}
		$pdo->prepare('UPDATE license_devices SET revoked_at=NULL,last_seen_at=NOW() WHERE id=?')->execute([$id]);$pdo->commit();audit($pdo,(int)$row['license_id'],$id,'device_restored');reply(200,['ok'=>true]);
	}
    reply(404,['ok'=>false,'error'=>'not_found']);
} catch(Throwable $e){ if($pdo->inTransaction())$pdo->rollBack(); error_log('orphea_license_api: '.$e->getMessage()); reply(500,['ok'=>false,'error'=>'internal_error']); }
