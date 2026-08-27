-- Orphea Core licensing. Execute in the Supabase SQL editor.
alter table public.licenses
  add column if not exists max_devices integer not null default 1,
  add column if not exists product text not null default 'orphea-core',
  add column if not exists last_validated_at timestamptz;

alter table public.licenses
  drop constraint if exists licenses_max_devices_check;
alter table public.licenses
  add constraint licenses_max_devices_check check (max_devices between 1 and 100);

create table if not exists public.license_devices (
  id uuid primary key default gen_random_uuid(),
  license_id uuid not null references public.licenses(id) on delete cascade,
  device_hash text not null,
  device_name text,
  app_version text,
  first_seen_at timestamptz not null default now(),
  last_seen_at timestamptz not null default now(),
  revoked_at timestamptz,
  unique (license_id, device_hash)
);

create index if not exists license_devices_license_active_idx
  on public.license_devices (license_id) where revoked_at is null;

alter table public.license_devices enable row level security;

-- Device rows are never accessed directly by the desktop or anon client.
-- Activation must run in an Edge Function/service using the service-role key.
revoke all on public.license_devices from anon, authenticated;

