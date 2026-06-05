using UnityEngine;

/// <summary>
/// Plataforma que se move entre dois pontos.
/// Attach no GameObject da plataforma móvel.
/// </summary>
public class PlataformaMovel : MonoBehaviour
{
    [Header("Pontos de Movimento")]
    public Transform pontoA;
    public Transform pontoB;

    [Header("Configurações")]
    public float velocidade = 2f;

    private Vector3 destino;

    void Start()
    {
        destino = pontoB.position;
    }

    void Update()
    {
        // Move em direção ao destino atual
        transform.position = Vector3.MoveTowards(
            transform.position,
            destino,
            velocidade * Time.deltaTime
        );

        // Troca de destino ao chegar
        if (Vector3.Distance(transform.position, destino) < 0.05f)
        {
            destino = (destino == pontoA.position) ? pontoB.position : pontoA.position;
        }
    }

    // Faz o player "grudar" na plataforma enquanto está em cima
    void OnTriggerStay(Collider outro)
    {
        if (outro.CompareTag("Player"))
        {
            outro.transform.SetParent(transform);
        }
    }

    void OnTriggerExit(Collider outro)
    {
        if (outro.CompareTag("Player"))
        {
            outro.transform.SetParent(null);
        }
    }
}
