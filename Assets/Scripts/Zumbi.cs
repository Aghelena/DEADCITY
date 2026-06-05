using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class Zumbi : MonoBehaviour
{
    [Header("Stats")]
    public float vida = 3f;
    public float danoAoPlayer = 10f;
    public float alcanceAtaque = 2f;
    public float intervaloAtaque = 2f;
    public float velocidadeCaminhada = 2f;
    public float velocidadeCorrida = 5f;
    public float distanciaDeteccao = 20f;
    public float intervaloGrunho = 4f;

    private float timerAtaque = 0f;
    private float timerGrunho = 0f;
    private Transform player;
    private NavMeshAgent agente;

    void Start()
    {
        agente = GetComponent<NavMeshAgent>();
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
    }

    void Update()
    {
        if (player == null || agente == null) return;
        if (!agente.isOnNavMesh) return;

        float distancia = Vector3.Distance(transform.position, player.position);

        agente.SetDestination(player.position);
        agente.speed = distancia < alcanceAtaque * 3f ? velocidadeCorrida : velocidadeCaminhada;

        // Som de grunho aleatório
        timerGrunho += Time.deltaTime;
        if (timerGrunho >= intervaloGrunho)
        {
            timerGrunho = 0f;
            if (AudioManager.Instance != null)
                AudioManager.Instance.TocarZumbi();
        }

        timerAtaque += Time.deltaTime;
        if (distancia <= alcanceAtaque && timerAtaque >= intervaloAtaque)
        {
            timerAtaque = 0f;
            Atacar();
        }
    }

    void Atacar()
    {
        PlayerVida pv = player.GetComponent<PlayerVida>();
        if (pv != null) pv.TomarDano(danoAoPlayer);
        if (AudioManager.Instance != null)
            AudioManager.Instance.TocarZumbi();
    }

    public void TomarDano(float dano)
    {
        vida -= dano;
        if (vida <= 0) Morrer();
    }

    void Morrer()
    {
        Destroy(gameObject);
    }
}
