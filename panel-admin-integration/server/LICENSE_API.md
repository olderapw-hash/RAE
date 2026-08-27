# Orphea Core — contrato de licenciamento

Base administrativa: `/admin` (nunca exposta no painel do jogador).

## Ativação do desktop

`POST /api/orphea/license/activate`

```json
{
  "license_key": "ORPHEA-...",
  "device_hash": "sha256",
  "device_name": "PC do cliente",
  "app_version": "1.7.4"
}
```

Resposta bem-sucedida:

```json
{
  "ok": true,
  "session_token": "token-assinado-curto",
  "expires_at": "2027-08-13T23:59:59Z",
  "offline_until": "2026-08-16T12:00:00Z",
  "max_devices": 2,
  "devices_in_use": 1
}
```

## Renovação

`POST /api/orphea/license/refresh`, usando o token da sessão e o mesmo hash do dispositivo.

## Regras

- A API nunca retorna a chave armazenada nem usa `service_role` no cliente.
- A chave é pesquisada por hash no servidor; texto puro existe somente no momento da criação/cópia.
- Dispositivo revogado não pode renovar sessão.
- Licença suspensa, revogada ou expirada encerra a renovação.
- Tolerância offline inicial: 72 horas, configurável no servidor.
- Respostas são assinadas pelo servidor e vinculadas ao `device_hash`.
- Falha de rede não consome nova ativação.
- O cliente deve oferecer desativação local e o `/admin` deve permitir revogação remota.
