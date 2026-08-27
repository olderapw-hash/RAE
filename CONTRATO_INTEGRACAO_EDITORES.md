# Contrato técnico — Integração de editores externos no Orphea

## 1. Escopo deste contrato

Este documento controla exclusivamente a análise e a integração seletiva dos quatro fontes externos:

- `NextAIPolicyEditor2-master.zip`;
- `AipolicyEditor-master.zip`;
- `PW-Multi-Editor-1.7.3-main.zip`;
- `PWDataEditor-master.zip`.

As Fases 1–20 do desenvolvimento geral do Orphea permanecem no `CONTRATO_TECNICO_ORPHEA_CORE.md` e são conduzidas separadamente.

## 2. Regras permanentes

1. Nenhum projeto externo será copiado integralmente para a árvore principal.
2. Cada integração começa por inventário, comparação e teste isolado.
3. Código sem licença formal não será redistribuído comercialmente até regularização ou reimplementação limpa.
4. Dependências comerciais não serão incluídas apenas porque seus binários acompanham um ZIP.
5. Cada fase deve ter fixture real, backup, round-trip e caminho de rollback.
6. Uma fase não autoriza mudanças na fase seguinte antes de seu critério de aceite.
7. Os formatos e codecs já homologados no Orphea têm precedência sobre implementações externas.
8. Os editores atuais de `tasks.data` e GShop são os editores oficiais do Orphea e não serão substituídos, duplicados nem mantidos em paralelo por versões externas.
9. Fontes externos de Tasks e GShop serão usados somente para identificar funcionalidades ausentes, correções ou melhorias que possam ser incorporadas aos editores atuais.
10. Uma melhoria somente será aceita quando preservar o fluxo, a interface, as permissões, o backup, a auditoria e a compatibilidade já existentes no Orphea.
11. Se uma implementação externa conflitar com o comportamento homologado do Orphea, prevalece a implementação atual até que testes demonstrem a necessidade e a segurança da mudança.
12. Toda compilação de teste ou distribuição deve seguir a versão vigente do Orphea; nesta linha, `2025.54.0.58`, acumulando integralmente as correções anteriores, sem downgrade de código ou binários.
13. Mesmo quando o arquivo distribuído se chamar `Orphea Core 1.7.4.exe`, a identidade interna da assembly deve permanecer `Universal data Editor`, com `AssemblyVersion` e `FileVersion` iguais à versão vigente, para preservar a compatibilidade dos parâmetros serializados.
14. O estágio deve conter os dois executáveis equivalentes, `Orphea Core 1.7.4.exe` e `Universal data Editor.exe`, gerados do mesmo binário e confirmados por SHA-256 idêntico.
15. Pacotes de teste devem partir do último estágio completo homologado e receber os binários novos; não podem ser montados apenas copiando a saída mínima de `bin\\Release`.

## 3. Fases

### Fase 1 — Integração segura do AI Editor

**Estado: em andamento**

- Ativar no Orphea o `NextAIPolicyEditor2` já incorporado à source.
- Abrir uma única instância pelo menu de editores, com controle de permissão e auditoria.
- Carregar e salvar `aipolicy.data` sem alterar silenciosamente versão, operações ou condições.
- Criar testes de round-trip com arquivos reais compatíveis com o servidor 1.7.4.
- Integrar backup, salvamento temporário, recuperação e diagnóstico do Orphea.
- Comparar o codec existente com o `AipolicyEditor` v40 antes de importar suporte 1.7.6.

**Entregue até agora:**

- item `Editores → Editor de IA (aipolicy.data)`, instância única, restrição administrativa e auditoria `open_aipolicy`;
- abertura automática do caminho `AIPolicyPath` já configurado no perfil do Orphea;
- diálogos de abertura e salvamento filtrados para `aipolicy.data`;
- leitura com compartilhamento somente leitura, fechamento garantido de streams e limites defensivos para contagens corrompidas;
- salvamento em arquivo temporário, releitura estrutural, snapshot do original e substituição somente após validação;
- teste automatizado sintético de round-trip com condição composta e igualdade byte a byte.

**Pendente para homologação:** fixture real do servidor 1.7.4 com operações representativas e validação funcional da interface pelo usuário.

**Critério de aceite:** abrir, editar e salvar uma cópia de teste; reabrir a saída; comprovar equivalência estrutural e preservar o original em qualquer falha.

### Fase 2 — AI Policy v40 e interface consolidada

**Estado: planejada; depende da Fase 1**

- Mapear operações e condições adicionais do `AipolicyEditor`.
- Portar somente estruturas comprovadamente ausentes no editor atual.
- Isolar dependências WPF, MahApps e Syncfusion.
- Compatibilizar seletores de mobs, NPCs, skills e itens com os dados já carregados pelo Orphea.
- Manter o formato 1.7.4 como padrão e tratar versões posteriores explicitamente.

**Critério de aceite:** suíte de fixtures por versão, round-trip aprovado e nenhuma regressão nos arquivos 1.7.4.

### Fase 3 — Mapa, NPCGen, Precinct e GShop 1.7.3

**Estado: planejada; integração modular**

- Extrair do `PW-Multi-Editor-1.7.3` somente recursos inexistentes no Orphea.
- Adicionar edição visual de NPCs, mobs, triggers e objetos dinâmicos sobre o mapa.
- Avaliar e portar o editor de `precinct`.
- Comparar o layout de GShop 1.7.3 com os codecs 1.7.4 existentes e incorporar somente recursos úteis ao editor de GShop atual.
- Não substituir o editor de GShop existente nem criar um segundo editor de GShop.
- Não substituir o editor de Tasks existente; eventuais recursos de Tasks encontrados nesses fontes serão implementados no editor atual.
- Reutilizar modelos, PCK e carregadores do Orphea, evitando classes duplicadas.
- Não distribuir DevExpress ou outros binários sem licença confirmada.

**Critério de aceite:** alterações feitas no mapa devem produzir arquivos aceitos pelo servidor e preservar registros não editados byte a byte quando aplicável.

**Regra de continuidade:** qualquer melhoria de Tasks ou GShop deve ser entregue como evolução do editor atual, mantendo menus, atalhos, permissões e arquivos compatíveis. Nenhum editor alternativo será apresentado ao usuário.

### Fase 4 — Auditoria seletiva do PWDataEditor

**Estado: planejada; quarentena técnica e jurídica**

- Proibir incorporação integral da source, declarada incompleta pelo próprio autor.
- Auditar separadamente AngelicaFileManager, PCK, DDS, MapEditor e AIPolicy.
- Rejeitar ativadores, detectores de VM, telemetria desconhecida e componentes sem finalidade necessária ao Orphea.
- Comparar algoritmos úteis com implementações existentes antes de qualquer portabilidade.
- Registrar origem, licença, dependências e testes de cada trecho eventualmente aproveitado.

**Critério de aceite:** somente módulos isolados, necessários, revisados e com origem/licença documentadas poderão entrar no produto.

## 4. Ordem de execução

1. Concluir e homologar a Fase 1.
2. Executar a Fase 2 somente após o codec atual estar protegido por testes.
3. Integrar separadamente cada recurso da Fase 3.
4. Manter a Fase 4 como auditoria de referência, sem importação em massa.

## 5. Controle de mudanças

| Data | Fase | Alteração |
|---|---:|---|
| 2026-08-18 | 1 | Mapeamento dos quatro fontes e classificação técnica/jurídica inicial. |
| 2026-08-18 | 1 | Ativação inicial do AI Editor no menu, com instância única, permissão administrativa e auditoria. |
| 2026-08-18 | Contrato | Definida a preservação obrigatória dos editores atuais de Tasks e GShop; fontes externos fornecerão apenas melhorias e recursos ausentes. |
| 2026-08-18 | 1 | Abertura pelo perfil, codec defensivo, salvamento transacional com backup e teste sintético de round-trip aprovado. |
| 2026-08-18 | 1 | Corrigida falha de abertura quando as pastas opcionais `Lang` e `Skills` não existem no pacote; inicialização ganhou fallback e tratamento local de erro. |

## 6. Encerramento de fase

Uma fase somente será concluída após apresentação dos arquivos alterados, testes executados, resultados, riscos remanescentes e validação funcional do usuário ou teste automatizado equivalente aceito.
