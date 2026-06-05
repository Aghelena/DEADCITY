using UnityEngine;

/// <summary>
/// Script da moeda coletável.
/// Attach em cada GameObject de moeda na cena.
/// </summary>
public class Moeda : MonoBehaviour
{
    [Header("Configurações")]
    public float velocidadeRotacao = 90f;  // graus por segundo
    public float amplitudeFlutuar = 0.3f;  // altura da flutuação
    public float velocidadeFlutuar = 2f;
    public int valor = 1;

    private Vector3 posicaoInicial;

    void Start()
    {
        posicaoInicial = transform.position;
    }

    void Update()
    {
        // Rotação contínua no eixo Y
        transform.Rotate(Vector3.up * velocidadeRotacao * Time.deltaTime);

        // Efeito de flutuação senoidal
        float novoY = posicaoInicial.y + Mathf.Sin(Time.time * velocidadeFlutuar) * amplitudeFlutuar;
        transform.position = new Vector3(transform.position.x, novoY, transform.position.z);
    }

    // Detecta colisão com o player (use IsTrigger no Collider da moeda)
    void OnTriggerEnter(Collider outro)
    {
        if (outro.CompareTag("Player"))
        {
            GameManager.Instance.AdicionarPontos(valor);
            Destroy(gameObject);
        }
    }
}
