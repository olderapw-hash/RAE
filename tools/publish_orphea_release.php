<?php
declare(strict_types=1);

if (PHP_SAPI !== 'cli' || $argc < 4) {
    fwrite(STDERR, "Uso: php publish_orphea_release.php <arquivo> <versao> <canal> [changelog]\n");
    exit(2);
}

$file = realpath($argv[1]);
$version = trim($argv[2]);
$channel = trim($argv[3]);
$changelog = $argv[4] ?? '';
if ($file === false || !is_file($file) || !preg_match('/^\d+(\.\d+){1,3}$/', $version) || !in_array($channel, ['stable', 'beta'], true)) {
    throw new InvalidArgumentException('Parâmetros de publicação inválidos.');
}

$cfg = require '/etc/orphea/license.php';
$pdo = new PDO('mysql:host='.$cfg['db_host'].';dbname='.$cfg['db_name'].';charset=utf8mb4', $cfg['db_user'], $cfg['db_pass'], [
    PDO::ATTR_ERRMODE => PDO::ERRMODE_EXCEPTION,
]);
$publicDir = '/var/www/html/admin/downloads/orphea-core';
$name = basename($file);
if (!preg_match('/^[A-Za-z0-9._-]+\.zip$/', $name)) {
    throw new InvalidArgumentException('Nome de pacote inválido.');
}
if (!is_dir($publicDir) && !mkdir($publicDir, 0755, true) && !is_dir($publicDir)) {
    throw new RuntimeException('Não foi possível criar o diretório público de atualizações.');
}
$destination = $publicDir.'/'.$name;
if (realpath($file) !== realpath($destination)) {
    $temporary = $destination.'.upload-'.bin2hex(random_bytes(6));
    try {
        if (!copy($file, $temporary)) {
            throw new RuntimeException('Falha ao copiar o pacote para o diretório público.');
        }
        chmod($temporary, 0644);
        if (!rename($temporary, $destination)) {
            throw new RuntimeException('Falha ao publicar o pacote de forma atômica.');
        }
    } finally {
        if (is_file($temporary)) unlink($temporary);
    }
}
$file = $destination;
clearstatcache(true, $file);
$sha = hash_file('sha256', $file);
$size = filesize($file);
$url = 'https://admin.perfectworldold.com/admin/downloads/orphea-core/'.rawurlencode($name);
$canonical = $version.'|'.$channel.'|'.strtolower($sha).'|'.$size;
$private = file_get_contents('/etc/orphea/update_private.pem');
if ($private === false || !openssl_sign($canonical, $signatureBytes, $private, OPENSSL_ALGO_SHA256)) {
    throw new RuntimeException('Falha ao assinar a versão.');
}
$signature = base64_encode($signatureBytes);
$sql = 'INSERT INTO orphea_releases(version,channel,file_name,download_url,sha256,file_size,signature,changelog,mandatory,published) VALUES(?,?,?,?,?,?,?,?,0,1) '
     . 'ON DUPLICATE KEY UPDATE file_name=VALUES(file_name),download_url=VALUES(download_url),sha256=VALUES(sha256),file_size=VALUES(file_size),signature=VALUES(signature),changelog=VALUES(changelog),mandatory=0,published=1,updated_at=NOW()';
$pdo->prepare($sql)->execute([$version, $channel, $name, $url, $sha, $size, $signature, $changelog]);
echo json_encode(['ok'=>true,'version'=>$version,'channel'=>$channel,'file_name'=>$name,'sha256'=>$sha,'file_size'=>$size,'url'=>$url], JSON_UNESCAPED_SLASHES).PHP_EOL;
