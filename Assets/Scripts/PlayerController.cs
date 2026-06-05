using UnityEngine;

/// <summary>
/// Controla o movimento do jogador: andar, correr e pular.
/// Attach este script no GameObject do Player.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movimento")]
    public float velocidade = 5f;
    public float velocidadeCorrida = 9f;
    public float forcaPulo = 7f;
    public float gravidade = -20f;

    [Header("Camera")]
    public Transform cameraPrincipal;
    public float sensibilidadeMouse = 2f;

    private CharacterController controller;
    private Vector3 velocidadeVertical;
    private float rotacaoX = 0f;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        MoverJogador();
        RotacionarCamera();
    }

    void MoverJogador()
    {
        // Leitura dos inputs WASD / Setas
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        // Direção relativa à câmera
        Vector3 direcao = transform.right * horizontal + transform.forward * vertical;

        // Corrida ao segurar Shift
        float vel = Input.GetKey(KeyCode.LeftShift) ? velocidadeCorrida : velocidade;
        controller.Move(direcao * vel * Time.deltaTime);

        // Pulo
        if (controller.isGrounded)
        {
            velocidadeVertical.y = -2f; // mantém no chão
            if (Input.GetButtonDown("Jump"))
            {
                velocidadeVertical.y = forcaPulo;
            }
        }

        // Aplica gravidade
        velocidadeVertical.y += gravidade * Time.deltaTime;
        controller.Move(velocidadeVertical * Time.deltaTime);
    }

    void RotacionarCamera()
    {
        float mouseX = Input.GetAxis("Mouse X") * sensibilidadeMouse;
        float mouseY = Input.GetAxis("Mouse Y") * sensibilidadeMouse;

        rotacaoX -= mouseY;
        rotacaoX = Mathf.Clamp(rotacaoX, -80f, 80f); // limita olhar cima/baixo

        cameraPrincipal.localRotation = Quaternion.Euler(rotacaoX, 0f, 0f);
        transform.Rotate(Vector3.up * mouseX);
    }
}
