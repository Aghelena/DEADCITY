using UnityEngine;

public class Teste : MonoBehaviour
{
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
            Debug.Log("TECLA E FUNCIONANDO!");
    }
}