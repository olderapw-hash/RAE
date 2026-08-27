# Mapa de integridade — servidor PW 1.7.4

## Alvo confirmado

- Servidor: `C:\174\SOURCE E PW SERVER\servidor\root\root`.
- O servidor define `ELEMENTDATA_VERSION 0x30000160` em
  `cgame\gs\template\exptypes.h`. O componente `0x160` corresponde à versão
  decimal 352 do `elements.data`.
- O carregador efetivo fica em `cgame\gs\template\elementdataman.cpp`.
- O layout do `gshop.data` fica em
  `cgame\gs\template\globaldataman.cpp`.

## Módulos do editor

- `eList.cs` e `eListCollection.cs`: leitura, escrita e conversão de
  `elements.data`.
- `compat\1.7.4\PW_1.7.4_v352.cfg`: esquema específico do `elements.data`
  deste servidor.
- `GSHOP.cs`, `GSHOP_ITEM_PW.cs` e `GShopEditor_PW.cs`: `gshop.data`.
- `sTASKedit\`: `tasks.data` e tarefas dinâmicas.
- `NPCGenEditor.cs`, `NPCGEN_PW.cs` e `NpcGenDataEditor\`: `npcgen.data`.
- `PCK.cs`, `PCKManager\` e `PCKProtectionWindow.cs`: pacotes PCK.
- `MODEL_VIEWER.cs`, `SMD.cs`, `SKI.cs` e `DDS\`: recursos Angelica.
- `ClientModifier.cs`: patches de executável do cliente; não é necessário
  para editar os dados do servidor e deve ser tratado separadamente.

## Correções 1.7.4 aplicadas

1. O build agora restaura `Microsoft.NETFramework.ReferenceAssemblies`, não
   dependendo da instalação manual do Developer Pack 4.8.1.
2. O perfil v352 original tinha 389 arrays e `TALK_PROC`, mas esta source do
   servidor carrega 397 arrays. O perfil em `compat\1.7.4` inclui os oito
   arrays adicionais exigidos pelo servidor antes de `TALK_PROC`.
3. Foi criado `PW_GSHOP_VERSION.PW_1_7_4`. Seu item tem exatamente 1.448
   bytes e termina em `occupation`, `reserve1`, `reserve2`, igual ao struct
   `_GSHOP_ITEM` do servidor. O perfil 1.7.6 anterior tem layout diferente.
4. O perfil de GShop padrão passou a ser 1.7.4.

## Verificação

```powershell
dotnet restore .\RAE.sln
dotnet build .\RAE.sln --no-restore -c Debug
```

O executável é gerado em
`bin\Debug\net481\Universal data Editor.exe`. O build copia automaticamente
o perfil v352 corrigido para `configs\PW\configs`.

Antes de publicar arquivos no servidor, mantenha o backup criado pelo editor
e valide a inicialização do `gs` em um ambiente de teste. Não converta o
`elements.data` para outro número de versão: este servidor exige v352.
