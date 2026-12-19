# 🐧 Comandos Essenciais & Configuração de Serviços (Home Lab)

## 🔍 Monitoramento e Rede
- ree -h — Verifica consumo de memória RAM e Swap (931 MiB usados / 2,0 GiB livres)
- hostname -I — Exibe o endereço IP local da máquina (10.56.237.129)
- ip a — Lista interfaces de rede (incluindo interface USB Tethering)

## 🔐 Acesso Remoto (OpenSSH Server)
- sudo apt install openssh-server -y — Instala o servidor SSH
- sudo systemctl enable --now ssh — Ativa o serviço na inicialização e inicia imediatamente
- sudo systemctl status ssh --no-pager — Confirma status ctive (running) na porta 22

## ⚙️ Ambiente de Desenvolvimento (.NET)
- sudo apt install dotnet-sdk-8.0 -y — Instala o SDK do .NET 8 no Linux
- dotnet --version — Valida a instalação (8.0.134)

## 🎥 Captura & Conversão de Vídeo no Terminal Linux (18/12)
- sudo apt install kazam ffmpeg -y — Instala gravador de tela leve e conversor multimídia
- fmpeg -i v.mp4 -c:v libx264 -pix_fmt yuv420p -movflags +faststart video_linkedin.mp4 — Converte gravação yuv444p para o padrão universal yuv420p compatível com dispositivos móveis e web
