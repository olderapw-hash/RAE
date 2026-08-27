#!/usr/bin/env bash
set -euo pipefail
key='ORPHEA-TEST01-TEST02-TEST03-TEST04'
hash="$(printf '%s' "$key" | sha256sum | awk '{print $1}')"
device='aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa'

mysql -uroot -ppwold orphea_licensing -e "DELETE FROM licenses WHERE client_name='Orphea API Test'; INSERT INTO licenses(license_hash,license_last4,client_name,status,max_devices,expires_at) VALUES('$hash','ST04','Orphea API Test','active',1,DATE_ADD(NOW(),INTERVAL 1 DAY));"
json="$(printf '{\"license_key\":\"%s\",\"device_hash\":\"%s\",\"device_name\":\"Teste VPS\",\"app_version\":\"1.7.4\"}' "$key" "$device")"
response="$(curl -sS -w '\n%{http_code}' -H 'Content-Type: application/json' --data-binary "$json" 'http://127.0.0.1/admin/apicls/orphea_license_api.php?action=activate')"
body="$(printf '%s' "$response" | head -n -1)"
code="$(printf '%s' "$response" | tail -n 1)"
echo "HTTP=$code"
php -r '$v=json_decode($argv[1],true); if(!is_array($v)||empty($v["ok"])||empty($v["session_token"])) exit(2); echo "activation=ok max_devices=".$v["max_devices"].PHP_EOL;' "$body"
session="$(php -r '$v=json_decode($argv[1],true);echo $v["session_token"]??"";' "$body")"
refresh_json="$(printf '{"session_token":"%s","device_hash":"%s","app_version":"1.7.4"}' "$session" "$device")"
refresh="$(curl -sS -H 'Content-Type: application/json' --data-binary "$refresh_json" 'http://127.0.0.1/admin/apicls/orphea_license_api.php?action=refresh')"
php -r '$v=json_decode($argv[1],true);if(!is_array($v)||empty($v["ok"])||empty($v["session_token"]))exit(3);echo "refresh=ok".PHP_EOL;' "$refresh"
count="$(mysql -uroot -ppwold orphea_licensing -NBe "SELECT COUNT(*) FROM license_devices d JOIN licenses l ON l.id=d.license_id WHERE l.client_name='Orphea API Test' AND d.revoked_at IS NULL")"
echo "active_devices=$count"
mysql -uroot -ppwold orphea_licensing -e "UPDATE license_devices d JOIN licenses l ON l.id=d.license_id SET d.revoked_at=NOW() WHERE l.client_name='Orphea API Test';"
revoked="$(curl -sS -w '\n%{http_code}' -H 'Content-Type: application/json' --data-binary "$refresh_json" 'http://127.0.0.1/admin/apicls/orphea_license_api.php?action=refresh')"
revoked_body="$(printf '%s' "$revoked" | head -n -1)";revoked_code="$(printf '%s' "$revoked" | tail -n 1)"
php -r '$v=json_decode($argv[1],true);if($argv[2]!=="403"||($v["error"]??"")!=="device_revoked")exit(4);echo "revocation=ok".PHP_EOL;' "$revoked_body" "$revoked_code"
mysql -uroot -ppwold orphea_licensing -e "DELETE FROM licenses WHERE client_name='Orphea API Test';"
echo 'temporary_license_removed=yes'
