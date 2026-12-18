# 🖥️ Home Lab: Reaproveitamento de Hardware Legado com Linux Mint XFCE

Documentação da migração de um desktop antigo (Windows 10) para **Linux Mint 22.3 XFCE (64-bit)**, criando um ambiente leve e dedicado aos estudos de **infraestrutura, redes, Docker, MySQL e hospedagem de APIs .NET**.

## 📋 Especificações do Hardware & Métricas Reais (ree -h)
- **Placa-mãe:** ASUS (BIOS Legacy / Particionamento Manual)
- **Processador:** Intel Pentium Dual-Core E5300 @ 2.60 GHz (x64)
- **Memória RAM Total:** 2,9 GiB (931 MiB em uso / 2,0 GiB disponíveis)
- **Memória Swap:** 4,9 GiB
- **Armazenamento:** HDD 320 GB SATA (Samsung HD322HJ)
- **Sistema Atual:** Linux Mint 22.3 XFCE (64-bit — idioma Inglês)

## 🛠️ Desafios Técnicos Superados na Instalação
- **Mídia Bootável & BIOS Legada:** Criação de pendrive MBR via Rufus e ajuste de prioridade de boot em placa-mãe ASUS.
- **Particionamento Manual:** Configuração da tabela de partições (/dev/sda) preservando iosgrub e definindo ponto de montagem raiz (/) em Ext4 com bootloader GRUB gravado diretamente no disco principal.
- **Conectividade via USB Tethering:** Configuração de rede utilizando ancoragem USB via smartphone na ausência de cabo Ethernet.
- **Gerenciamento de Pacotes:** Resolução de interrupção do dpkg com sudo dpkg --configure -a.

## 🚀 Próximos Passos no Home Lab
- [x] Instalar Linux Mint 22.3 XFCE (64-bit) e configurar rede
- [x] Habilitar servidor remoto OpenSSH (porta 22)
- [x] Instalar .NET SDK 8.0.134 no servidor Linux
- [ ] Subir contêineres Docker (MySQL e Redis)
- [ ] Publicar e testar Web APIs em C# / .NET em rede local
