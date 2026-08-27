CREATE TABLE IF NOT EXISTS orphea_licensing.orphea_releases (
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
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

GRANT SELECT, INSERT, UPDATE, DELETE ON orphea_licensing.orphea_releases TO 'orphea_license'@'localhost';
FLUSH PRIVILEGES;
