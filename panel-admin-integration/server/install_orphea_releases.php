<?php
declare(strict_types=1);

$cfg = require '/etc/orphea/license.php';
$pdo = new PDO(
    'mysql:host='.$cfg['db_host'].';dbname='.$cfg['db_name'].';charset=utf8mb4',
    $cfg['db_user'],
    $cfg['db_pass'],
    [PDO::ATTR_ERRMODE => PDO::ERRMODE_EXCEPTION]
);

$pdo->exec(<<<'SQL'
CREATE TABLE IF NOT EXISTS orphea_releases (
    id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
    version VARCHAR(32) NOT NULL,
    channel ENUM('stable','beta') NOT NULL DEFAULT 'stable',
    file_name VARCHAR(190) NOT NULL,
    download_url VARCHAR(500) NOT NULL,
    sha256 CHAR(64) NOT NULL,
    signature VARCHAR(1024) NOT NULL,
    file_size BIGINT UNSIGNED NOT NULL,
    changelog TEXT NULL,
    mandatory TINYINT(1) NOT NULL DEFAULT 0,
    published TINYINT(1) NOT NULL DEFAULT 1,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    UNIQUE KEY uq_orphea_release_version_channel (version, channel),
    KEY ix_orphea_releases_current (channel, published, created_at)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci
SQL);

$hasSignature=$pdo->query("SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='orphea_releases' AND COLUMN_NAME='signature'")->fetchColumn();
if((int)$hasSignature===0){$pdo->exec("ALTER TABLE orphea_releases ADD COLUMN signature VARCHAR(1024) NOT NULL DEFAULT '' AFTER sha256");}

echo "orphea_releases: OK\n";
