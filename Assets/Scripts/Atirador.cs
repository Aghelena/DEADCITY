using UnityEngine;
using UnityEngine.InputSystem;

public class Atirador : MonoBehaviour
{
    [Header("Configuracoes")]
    public float alcanceTiro = 50f;
    public float danoPorTiro = 10f;
    public float intervaloTiro = 0.3f;

    private float timerTiro = 0f;
    private Camera cam;

    void Start()
    {
        cam = Camera.main;
    }

    void Update()
    {
        timerTiro += Time.deltaTime;

        if (Keyboard.current.eKey.wasPressedThisFrame && timerTiro >= intervaloTiro)
        {
            timerTiro = 0f;
            Atirar();
        }
    }

   void Atirar()
{
    if (cam == null) { cam = Camera.main; return; }

    if (AudioManager.Instance != null)
        AudioManager.Instance.TocarTiro();

    // Usa o ray da câmera para mira correta em 3ª pessoa
    CameraController camCtrl = cam.GetComponent<CameraController>();
    Ray ray = camCtrl != null ? camCtrl.GetRayMira() : 
              cam.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0));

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
            Debug.Log("ZUMBI ATINGIDO!");
            return;
        }
    }
}
}