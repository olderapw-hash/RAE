# Handoff técnico — Orphea Core 1.5.3

Data do handoff: 25/08/2026  
Raiz do projeto: `C:\174\RAE\Rody's Angelica Editor`

## 1. Objetivo atual

Continuar o Orphea Core adaptado ao Perfect World 1.5.3, partindo obrigatoriamente do build **2025.54.0.63 já validado**, e produzir o build **2025.54.0.64** somente para corrigir:

1. ícones ausentes/`?` em várias listas e itens do `elements.data` v145;
2. a exceção genérica `Referência de objeto não definida para uma instância de um objeto` ao selecionar algumas listas/itens afetados;
3. resolução inconsistente de ícones entre lista principal, combo de listas, tooltip e campos internos.

Não reabrir nesta etapa os problemas já resolvidos de Task, memória, licença, login ou atualização.

## 2. Build .63 validado e fonte da verdade

- Versão interna: `2025.54.0.63`.
- Pacote validado: `C:\174\RAE\Rody's Angelica Editor\test-builds\TASK-PTBR-RUNTIME-2025.54.0.63`.
- Executável: `Orphea Core 1.5.3.exe`.
- `Properties\AssemblyInfo.cs` ainda contém `AssemblyFileVersion` e `AssemblyVersion` iguais a `2025.54.0.63`.
- A `.63` deve permanecer intacta e servir de base de empacotamento/rollback.
- Não publicar nem sobrescrever a `.63`.

### O que foi validado na .63

- Task abre e carrega o `tasks.data` correspondente ao cliente 1.5.3.
- Task usa o `elements.data` junto e exibe referências.
- Tradução PT-BR do Task funciona; não aparecem mais `NOT FOUND KEY`.
- Não ocorre mais erro de importação no Task.
- Elements v145 e Task v125 são os formatos observados nesse conjunto 1.5.3.
- Memória estabilizada aproximadamente em 400–425 MB no teste mostrado, com Task em cerca de 0,85 s.
- Os picos anteriores de 3, 6, 9, 12 e até 20 GB deixaram de ocorrer no build validado.
- O texto antigo do diagnóstico ainda pode mencionar PW 1.7.4 ou marcar versões como incompatíveis; isso é texto/heurística legada e não deve orientar mudanças nesta correção.

## 3. O que está sendo desenvolvido na .64

Ainda **não existe pacote .64 concluído**. O escopo planejado é exclusivamente a correção global e defensiva de ícones/fallback, sem alterar formatos ou fluxo funcional.

Destino previsto:

`C:\174\RAE\Rody's Angelica Editor\test-builds\ICONS-ALL-LISTS-TASK-2025.54.0.64`

Se esse diretório já existir na retomada, usar sufixo `-r2`; não sobrescrever silenciosamente um teste anterior.

## 4. Alterações já realizadas antes deste handoff

O histórico anterior consolidou:

- adaptação do editor para o cliente/home 1.5.3;
- carregamento seguro do Elements v145;
- correções de consumo extremo de memória e alocações incompatíveis;
- restauração do Task v125 e vínculo com Elements;
- distribuição do runtime/localização do Task dentro do pacote;
- PT-BR do Task e eliminação de `NOT FOUND KEY`;
- licenciamento, sessão, login, contador, atualização e temas já funcionais;
- proteções de salvamento, diagnóstico e recursos das fases anteriores.

Nesta solicitação final de handoff **nenhum arquivo de implementação foi alterado**. Apenas este documento foi criado.

## 5. Arquivos relevantes e potencialmente envolvidos na .64

- `eListCollection.cs` — resolução dos ícones das listas/itens e chamadas ao serviço de atlas.
- `ICONS.cs` — cache, normalização, candidatos, atlas e fallback.
- `RAE\IconsService.cs` — índices/dicionários auxiliares de ícones.
- `Properties\AssemblyInfo.cs` — alterar para `.64` somente após a correção compilar e estar pronta para teste.
- `Universal-data-Editor.csproj` — projeto de compilação; evitar mudanças sem necessidade.
- `bin\Release\net481` — saída de Release.
- `test-builds\TASK-PTBR-RUNTIME-2025.54.0.63` — pacote-base validado.

## 6. Funções/classes relevantes

### `eListCollection.cs`

- `GetIcon(ITEMPOS ip, bool bRealSize, int size)` por volta da linha 10501.
  - Detecta `isTga`, porém foi observado que chama `Icons.GetIcon(... IsTga: false)` em um caminho.
  - Há caminhos sem proteção completa contra índice/objeto nulo.
- `GetListIcon(int l, int size)` por volta da linha 17994.
  - Usa `Lists[l]` sem validação defensiva suficiente.
  - O fallback pode retornar `null` e contaminar controles WinForms.
- Chamadas de ícones observadas aproximadamente nas regiões 8318, 9411, 10515–10542 e 11100.

### `ICONS.cs`

- O dicionário principal já usa comparação sem distinção de maiúsculas/minúsculas.
- Helpers existentes: `CreateFallbackBitmap`, `EnsureBitmap`, `NormalizeIconName`, `GetIconCandidates`, `TryGetAtlasIcon`.
- Regiões que exigem auditoria: aproximadamente linhas 426, 458, 490, 527, 539, 555, 618, 634, 664, 692 e 705.
- Todos os caminhos públicos de obtenção de imagem devem retornar bitmap válido ou fallback compartilhado; nunca `null`.

### `RAE\IconsService.cs`

- Dicionários próximos das linhas 29/89 e construção em `ParseIcons` (~112) aparentam usar comparer padrão.
- Avaliar `StringComparer.OrdinalIgnoreCase` e normalização idêntica à de `ICONS.cs`, sem duplicar imagens indefinidamente.

## 7. Decisões técnicas já tomadas

- A `.63` é o baseline imutável.
- Corrigir o pipeline de ícones de forma centralizada e defensiva, não lista por lista.
- Tratar diferenças de caixa, extensão, separadores, nomes TGA/DDS e entradas ausentes.
- Fallback deve ser sempre não nulo e reutilizável.
- Cache precisa ser limitado/reutilizável; não recriar `Bitmap` por item nem reintroduzir o vazamento de memória.
- Exceções de ícone não podem impedir seleção de lista/item nem abertura do Task.
- Não migrar estruturas da 1.7.4 para os formatos 1.5.3.
- Não publicar a `.64` antes do teste local do usuário.

## 8. Bugs encontrados

- Algumas listas exibem ícone correto, outras mostram `?` ou nenhum ícone.
- O problema não é exclusivo da lista 74; também apareceu na lista 83 e em itens/roupas recentes.
- Em certos casos o tooltip encontra o ícone, mas o combo/lista principal não, indicando pipelines diferentes.
- Ao selecionar algumas listas/itens aparece `NullReferenceException` genérica.
- Houve anteriormente erro de localização `instance_en.txt` ausente e Task repleto de `NOT FOUND KEY`; isso já foi corrigido na `.63` e não deve regredir.
- Houve anteriormente consumo explosivo de memória; também já corrigido na `.63`.

## 9. Correções já validadas

- Runtime completo do Task empacotado.
- `localization\instance_en.txt` presente no pacote validado.
- Task inicia, lê tarefas e Elements, traduz e mantém memória estável.
- Elements abre o arquivo v145 sem explosão de memória.
- Licença/sessão/login/tema/atualizador continuam operacionais.

## 10. Correções pendentes

- Unificar resolução e fallback de ícones em todas as superfícies.
- Garantir índices válidos em `GetListIcon`/`GetIcon` e impedir retorno nulo.
- Corrigir comparer/normalização no serviço auxiliar se confirmado.
- Identificar exatamente a origem da NullReference ao selecionar listas afetadas.
- Compilar `.64`, montar pacote a partir da `.63` e executar matriz de testes abaixo.

## 11. Partes que NÃO podem ser modificadas nesta etapa

- Leitura, indexação, inicialização, localização ou UI do Task que já funciona.
- `tasks.data`, `elements.data` ou qualquer arquivo real do cliente/servidor.
- Serialização/salvamento dos formatos v145/v125.
- Guardas de memória validadas na `.63`.
- Licenciamento, API, login, sessão, contador, atualização, rollback ou temas.
- Regras de compatibilidade do servidor 1.5.3.
- Pacote validado `.63`.

## 12. Estado atual do Task

O Task está funcional no pacote `.63`: abre, carrega as missões, usa o Elements para referências e está traduzido. Na retomada, qualquer mudança que produza `NOT FOUND KEY`, erro de importação, `elements.data: No`, tarefas vazias ou aumento relevante de memória deve ser revertida. A correção dos ícones não depende de alterar o Task.

## 13. Problema atual da resolução/fallback dos ícones

Hipótese principal: existem múltiplos caminhos de resolução com regras diferentes. Alguns normalizam nomes/atlas e outros forçam `IsTga:false`, acessam índices sem validar ou aceitam `null`. O conserto deve:

1. normalizar nome, extensão e separadores uma única vez;
2. procurar candidatos TGA/DDS/atlas/PCK conforme o dado real;
3. usar lookup case-insensitive em todos os índices;
4. nunca propagar `null` para `ImageList`, `PictureBox`, combo, tooltip ou lista;
5. reutilizar fallback e imagens cacheadas;
6. capturar entrada inválida no nível do item, mantendo a lista utilizável;
7. evitar loops, leitura repetitiva de PCK e criação massiva de bitmaps.

## 14. Estado do Git e resultado relevante do diff

Esta pasta **não possui metadados Git acessíveis**. Os comandos `git status` e `git diff` executados na raiz retornaram:

`fatal: not a git repository (or any of the parent directories): .git`

Portanto não há diff Git confiável para anexar. A nova sessão deve comparar arquivos diretamente com cópias/baselines existentes ou inicializar Git somente se o usuário autorizar. Não assumir que arquivos sem Git são descartáveis.

## 15. Como compilar

Na raiz:

```powershell
dotnet build "Universal-data-Editor.csproj" -c Release --no-restore
```

Critério: 0 erros. Saída esperada em:

`C:\174\RAE\Rody's Angelica Editor\bin\Release\net481`

## 16. Como montar o pacote .64

1. Confirmar compilação Release com 0 erros.
2. Atualizar as duas versões em `Properties\AssemblyInfo.cs` para `2025.54.0.64` apenas no fechamento técnico.
3. Copiar recursivamente o pacote `.63` validado para o destino `.64`.
4. Sobrepor somente os artefatos compilados de `bin\Release\net481`.
5. Preservar integralmente `Configs`, `images`, `Lang`, `localization`, `Rules`, arquivos `.rae`, DLLs, `.config` e demais recursos do baseline.
6. Confirmar especificamente `localization\instance_en.txt`.
7. Não publicar na VPS antes da validação local do usuário.

## 17. Testes obrigatórios

Usar:

`C:\174\153 cliente e home\Perfect World Eternal\element\data\elements.data`

Executar:

1. abrir o Elements v145;
2. conferir combo e itens das listas 74, 83 e outras que antes exibiam `?`;
3. selecionar itens com ícone existente e ausente, sem popup de NullReference;
4. conferir lista principal, combo de listas, tooltip e campos internos;
5. abrir o Task pelo fluxo normal;
6. confirmar PT-BR, tarefas carregadas e referências do Elements;
7. observar memória por alguns minutos e alternar listas; não aceitar crescimento contínuo nem picos de GB;
8. testar salvar uma cópia controlada, sem tocar nos dados originais, e verificar que não houve regressão de formato;
9. fechar/reabrir para confirmar liberação de imagens/cache.

## 18. Próximo passo EXATO

Abrir `eListCollection.cs`, `ICONS.cs` e `RAE\IconsService.cs`; mapear todas as rotas que alimentam imagens nos controles e implementar uma única resolução segura, case-insensitive e com fallback não nulo, preservando cache limitado. Em seguida compilar sem mudar ainda a versão, testar localmente contra as listas 74/83 e somente após sucesso elevar para `.64` e montar o pacote a partir da `.63`.

## 19. Informações que existiam apenas na conversa

- O usuário pediu repetidamente para não entrar em ciclos/compactações e quer uma solução definitiva, não remendos por lista.
- A prioridade imediata é terminar ícones + exceção; novas funcionalidades estão pausadas.
- O usuário já confirmou que o Task finalmente carregou sem erros antes do problema restante dos ícones.
- O comportamento aceitável de memória é o observado na `.63` (~400 MB no cenário testado), não os picos anteriores.
- Todo build posterior deve manter o protocolo: compilar, validar versão interna, montar pacote completo com runtime, testar e só então publicar.
- Este documento é o único produto autorizado nesta sessão; a implementação deve ser retomada em uma nova sessão.

## 20. Retomada de 25/08/2026 — implementação de ícones aguardando validação visual

Foram alterados somente:

- `ICONS.cs`;
- `eListCollection.cs`;
- `RAE\IconsService.cs`;
- este handoff, para registrar o estado real.

Nenhum arquivo de `sTASKedit`, formato, serialização, localização, memória, licença ou atualização foi alterado. `Properties\AssemblyInfo.cs` continua com `AssemblyFileVersion` e `AssemblyVersion` em `2025.54.0.63`. O pacote validado `.63` não foi sobrescrito; o SHA-256 conferido de seu executável é `8DD929F3BCD3A36885A81A1116A2AE0798A3EDDB8521F7FE31F0591FCE26F2D2`.

Implementado:

1. normalização única de caixa, aspas/NUL, barras, `./` e separadores duplicados;
2. candidatos unificados por caminho/nome e alternância `.tga`/`.dds` para atlas e PCK;
3. dicionários case-insensitive no `IconsService` e no pipeline principal;
4. índice secundário por nome de arquivo referenciando os mesmos bitmaps, sem duplicar imagens;
5. fallback estático/reutilizável e não nulo nos métodos públicos de resolução;
6. cache negativo limitado a 4096 nomes para não reler PCK continuamente em ícones ausentes;
7. `GetIconIndex`, `GetPckIconIndex`, `Exists`, `GetIconIndexInFile`, combo/lista e tooltip usando a mesma resolução;
8. uso correto do `isTga` em `GetIcon(ITEMPOS...)`;
9. validação de lista/item/índices/objetos nulos em `GetIcon` e `GetListIcon`;
10. falha isolada por item durante a busca do ícone representativo da lista, sem impedir sua seleção.

Validação técnica executada:

- compilação Release isolada em `bin\Release-check\net481`: **0 erros**, 61 avisos preexistentes;
- normalização reflexiva: ` .\\Surfaces//ICON.TGA ` resulta em `surfaces\icon.tga`;
- candidatos confirmados: `surfaces\icon.tga`, `icon.tga`, `surfaces\icon.dds`, `icon.dds`;
- comparer do `IconsService` confirmado como `OrdinalIgnoreCase`;
- o aplicativo abriu o `elements.data` v145 correto e permaneceu responsivo, com aproximadamente 491 MB privados.

Limitação do teste: a automação de janela não conseguiu capturar os controles internos da instância elevada para selecionar visualmente as listas 74/83. A instância de teste PID 15080 perdeu a janela, continuou em segundo plano e recusou encerramento por `Stop-Process` e `taskkill`, inclusive com elevação. Ela precisa ser encerrada manualmente pelo usuário/Administrador ou após reinicialização antes de um novo teste. Por isso, **não considerar as listas 74/83 validadas ainda**.

### Próximo passo exato após esta retomada

1. encerrar a instância residual do Orphea PID 15080;
2. executar `bin\Release-check\net481\Orphea Core 1.5.3.exe` e validar visualmente listas 74/83, itens, combo, tooltip e campos internos, observando memória;
3. abrir o Task pelo fluxo normal e confirmar que segue carregando/PT-BR sem regressão;
4. somente se esses testes passarem, atualizar as duas versões para `2025.54.0.64`, compilar na saída Release normal e montar `test-builds\ICONS-ALL-LISTS-TASK-2025.54.0.64` a partir da `.63` intacta;
5. não publicar na VPS antes da confirmação local do usuário.

## 21. Restauração do visualizador SKI/ECM — 26/08/2026

O erro `SKIPreview_RAE.exe not found!` foi confirmado como ausência de artefato no empacotamento: `MODEL_VIEWER.RunViewer` procura `Application.StartupPath\SKIPreview_RAE.exe`, mas a `.63` e as saídas novas não continham o auxiliar.

Correção aplicada sem alterar o pacote `.63`:

- restaurado `compat\runtime\SKIPreview_RAE.exe` a partir da cópia idêntica presente nos builds antigos;
- adicionado ao `Universal-data-Editor.csproj` como conteúdo copiado para a raiz de toda saída;
- descrição do arquivo: `RAE SKI Viewer`, versão `1.1.0.0`;
- tamanho: `7.395.328` bytes;
- SHA-256: `45F96360170439C32BDFB14BDECFFCCD991C5B5CAD6B860C8E68CCDB3BBF7F4A`;
- compilação Release isolada: 0 erros, 61 avisos preexistentes;
- confirmado em `bin\Release-check\net481\SKIPreview_RAE.exe` com o mesmo hash.

`Properties\AssemblyInfo.cs` continua em `2025.54.0.63`. A `.64` ainda não foi montada porque continua dependendo da validação visual conjunta de ícones, listas 74/83, Model Preview e Task.
