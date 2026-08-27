#!/usr/bin/env bash
set -euo pipefail

config=/home/pwadmin-dotnet/pwadmin.conf
read_ini() {
  awk -F= -v wanted="$1" '
    /^\[Mysql\]/{inside=1;next}
    /^\[/{inside=0}
    inside && $1 ~ "^[[:space:]]*" wanted "[[:space:]]*$" {
      value=$2; sub(/^[[:space:]]*/, "", value); sub(/[[:space:]]*$/, "", value); print value; exit
    }
  ' "$config"
}

db_host="$(read_ini host)"
db_port="$(read_ini port)"
db_user="$(read_ini user)"
db_pass="$(read_ini pass)"

MYSQL_PWD="$db_pass" mysql --protocol=tcp -h "$db_host" -P "$db_port" -u "$db_user" orphea_licensing < /tmp/003_orphea_user_permissions.sql
MYSQL_PWD="$db_pass" mysql --protocol=tcp -h "$db_host" -P "$db_port" -u "$db_user" -N orphea_licensing -e "SHOW COLUMNS FROM license_users WHERE Field IN ('role','allowed_editors')" | cut -f1
