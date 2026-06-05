using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("Alvo")]
    public Transform alvo;

    [Header("Distancia")]
    public float distanciaMaxima = 5f;
    public float distanciaMinima = 0f;
    public float distanciaAtual = 3f;
    public float velocidadeScroll = 3f;

    [Header("Rotacao")]
    public float sensibilidade = 3f;
    public float suavidade = 10f;
    public float limiteVerticalCima = 80f;
    public float limiteVerticalBaixo = -30f;

    [Header("Mira 3a Pessoa (estilo GTA)")]
    public float offsetMiraX = 0.8f; // deslocamento para direita

    private float rotacaoX = 15f;
    private float rotacaoY = 0f;
    private bool primeiraPessoa = false;
    private bool cursorLivre = false;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        rotacaoY = alvo != null ? alvo.eulerAngles.y : 0f;
    }

    void LateUpdate()
    {
        if (alvo == null) return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            cursorLivre = !cursorLivre;
            Cursor.lockState = cursorLivre ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = cursorLivre;
        }

        float scroll = Input.GetAxis("Mouse ScrollWheel");
        distanciaAtual -= scroll * velocidadeScroll;
        distanciaAtual = Mathf.Clamp(distanciaAtual, distanciaMinima, distanciaMaxima);
        primeiraPessoa = distanciaAtual <= 0.1f;

        if (!cursorLivre)
        {
            rotacaoX -= Input.GetAxis("Mouse Y") * sensibilidade;
            rotacaoY += Input.GetAxis("Mouse X") * sensibilidade;
            rotacaoX = Mathf.Clamp(rotacaoX, -limiteVerticalCima, limiteVerticalBaixo * -1);
        }

        Quaternion rotacao = Quaternion.Euler(rotacaoX, rotacaoY, 0);
        Vector3 posicaoAlvo = alvo.position + Vector3.up * 1.7f;

        if (primeiraPessoa)
        {
            // Sem Lerp para não tremer
            transform.position = posicaoAlvo;
            transform.rotation = rotacao;
            ToggleMesh(false);
        }
        else
        {
            // Offset para direita estilo GTA
            Vector3 offset = rotacao * new Vector3(offsetMiraX, 0, -distanciaAtual);
            Vector3 novaPosicao = posicaoAlvo + offset;

            RaycastHit hit;
            if (Physics.Linecast(posicaoAlvo, novaPosicao, out hit))
                novaPosicao = hit.point + hit.normal * 0.2f;

            transform.position = Vector3.Lerp(transform.position, novaPosicao, suavidade * Time.deltaTime);

            // Olha para o ponto de mira (levemente à frente e ao centro)
            Vector3 pontoMira = posicaoAlvo + rotacao * Vector3.forward * 10f;
            transform.LookAt(pontoMira);

            ToggleMesh(true);
        }

        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        if (Mathf.Abs(h) > 0.1f || Mathf.Abs(v) > 0.1f)
            alvo.rotation = Quaternion.Lerp(alvo.rotation, Quaternion.Euler(0, rotacaoY, 0), 10f * Time.deltaTime);
    }

    void ToggleMesh(bool visivel)
    {
        SkinnedMeshRenderer[] meshes = alvo.GetComponentsInChildren<SkinnedMeshRenderer>();
        foreach (var mesh in meshes)
            mesh.enabled = visivel;
    }

    // Chame isso do Atirador para pegar o ponto de mira correto
    public Ray GetRayMira()
    {
        Vector3 posicaoAlvo = alvo.position + Vector3.up * 1.7f;
        Quaternion rotacao = Quaternion.Euler(rotacaoX, rotacaoY, 0);
        Vector3 pontoMira = posicaoAlvo + rotacao * Vector3.forward * 50f;
        return new Ray(transform.position, (pontoMira - transform.position).normalized);
    }
}