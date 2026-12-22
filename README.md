# Space Invaders em Unity 2D

Projeto de estudo de **Matheus Junior de Almeida Franco** desenvolvido em C# com Unity 6000.6.4f1.

Uma formação de 27 invasores se move em grupo. O jogador controla uma nave, desvia dos disparos vermelhos e usa quatro barreiras como cobertura. Cada inimigo destruído vale 10 pontos. Derrubar os 27 rende **270 pontos** e libera a próxima fase.

<p align="center">
  <img src="docs/imagens/gameplay.webp" width="94%" alt="Partida com 27 invasores, quatro barreiras verdes e três vidas">
</p>
<p align="center">
  <img src="docs/imagens/menu.webp" width="31%" alt="Abertura com o botão Play">
  <img src="docs/imagens/victory.webp" width="31%" alt="Fase 1 concluída com 270 pontos">
  <img src="docs/imagens/gameover.webp" width="31%" alt="Game Over com a opção de jogar novamente">
</p>

## Progressão

A cada vitória, o jogo exibe a pontuação e o recorde por três segundos. A próxima formação chega com os escudos restaurados. A nave mantém os pontos e as vidas restantes. Quando a última vida acaba, a tela de Game Over permite voltar à fase 1 com três vidas.

A velocidade da formação e a frequência dos disparos aumentam gradualmente. A curva de dificuldade se aproxima de um limite para manter as fases avançadas jogáveis.

| Fase | Velocidade da formação (unidades/s) | Velocidade do tiro inimigo (unidades/s) |
| --- | ---: | ---: |
| 1 | 2,00 | 8,00 |
| 2 | 2,24 | 8,34 |
| 5 | 2,80 | 9,12 |
| 10 | 3,37 | 9,91 |

## Controles

| Ação | Comando |
| --- | --- |
| Iniciar a partida | Enter ou botão Play |
| Mover a nave | A e D ou setas laterais |
| Atirar | Espaço |
| Pausar ou retomar a partida | Esc |
| Avançar após a vitória | Aguardar 3 segundos, clicar no botão, Enter ou Espaço |
| Recomeçar após a derrota | Botão Jogar de novo, Enter ou Espaço |

## Como executar

1. Clone o repositório e adicione ao Unity Hub a pasta que contém `Assets`, `Packages` e `ProjectSettings`.
2. Abra o projeto no Unity 6000.6.4f1 e aguarde a importação dos recursos.
3. Abra [SpaceInvaders.unity](Assets/Scenes/SpaceInvaders.unity). A cena `SampleScene` contém um protótipo anterior.
4. Na aba Game, selecione a proporção 16:9 e pressione Play no Editor. Use Enter para começar.

## Menu e pausa

Durante o combate, Esc congela a partida. Para voltar, pressione Esc novamente ou clique em **Continuar**. O botão Instagram abre o perfil do desenvolvedor, configurado em `Main Camera → Arcade Menu → Instagram User`.

## Como o jogo funciona

- **Fases e resultados.** [RoundFlow](Assets/Cenario/RoundFlow.cs) controla o início e o fim de cada rodada e transfere o placar e as vidas para a fase seguinte.
- **Barreiras.** [CenarioHP](Assets/Cenario/CenarioHP.cs) desenha a blindagem em pixel art e marca os impactos até o escudo se romper.
- **Formação inimiga.** [EnemyPrefab](Assets/ScriptEnemy/EnemyPrefab.cs) cria três fileiras de nove invasores. [EnemyMOve](Assets/ScriptEnemy/EnemyMOve.cs) usa a posição dos inimigos restantes para decidir quando inverter a direção do grupo.
- **Animação.** [FormationAnimation](Assets/ScriptEnemy/FormationAnimation.cs) alterna dois quadros por invasor. [ShipAnimation](Assets/ScriptPlayer/ShipAnimation.cs) inclina a nave e aplica recuo visual ao disparar sem deslocar o colisor.
- **Combate.** [ShootPlayer](Assets/ScriptPlayer/ShootPlayer.cs) controla o intervalo entre tiros e adapta a cor do projétil para distinguir os disparos do jogador dos inimigos.
- **Vidas e recorde.** [VIdasUI](Assets/ScriptPlayer/VIdasUI.cs) exibe uma nave por vida restante. [Pontuacao](Assets/Cenario/Pontuacao.cs) registra o melhor resultado localmente com PlayerPrefs.

## Créditos

Projeto de estudo inspirado em Space Invaders. Os sprites e as imagens de interface vieram do pacote de terceiros `Space Invaders Assets`. A autoria e a licença de redistribuição do pacote ainda precisam ser confirmadas.

---

**Matheus Junior de Almeida Franco**

[![Instagram de Matheus](https://img.shields.io/badge/Instagram-%408__matheusthwes__-C13584?style=for-the-badge&logo=instagram&logoColor=white)](https://www.instagram.com/8_matheusthwes_/) [![GitHub de Matheus](https://img.shields.io/badge/GitHub-Matheus-24292F?style=for-the-badge&logo=github&logoColor=white)](https://github.com/matheusbryantfranco8-commits)
