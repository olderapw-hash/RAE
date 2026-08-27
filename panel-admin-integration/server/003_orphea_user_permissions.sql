ALTER TABLE license_users
    ADD COLUMN role ENUM('administrator','editor','viewer') NOT NULL DEFAULT 'administrator' AFTER status,
    ADD COLUMN allowed_editors VARCHAR(255) NOT NULL DEFAULT 'elements,task,gshop,npcgen' AFTER role;

