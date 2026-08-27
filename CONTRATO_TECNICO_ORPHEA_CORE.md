# Contrato técnico e roteiro de desenvolvimento — Orphea Core 1.7.4

## 1. Objetivo

Transformar a source do Universal Data Editor em uma suíte estável denominada **Orphea Core**, compatível com o servidor Perfect World **1.7.4 / elements.data v352**, licenciada, atualizável e integrada ao painel administrativo do servidor.

Este documento é a referência central do projeto. Mudanças de prioridade, inclusão de recursos ou encerramento de fase devem ser registradas aqui para evitar perda de foco.

## 2. Regras permanentes

1. O painel administrativo utilizado pelo Orphea é o endereço `/admin` da VPS. `painel.perfectworldold.com` continua sendo o painel do jogador e não deve receber funções administrativas do Orphea.
2. Licenças ficam em tabela própria no banco do servidor, separadas das tabelas do Perfect World.
3. Nenhuma alteração pode corromper `elements.data`, `tasks.data`, `gshop.data`, `npcgen.data` ou arquivos relacionados.
4. Antes de substituir um arquivo de jogo, deve existir backup recuperável e verificação de integridade proporcional ao risco.
5. Refino, pedras e addons de uma instância de equipamento são tratados por octeto. O molde do `elements.data` controla somente propriedades de template, como probabilidades de slots e addons disponíveis.
6. Toda versão distribuída deve validar licença e sessão, respeitar revogação/expiração e usar atualização assinada.
7. Ao terminar uma alteração com compilação aprovada: incrementar a versão, gerar ZIP e instalador, atualizar a instalação local, publicar a versão assinada na VPS e verificar URL, tamanho e SHA-256.
8. Uma fase só é marcada como concluída após teste funcional do usuário ou teste automatizado equivalente aceito.

## 3. Fases do projeto

### Fase 1 — Mapeamento e compatibilidade 1.7.4

**Estado: concluída**

- Mapear a source original e as estruturas usadas pelo servidor 1.7.4.
- Adicionar o perfil correto do `elements.data` v352.
- Ler e salvar `elements.data` preservando listas, campos e registros.
- Corrigir falhas de listas inexistentes, categorias `-1`, buffers nulos e campos incompatíveis.
- Traduzir a interface e as listas principais para PT-BR.

### Fase 2 — Integridade do editor de Tasks

**Estado: concluída e em manutenção preventiva**

- Carregar `tasks.data` automaticamente junto com `elements.data` para disponibilizar referências.
- Abrir o editor de Tasks visivelmente, sem sessão oculta.
- Reduzir travamento e consumo excessivo durante a carga.
- Corrigir serialização, limites de matrizes e corrupção ao salvar.
- Preservar compatibilidade do `tasks.data` com o servidor e o cliente.

### Fase 3 — Identidade Orphea Core

**Estado: concluída**

- Alterar nome, títulos, executável e identidade para Orphea Core.
- Aplicar logo, ícone e informações de produto.
- Preservar identificação da versão do editor e da versão do arquivo aberto.

### Fase 4 — Licenciamento administrativo

**Estado: concluída**

- Criar licenças no painel administrativo.
- Configurar duração, quantidade de dispositivos e estado da licença.
- Exibir a chave criada em modal central com botão para copiar.
- Ativar, revogar, expirar e consultar licenças.
- Armazenar licenças em tabela própria no banco da VPS.

### Fase 5 — Ativação, validação e sessão

**Estado: concluída**

- Tela de ativação por chave.
- Mensagem verde “Chave validada com sucesso”.
- Revalidação automática quando já existe licença ativa.
- Desconexão ao expirar ou revogar.
- Contador em tempo real de dias, horas e minutos restantes.
- Tela de login associada à licença.
- Botões “Abrir Orphea” e “Sair da conta”.

### Fase 6 — Atualizador seguro

**Estado: concluída**

- Consultar versão publicada no servidor.
- Exibir janela e barra de progresso.
- Trazer atualizador e programa atualizado para primeiro plano.
- Avisar usuários autenticados sobre atualização disponível.
- Reiniciar o Orphea após aplicar a atualização.
- Validar versão, tamanho, SHA-256 e assinatura antes de instalar.

### Fase 7 — Temas e experiência visual

**Estado: concluída, sujeita a correções pontuais**

- Tema claro e tema escuro selecionáveis.
- Persistir a escolha do usuário.
- Manter contraste nos menus, abas, campos, grades, diálogos e painéis inferiores.
- Preservar cores funcionais dos itens e adicionais.
- Corrigir controles que mantêm cores do tema anterior.

### Fase 8 — Informações, instalador e distribuição

**Estado: concluída**

- Tela “Ajuda → Sobre”.
- Mostrar versão, usuário, licença e canal de atualização.
- Instalador com identidade Orphea Core, atalhos e desinstalador.
- Pacote ZIP apropriado para atualização incremental.
- Publicação assinada no canal estável da VPS.

### Fase 9 — Desempenho e responsividade

**Estado: concluída inicialmente; monitoramento contínuo**

- Carregar a pasta do jogo sem bloquear a interface.
- Exibir progresso real durante operações longas.
- Evitar “Não está respondendo” em leitura e indexação.
- Limitar retenção desnecessária de imagens, listas, Tasks e referências.
- Cancelar ou finalizar tarefas em segundo plano ao fechar arquivos.

### Fase 10 — Backup e salvamento seguro

**Estado: concluída**

- Criar backup antes de salvar arquivos críticos.
- Salvar por arquivo temporário e substituição controlada.
- Manter o original quando a validação da saída falhar.
- Informar claramente o arquivo, lista, item e campo que causaram a falha.

### Fase 11 — Recuperação e segurança de edição

**Estado: concluída na versão 2025.54.0.24**

- Salvamento automático configurável.
- Recuperação após travamento.
- Aviso ao fechar com alterações pendentes.
- Histórico das últimas alterações.
- Cópia de emergência antes de salvar.
- Validação do arquivo depois do salvamento.

**Entregue:** salvamento de emergência configurável, recuperação após encerramento inesperado, aviso unificado, histórico, snapshots antes de salvar e validação pós-salvamento com restauração automática.

### Fase 12 — Central de diagnóstico

**Estado: concluída na versão 2025.54.0.25**

- Tela com uso de memória, CPU e tempo de carregamento.
- Registro de erros em português.
- Exportação de relatório técnico.
- Detecção de arquivos incompatíveis com 1.7.4.
- Identificação da lista, item e campo que causaram erro.
- Botão para abrir a pasta dos logs.

**Entregue:** central única com métricas em tempo real, medição de carregamento, relatório exportável, compatibilidade Elements 352/Task 189, contexto de lista/item/campo e registros técnicos com resumo em português.

### Fase 13 — Integridade avançada

**Estado: concluída na versão 2025.54.0.29**

- Auditoria completa do `elements.data`.
- Auditoria do `tasks.data`.
- Detecção de IDs duplicados e referências quebradas.
- Verificação de receitas, NPCs, serviços e itens inexistentes.
- Correções automáticas somente com confirmação.
- Relatório antes e depois da correção.

**Entregue:** auditoria de IDs do Elements e Task, verificação de referências tipadas para itens, receitas e serviços, correção confirmada com snapshot e relatório comparativo antes/depois.

### Fase 14 — Integração entre editores

**Estado: encerrada por decisão do projeto; Central removida antes da Fase 15**

- Central interna para Elements, Task, GShop e NPCGen.
- Navegação direta entre referências.
- Abrir uma missão a partir do NPC.
- Abrir item, receita ou serviço relacionado.
- Compartilhamento controlado dos dados em memória.
- Evitar carregar o mesmo arquivo mais de uma vez.

**Entregue nesta etapa:** central interna com estado de Elements, Task, GShop e NPCGen; abertura e ativação das instâncias existentes; NPCGen passou a reutilizar a mesma janela em vez de duplicar sessões.

**Decisão:** a Central de editores e a navegação rápida própria da Fase 14 foram removidas. Permanecem apenas as melhorias independentes: GShop estritamente sob demanda, reutilização da janela do NPCGen e as referências nativas já existentes no editor.

### Fase 15 — Gerenciador de projetos

**Estado: removida por decisão do projeto na versão 2025.54.0.36**

- Criar projetos por servidor.
- Salvar caminhos e configurações da versão 1.7.4.
- Alternar rapidamente entre cliente e servidor.
- Comparar arquivos entre dois projetos.
- Importar e exportar configurações.
- Backup completo do projeto.

**Decisão:** o gerenciador foi removido porque o sistema nativo de Perfil já armazena caminhos e configurações por servidor. O Perfil original permanece como solução única, evitando dois cadastros equivalentes.

### Fase 16 — Comparador e mesclagem

**Estado: encerrada sem nova implementação; unificadores nativos preservados**

- Comparação entre dois `elements.data`.
- Comparação entre dois `tasks.data`.
- Mostrar itens adicionados, removidos e modificados.
- Copiar alterações selecionadas.
- Resolver conflitos de IDs e referências.
- Gerar pacote de atualização do servidor e cliente.

**Decisão:** o programa já possui o `JoinWindow` para importar/mesclar `elements.data` e o comando `Merge tasks` para unir `tasks.data`. Não será criada outra central que duplique essas operações. Melhorias pontuais nesses unificadores poderão ser realizadas quando surgirem falhas concretas.

### Fase 17 — Controle de permissões (concluída na 2025.54.0.39)

- Perfis Administrador, Editor e Visualizador armazenados no banco da VPS.
- Permissões individuais para Elements, Task, GShop e NPCGen.
- Modo visualizador com bloqueio de edição, importação, mesclagem e salvamento.
- Alteração das permissões pela tela de contas do `/admin`.
- Atualização das permissões no login e na renovação da sessão.
- Auditoria de login, criação de conta e mudança de permissões.
- Registro das ações importantes do aplicativo associado à conta, dispositivo e IP.
- Login realizado antes da validação da licença; o programa localiza e valida automaticamente a licença atribuída à conta.
- Troca de conta pelo próprio programa, sem revogar manualmente a licença no painel.
- Nome de usuário único entre as contas para impedir vínculo ambíguo de licença.
- Reaplicação das permissões em tempo real durante a renovação da sessão.
- Bloqueio remoto por conta, dispositivo ou licença com desconexão automática.

**Estado: em execução — próxima fase ativa**

- Perfis de administrador, editor e visualizador.
- Limitar editores disponíveis por usuário.
- Vincular usuário à licença.
- Registro de login, máquina e ações importantes.
- Bloqueio remoto de sessão.
- Administração pelo `/admin` da VPS.

**Já disponível:** contas, vínculo com licença, dispositivos, revogação, expiração, encerramento remoto e administração de licenças no `/admin`. Faltam perfis granulares e auditoria completa das ações.

### Fase 18 — Atualização profissional

**Estado: concluída e validada pelo usuário na 2025.54.0.44**

- Canais estável e teste.
- Atualização obrigatória ou opcional.
- Notas da versão dentro do programa.
- Retorno automático à versão anterior se a atualização falhar.
- Verificação de assinatura e integridade.
- Publicação pelo painel administrativo.
- Redesenho profissional da tela de login, seguindo a referência visual aprovada: modal escuro centralizado, identidade Orphea Core, hierarquia e contraste aprimorados.
- Campos de usuário e senha com ícones, opção de exibir senha e preferência "Lembrar de mim".
- Acesso à recuperação de senha e mensagens de validação claras, sem caixas de erro genéricas.
- Estados visuais de carregamento, sucesso e falha durante login e validação da licença.
- Preservação do fluxo seguro: autenticar a conta primeiro e somente depois localizar e validar a licença atribuída.
- Compatibilidade com escala do Windows e diferentes resoluções, sem cortes ou controles sobrepostos.

**Já disponível:** canais Estável e Beta selecionáveis no programa, consulta de versão por canal, atualização opcional ou obrigatória, progresso, reinicialização, SHA-256, tamanho, assinatura e login profissional compacto com identidade Orphea Core. O menu Ajuda possui uma central profissional de notas com histórico publicado, filtro Estável/Beta, data, obrigatoriedade e carregamento assíncrono autenticado. O atualizador mantém backup transacional, exige confirmação real da abertura da tela de login, consolida a versão somente após esse teste e restaura/reabre automaticamente a versão anterior quando a nova inicialização falha. O painel administrativo publica pacotes assinados nos dois canais, permite pausar/publicar, alternar obrigatoriedade, filtrar versões e confirmar os dados antes do envio.

### Fase 19 — Otimização final

**Estado: concluída na 2025.54.0.49 — carregamento sob demanda, descarte real de GShop/Task, compactação do heap e abertura segura do Drop Editor validados**

- Perfil de memória dos editores.
- Cache limitado de ícones e referências.
- Carregamento sob demanda.
- Liberação automática de editores fechados.
- Otimização para arquivos grandes.
- Testes prolongados de abertura, edição e salvamento.

### Fase 20 — Versão comercial estável

**Estado: concluída e homologada pelo usuário na 2025.54.0.51**

- Instalador definitivo.
- Manual integrado em português.
- Termos de licença e tela Sobre final.
- Testes completos na versão 1.7.4.
- Pacote de recuperação.
- Versão 1.0 estável do Orphea Core.

**Entregue nesta etapa:** manual integrado em português acessível por `Ajuda > Manual do Orphea Core`; termos de licença; tela Sobre final com identidade, versão, conta, licença, compatibilidade e segurança; instalador comercial com detecção da instalação existente e modo reparar/atualizar; recuperador independente com restauração do último backup válido e cópia de segurança anterior; documentação externa incluída no pacote; pacote de recuperação autônomo; publicação assinada nos canais Estável e Beta.

**Testes automatizados:** compilação do aplicativo, atualizador, recuperador e instalador sem erros; leitura integral de 20.928 missões `tasks.data` v189 com consumo completo dos registros; round-trip de AI Policy byte a byte; inspeção do pacote extraído confirmando os dois executáveis principais na versão 2025.54.0.51, documentação e ferramentas; validação remota por SHA-256, tamanho e HTTP 200. O round-trip isolado do Elements foi descartado porque o codec exige uma dependência modal da interface; a validação estrutural v352 e os testes reais de abertura/salvamento permanecem no fluxo do aplicativo.

### Módulo complementar — Addons e criação de equipamentos por octeto

**Estado: implementação concluída; validação no jogo pendente**

- Traduzir addons conhecidos e códigos genéricos da 1.7.4.
- Fixar a quantidade de slots do molde para fabricação e drop.
- Gerar instâncias com refino de +0 a +12.
- Configurar até quatro slots e uma pedra válida por slot.
- Validar pedras pela lista `STONE_ESSENCE` e reler o octeto gerado.
- Integrar futuramente ao `/admin` para selecionar personagem, visualizar o equipamento e entregá-lo por correio ou mecanismo seguro do servidor.
- Registrar administrador, personagem, item, octeto e resultado da entrega.

Este módulo não altera a regra da forja comum: refino e pedras pertencem à instância do item, e não ao molde da receita no `elements.data`.

## 4. Ordem de execução restante

1. Versão comercial estável 1.0 homologada.
2. Validar o módulo complementar de equipamentos por octeto antes de integrá-lo ao `/admin`.

## 5. Controle de mudanças

| Data | Versão | Alteração |
|---|---:|---|
| 2026-08-14 | 2025.54.0.22 | Tradução inicial de addons e seleção direta de slots do molde. |
| 2026-08-14 | 2025.54.0.23 | Editor de equipamento no Gerador de Octetos com refino, slots, pedras e validação. |
| 2026-08-16 | Documento | Consolidação das fases e inclusão da integração administrativa para entrega de itens. |
| 2026-08-16 | Documento | Restauração do roteiro oficial das Fases 11 a 20 e transferência da entrega por octeto para módulo complementar. |
| 2026-08-17 | 2025.54.0.40 | Redesenho profissional e ajuste compacto da tela de login da Fase 18, sem alteração da autenticação, sessão ou licença. |
| 2026-08-17 | 2025.54.0.41 | Rollback transacional pós-atualização com teste de saúde, restauração automática e consolidação antirretrocesso somente após inicialização confirmada. |
| 2026-08-17 | 2025.54.0.42 | Canais Estável/Beta selecionáveis, identificação do canal no aviso, administração profissional de versões e publicação protegida diretamente pelo painel. |
| 2026-08-17 | 2025.54.0.43 | Central profissional de notas de atualização no menu Ajuda, com histórico autenticado por canal e metadados da publicação. |
| 2026-08-17 | 2025.54.0.44 | Correção visual da central de notas: selos responsivos sem sobreposição, seletor escuro e barra de rolagem integrada ao tema. |
| 2026-08-18 | 2025.54.0.45 | Início da Fase 19 com métricas avançadas, cache dinâmico limitado, descarte de imagens temporárias, liberação segura do GShop fechado e otimização manual de memória. |
| 2026-08-18 | 2025.54.0.46 | Compactação automática do heap após o Task, compactação efetiva pelo botão de otimização e separação entre missões principais e subtarefas indexadas no diagnóstico. |
| 2026-08-18 | 2025.54.0.47 | GShop otimizado para carregar apenas a miniatura utilizada; catálogo completo de ícones passa a ser carregado sob demanda ao abrir o seletor. |
| 2026-08-18 | 2025.54.0.48 | Fechamento seguro do editor de Task com opções de salvar, descartar ou cancelar; liberação da árvore editável, armazenamento binário 1.7.4, caches e compactação do Large Object Heap. |
| 2026-08-18 | 2025.54.0.49 | Correção definitiva da abertura do Drop Editor: removida desserialização incompatível de imagens legadas do `.resx`, substituída por ícones leves gerados em memória e ícone da janela tornado não bloqueante. Fase 19 encerrada após validação de liberação de memória. |
| 2026-08-18 | 2025.54.0.50 | Integração direta Task/Elements: o Task Editor reutiliza o `elements.data` já carregado pelo Orphea, sem duplicar a leitura em memória, atualiza versão/status e resolve nomes e ícones das recompensas automaticamente. |
| 2026-08-18 | 2025.54.0.51 | Candidata comercial 1.0: manual PT-BR integrado, termos e Sobre final, instalador com reparo, recuperador independente, documentação no pacote e publicação assinada Estável/Beta. |
| 2026-08-19 | 2025.54.0.51 | Versão comercial 1.0 homologada pelo usuário; Fase 20 e roteiro principal oficialmente encerrados. |
| 2026-08-21 | 2025.54.0.57 | Build cumulativo sobre a `.56`, preservando todas as correções anteriores; adicionada compatibilidade de baixo consumo para clientes PW 1.5.3 com layout interno v145/v153, referências sob demanda e cache limitado, mantendo a identidade histórica da assembly para compatibilidade dos parâmetros serializados. |
| 2026-08-21 | 2025.54.0.58 | Segunda etapa da otimização PW 1.5.3 após medição real da `.57`: compartilhamento seguro de inteiros pequenos repetidos e buffers fixos totalmente vazios durante a leitura do `elements.data`, reduzindo objetos no heap sem alterar o formato nem a gravação. |

## 6. Aprovação e encerramento de fase

Ao final de cada fase serão apresentados:

- resumo do que foi implementado;
- arquivos e componentes alterados;
- testes executados e resultados;
- versão do executável;
- SHA-256 e endereço da atualização publicada;
- passos objetivos para validação do usuário.

Uma fase permanece “pendente de validação” até a confirmação do teste solicitado.
