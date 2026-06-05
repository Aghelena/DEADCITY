using UnityEngine;

public class PlayerAnimator : MonoBehaviour
{
    private Animator anim;

    void Start()
    {
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        if (anim == null) return;

        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        float vel = new Vector2(h, v).magnitude;

        if (Input.GetKey(KeyCode.LeftShift)) vel *= 2f;

        anim.SetFloat("velocidade", vel);

        if (Input.GetButtonDown("Jump"))
            anim.SetTrigger("pulo");

        if (AudioManager.Instance != null)
        {
            if (vel > 0.1f) AudioManager.Instance.IniciarPassos();
            else AudioManager.Instance.PararPassos();
        }
    }
}
