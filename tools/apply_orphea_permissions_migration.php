<?php
declare(strict_types=1);

$cfg = require '/etc/orphea/license.php';
$pdo = new PDO('mysql:host='.$cfg['db_host'].';dbname='.$cfg['db_name'].';charset=utf8mb4', $cfg['db_user'], $cfg['db_pass'], [PDO::ATTR_ERRMODE => PDO::ERRMODE_EXCEPTION]);
$exists = $pdo->query("SHOW COLUMNS FROM license_users LIKE 'role'")->fetchColumn();
if (!$exists) {
    $pdo->exec(file_get_contents('/tmp/003_orphea_user_permissions.sql'));
    echo "MIGRATION_APPLIED\n";
} else {
    echo "MIGRATION_ALREADY_APPLIED\n";
}
$columns = $pdo->query("SHOW COLUMNS FROM license_users WHERE Field IN ('role','allowed_editors')")->fetchAll(PDO::FETCH_COLUMN);
echo implode(',', $columns), "\n";
