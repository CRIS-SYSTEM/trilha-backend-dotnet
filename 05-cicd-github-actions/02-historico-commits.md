# 🔍 Controle e Auditoria do Histórico de Commits

Comandos práticos utilizados para inspecionar, filtrar e navegar pelo histórico de alterações de um repositório Git.

## 📋 Visualização de Logs
- git log — Exibe o histórico completo de commits (hash, autor, data e mensagem).
- git log --oneline — Mostra cada commit resumido em uma única linha (hash curto + título), ideal para visão rápida.
- git log --graph --oneline --all — Desenha a árvore visual de branches e merges no terminal.
- git log -n 5 — Limita a exibição aos últimos 5 commits realizados.

## 🔎 Inspeção de Alterações
- git show <hash-do-commit> — Exibe os detalhes e as linhas exatas adicionadas ou removidas (diff) em um commit específico.
- git diff — Mostra as diferenças entre o diretório de trabalho atual e a *Staging Area* antes de preparar um commit.
