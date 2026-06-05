# 🧟 DEAD CITY

> Trabalho Individual — 2º Bimestre | Desenvolvido por **Agnyh Helena**

---

## 📖 Descrição do Jogo

**Dead City** é um jogo de survival em terceira pessoa desenvolvido na Unity 6. O jogador acorda numa cidade abandonada à noite, cercado por zumbis que se aproximam de todos os lados. Com uma pistola em mãos, o objetivo é sobreviver o máximo possível enquanto elimina as hordas de mortos-vivos que surgem pelas ruas escuras da cidade.

O jogo foi inspirado na estética sombria de **The Last of Us**, com ambientação noturna, iluminação dramática e atmosfera de terror urbano.

---

## 🎮 Instruções de Jogabilidade

| Ação | Tecla |
|------|-------|
| Mover | `W` `A` `S` `D` |
| Correr | Segurar `Shift Esquerdo` |
| Pular | `Espaço` |
| Atirar | `E` |
| Câmera | Mouse |
| Zoom (1ª/3ª pessoa) | Scroll do Mouse |
| Liberar cursor | `ESC` |

**Objetivo:** Sobreviva o máximo possível eliminando os zumbis que surgem pela cidade. Os zumbis aparecem continuamente — fique alerta!

---

## 🎬 Gameplay

[![Dead City Gameplay](https://img.youtube.com/vi/iQuakqCgyTo/0.jpg)](https://youtu.be/iQuakqCgyTo)

🔗 **[Assistir no YouTube](https://youtu.be/iQuakqCgyTo)**

---

## 📸 Screenshots

### 🏠 Menu Principal
![Menu Principal](screenshots/menu.png)

### 🏙️ Gameplay — Cidade Noturna
![Gameplay 1](screenshots/gameplay1.png)

### 🧟 Zumbis Atacando
![Gameplay 2](screenshots/gameplay2.png)

---

## ⚙️ Funcionalidades Desenvolvidas

---

### 1. 🧟 Sistema de Zumbis com IA e Spawn Dinâmico

Foi desenvolvido um sistema completo de inteligência artificial para os zumbis utilizando o **NavMesh** do Unity. Os zumbis detectam o jogador automaticamente, perseguem em velocidades diferentes (caminhada ou corrida dependendo da distância) e atacam causando dano quando chegam perto. Um gerenciador de spawn cria novos zumbis continuamente ao redor do jogador, mantendo sempre até 6 zumbis ativos na cena.

**Trecho do código — `Zumbi.cs`:**

```csharp
void Update()
{
    if (player == null || agente == null) return;
    if (!agente.isOnNavMesh) return;

    float distancia = Vector3.Distance(transform.position, player.position);

    // Persegue o player sempre
    agente.SetDestination(player.position);
    agente.speed = distancia < alcanceAtaque * 3f ? velocidadeCorrida : velocidadeCaminhada;

    // Ataca quando perto
    timerAtaque += Time.deltaTime;
    if (distancia <= alcanceAtaque && timerAtaque >= intervaloAtaque)
    {
        timerAtaque = 0f;
        Atacar();
    }
}
```

![Zumbis perseguindo o player](screenshots/gameplay2.png)

---

### 2. 🔫 Sistema de Tiro com Raycast

Foi implementado um sistema de tiro baseado em **Raycast** que dispara um raio invisível do centro da câmera em direção ao alvo. O sistema percorre toda a hierarquia do objeto atingido para encontrar o componente `Zumbi`, garantindo que o tiro funcione mesmo quando o Raycast acerta um objeto filho do zumbi. A mira foi ajustada no estilo **GTA/The Last of Us**, com a câmera levemente deslocada para a direita.

**Trecho do código — `Atirador.cs`:**

```csharp
void Atirar()
{
    if (cam == null) { cam = Camera.main; return; }

    if (AudioManager.Instance != null)
        AudioManager.Instance.TocarTiro();

    Ray ray = cam.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0));
    RaycastHit[] hits = Physics.RaycastAll(ray, alcanceTiro);

    foreach (RaycastHit hit in hits)
    {
        if (hit.collider.transform.IsChildOf(transform)) continue;

        Transform atual = hit.collider.transform;
        Zumbi z = null;

        while (atual != null)
        {
            z = atual.GetComponent<Zumbi>();
            if (z != null) break;
            atual = atual.parent;
        }

        if (z != null)
        {
            z.TomarDano(danoPorTiro);
            return;
        }
    }
}
```

![Sistema de tiro](screenshots/gameplay1.png)

---

## 🗂️ Estrutura do Projeto

```
DeadCity/
├── Assets/
│   ├── Animations/        # Animações do personagem (Mixamo)
│   ├── Audio/             # Efeitos sonoros
│   ├── Prefabs/           # Prefab do Zumbi
│   ├── Scenes/
│   │   ├── Menu.unity     # Cena do menu principal
│   │   └── Jogo.unity     # Cena do jogo
│   └── Scripts/
│       ├── PlayerController.cs
│       ├── PlayerAnimator.cs
│       ├── CameraController.cs
│       ├── Atirador.cs
│       ├── Zumbi.cs
│       ├── PlayerVida.cs
│       ├── SpawnZumbi.cs
│       ├── AudioManager.cs
│       ├── MenuManager.cs
│       ├── LoadingManager.cs
│       └── BarraVidaUI.cs
├── .gitignore
└── README.md
```

---

## 🛠️ Como Rodar o Projeto

1. Clone o repositório:
   ```bash
   git clone https://github.com/Aghelena/DEADCITY.git
   ```
2. Abra o **Unity Hub** → *Add project from disk* → selecione a pasta clonada
3. Versão utilizada: **Unity 6**
4. Abra a cena `Assets/Scenes/Menu.unity`
5. Pressione **Play ▶️**

---

## 👩‍💻 Autora

**Agnyh Helena**  
Trabalho Individual — 2º Bimestre  
Disciplina: Desenvolvimento de Jogos | Unity 3D
