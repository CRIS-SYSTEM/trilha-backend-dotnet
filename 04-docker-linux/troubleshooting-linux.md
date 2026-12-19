# 🛠️ Troubleshooting Linux: Estabilidade Gráfica e Gerenciamento de Pacotes

Registro de problemas reais enfrentados durante a configuração do ambiente desktop/servidor em hardware legado e as soluções aplicadas.

## 1. Loop de Login no Ambiente Gráfico (XFCE / LightDM)
- **Sintoma:** Após inserir a senha na tela de login, o sistema iniciava a sessão e retornava imediatamente para a tela de autenticação.
- **Causa Raiz:** Atualização automática de pacotes gráficos/kernel incompatíveis com o controlador de vídeo integrado da placa-mãe ASUS legada.
- **Solução Aplicada:**
  - Reinstalação limpa preservando o driver de vídeo nativo.
  - Desativação da verificação automática do mintupdate (m -f ~/.config/autostart/mintupdate.desktop) para evitar atualizações não supervisionadas de kernel/Xorg.
  - Uso exclusivo de instalações pontuais (sudo apt install <pacote>) sem pt upgrade global.

## 2. Interrupção do Gerenciador de Pacotes (dpkg was interrupted)
- **Sintoma:** Bloqueio do pt acusando configuração pendente de pacotes após interrupção de rede.
- **Solução Aplicada:** Execução de sudo dpkg --configure -a para concluir a configuração pendente antes de instalar o openssh-server.
