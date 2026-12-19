# 🌐 Redes no Home Lab: Sub-redes, SSH e Integração Wi-Fi

Estudo prático de conectividade entre a máquina cliente (Windows) e o servidor Linux (mint-server).

## 1. Diagnóstico de Connection timed out no SSH via USB Tethering
- **Cenário:** Servidor Linux conectado à internet via ancoragem USB de smartphone (10.26.x.x) e notebook cliente conectado via Hotspot Wi-Fi (192.168.x.x).
- **Motivo do Bloqueio:** Isolamento padrão entre interfaces USB e Wi-Fi (*Client / AP Isolation*) aplicado pelo sistema operacional do smartphone por segurança, impedindo roteamento local entre as sub-redes.

## 2. Arquitetura Alvo com Adaptador Wi-Fi USB (Antena Externa)
- **Objetivo:** Integrar o servidor Linux diretamente à rede local do roteador principal (192.168.x.x) sem depender de ancoragem via smartphone.
- **Critérios Técnicos do Adaptador:**
  - Chipsets com suporte nativo no kernel Linux (*plug-and-play*): **Realtek (RTL8188EU / RTL8811CU)** ou **MediaTek/Ralink (MT7601U / RT5370)**.
  - Antena externa de alto ganho (5dBi) e suporte à banda **2.4 GHz** para atravessar barreiras físicas entre cômodos com estabilidade para sessões SSH e transferência de arquivos via scp.
