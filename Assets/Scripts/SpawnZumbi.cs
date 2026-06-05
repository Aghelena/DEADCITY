using UnityEngine;

public class SpawnZumbi : MonoBehaviour
{
    [Header("Configuracoes")]
    public GameObject prefabZumbi;
    public int maxZumbis = 6;
    public float intervaloSpawn = 4f;
    public float raioSpawn = 15f;

    private float timer = 0f;
    private Transform player;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        // Spawna 2 zumbis logo no inicio
        for (int i = 0; i < 2; i++)
            SpawnarZumbi();
    }

    void Update()
    {
        if (player == null || prefabZumbi == null) return;

        int zumbisAtivos = FindObjectsByType<Zumbi>(FindObjectsSortMode.None).Length;
        if (zumbisAtivos >= maxZumbis) return;

        timer += Time.deltaTime;
        if (timer >= intervaloSpawn)
        {
            timer = 0f;
            SpawnarZumbi();
        }
    }

    void SpawnarZumbi()
    {
        Vector2 circulo = Random.insideUnitCircle.normalized * raioSpawn;
        Vector3 posSpawn = new Vector3(
            player.position.x + circulo.x,
            player.position.y + 0.5f,
            player.position.z + circulo.y
        );
        Instantiate(prefabZumbi, posSpawn, Quaternion.identity);
        Debug.Log("Zumbi spawnado!");
    }
}
