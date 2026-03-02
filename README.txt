Valkyrie: VR RPG Project
Valkyrie é um projeto de RPG em Realidade Virtual (VR) desenvolvido para criar um universo vasto, complexo e imersivo, respeitando as limitações de hardware dos dispositivos mobile (Meta Quest).

🛠 Tecnologias e Versões
Engine: Unity 6 (6000.3.8f1)

SDK: Meta XR Interaction SDK (OVR Integration)

Plataforma Alvo: Meta Quest 2 / 3 / Pro

Input System: OpenXR com Meta XR Simulator

💡 Filosofia de Design: Otimização "2.5D" em VR
Para viabilizar um mapa de larga escala no Oculus VR, o foco do projeto é o uso de Sprites 2D simulando 3D:

Desempenho: O uso de sprites leves reduz drasticamente o processamento gráfico, permitindo cenários mais ricos e povoados sem quedas de FPS.

Complexidade Visual: A técnica permite criar um universo visualmente denso, focando a memória do dispositivo em mecânicas de RPG em vez de polígonos complexos.

🚀 Configurações de Cena e Locomoção
Tracking: Configurado como Tracking Origin Type: Eye Level para evitar erros de altura no simulador.

Character Controller: Ajustado com Height: 2 e Center Y: 1 para garantir que o jogador nasça exatamente sobre o terreno (Y=30+).

Velocidade WASD: Aceleração configurada em 50 e Min Move Distance em 0.001 para movimentos precisos e ágeis durante o desenvolvimento.

Áudio Espacial: Implementado som 3D no terreno com Spatial Blend, permitindo que o áudio responda à rotação da cabeça do jogador.

📂 Estado Atual: Cena de Menu
O projeto inclui uma Cena de Menu funcional, mas ainda em fase de finalização:

Desafios de Implementação: A cena de menu foi integrada ao arquivo principal, porém enfrentou dificuldades técnicas na transição de sistemas de interação e posicionamento de câmera.

Interação Poke: O menu utiliza o sistema de Poke Interaction da Meta, permitindo que o usuário interaja com botões usando o dedo indicador diretamente no Canvas.

🔮 Futuro do Projeto (Roadmap)
As próximas etapas de desenvolvimento de Valkyrie focam na vida e combate do universo:

Animação de Monstros 2D: Implementação de sistemas de Billboarding com animações de frames para os inimigos, mantendo a leveza estética e técnica do projeto.

Sistema de Ataque: Criação de animações de ataque para as armas, utilizando colisores dinâmicos para detectar golpes no ambiente VR.

Expansão do Terreno: Ampliação do universo complexo utilizando a biblioteca de sprites leves para povoar novas regiões do RPG.