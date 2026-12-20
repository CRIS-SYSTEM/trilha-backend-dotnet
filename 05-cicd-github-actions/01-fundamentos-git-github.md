# 🐙 Fundamentos de Git e GitHub

Anotações práticas do curso introdutório de **Git e GitHub** aplicado ao fluxo de desenvolvimento Back-end.

## 1. Controle de Versão & Arquitetura Distribuída
- **Controle de Versão (VCS):** Sistema que registra o histórico de alterações em arquivos ao longo do tempo, permitindo auditar mudanças, trabalhar em equipe sem sobrescrever código e reverter estados com segurança.
- **Git vs. GitHub:**
  - **Git:** Sistema de controle de versão **distribuído** executado localmente na máquina (cada desenvolvedor possui uma cópia completa do repositório e de todo o histórico).
  - **GitHub:** Plataforma de hospedagem de código-fonte na nuvem baseada em Git, voltada à colaboração, portfólio e automação (CI/CD).

## 2. Instalação e Configuração Inicial (Ambiente Windows)
- Instalação do **Git for Windows** (habilitando o terminal *Git Bash* e integração com PowerShell/IDEs).
- git --version — Valida a instalação e a versão ativa do Git no sistema.
- git config --global user.name "CRIS-SYSTEM" — Define o nome do autor registrado nos commits.
- git config --global user.email "seu-email@exemplo.com" — Vincula os commits locais à conta do GitHub.

## 3. Criando um Repositório Local e os 3 Estados do Git
- git init — Inicializa um novo repositório Git local (criando o diretório oculto .git que gerencia todo o histórico).
- **Os 3 Estados dos Arquivos:**
  1. **Working Directory (Diretório de Trabalho):** Arquivos modificados localmente ainda não rastreados ou não preparados.
  2. **Staging Area (Área de Preparação):** Arquivos selecionados para compor o próximo pacote de alteração (git add).
  3. **Local Repository (Repositório Local):** Histórico permanente salvo após a confirmação (git commit).

## 4. Comandos Iniciais do Fluxo Diário
- git status — Exibe o estado atual dos arquivos (não rastreados, modificados ou prontos na *Staging Area*).
- git add <arquivo> — Adiciona um arquivo específico à área de preparação.
- git add . — Adiciona todas as alterações pendentes do diretório atual à *Staging Area*.
- git commit -m "mensagem descritiva" — Grava um snapshot das alterações no histórico local com um identificador único (hash SHA-1).
