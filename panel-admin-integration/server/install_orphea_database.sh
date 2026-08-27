#!/usr/bin/env bash
set -euo pipefail

db_password="$(openssl rand -hex 24)"
signing_key="$(openssl rand -hex 32)"

mysql -uroot -ppwold <<SQL
CREATE DATABASE IF NOT EXISTS orphea_licensing CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
CREATE USER IF NOT EXISTS 'orphea_license'@'localhost' IDENTIFIED BY '${db_password}';
ALTER USER 'orphea_license'@'localhost' IDENTIFIED BY '${db_password}';
GRANT SELECT, INSERT, UPDATE, DELETE ON orphea_licensing.* TO 'orphea_license'@'localhost';
FLUSH PRIVILEGES;
SQL

mysql -uroot -ppwold orphea_licensing <<'SQL'
CREATE TABLE IF NOT EXISTS licenses (
  id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  license_hash CHAR(64) NOT NULL,
  license_last4 CHAR(4) NOT NULL,
  client_name VARCHAR(150) NOT NULL,
  client_email VARCHAR(190) NULL,
  plan VARCHAR(40) NOT NULL DEFAULT 'pro',
  status ENUM('active','suspended','revoked','expired') NOT NULL DEFAULT 'active',
  expires_at DATETIME NULL,
  max_devices SMALLINT UNSIGNED NOT NULL DEFAULT 1,
  notes TEXT NULL,
  created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (id),
  UNIQUE KEY uq_license_hash (license_hash),
  KEY idx_license_status_expiry (status, expires_at)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS license_devices (
  id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  license_id BIGINT UNSIGNED NOT NULL,
  device_hash CHAR(64) NOT NULL,
  device_name VARCHAR(190) NULL,
  app_version VARCHAR(40) NULL,
  first_seen_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  last_seen_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  revoked_at DATETIME NULL,
  PRIMARY KEY (id),
  UNIQUE KEY uq_license_device (license_id, device_hash),
  KEY idx_license_device_active (license_id, revoked_at),
  CONSTRAINT fk_license_devices_license FOREIGN KEY (license_id) REFERENCES licenses(id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS license_audit_log (
  id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  license_id BIGINT UNSIGNED NULL,
  device_id BIGINT UNSIGNED NULL,
  event_type VARCHAR(50) NOT NULL,
  remote_ip VARCHAR(45) NULL,
  details_json LONGTEXT NULL,
  created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (id),
  KEY idx_license_audit_created (created_at),
  KEY idx_license_audit_license (license_id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
SQL

install -d -m 0750 -o root -g www-data /etc/orphea
umask 027
cat > /etc/orphea/license.php <<PHP
<?php
return [
  'db_host' => '127.0.0.1',
  'db_name' => 'orphea_licensing',
  'db_user' => 'orphea_license',
  'db_pass' => '${db_password}',
  'signing_key' => '${signing_key}',
  'offline_hours' => 72,
];
PHP
chown root:www-data /etc/orphea/license.php
chmod 0640 /etc/orphea/license.php

echo 'Orphea licensing database installed.'
