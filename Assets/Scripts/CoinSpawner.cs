using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    [SerializeField] private Coin coinPrefab;
    [SerializeField] private float spawnInterval = 2f;
    [SerializeField] private float[] laneY = { 0.3f, -1f, -2.3f, -3.6f };

    private Camera gameCamera;
    private float timeUntilSpawn;

    private void Start()
    {
        gameCamera = Camera.main;
        timeUntilSpawn = spawnInterval;
    }

    private void Update()
    {
        if (Time.timeScale == 0f || coinPrefab == null || laneY.Length == 0)
        {
            return;
        }

        timeUntilSpawn -= Time.deltaTime;

        if (timeUntilSpawn > 0f)
        {
            return;
        }

        float cameraRight = gameCamera.transform.position.x
            + gameCamera.orthographicSize * gameCamera.aspect;
        float y = laneY[Random.Range(0, laneY.Length)];

        Instantiate(coinPrefab, new Vector3(cameraRight + 1f, y, 0f),
            Quaternion.identity);
        Debug.Log($"Монета создана на Y = {y:F2}", this);

        timeUntilSpawn = spawnInterval;
    }
}