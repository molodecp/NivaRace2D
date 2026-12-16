using UnityEngine;

public class Spawner : MonoBehaviour
{
    [Header("Настройки врагов")]
    public GameObject[] enemyVariants;
    public float[] spawnYPositions = { -3f, 0f, 3f }; // Три высоты
    public float spawnX = 10f; // Позиция за правым краем экрана

    [Header("Настройки таймера")]
    public float startTimeBtwSpawn = 2f; // Пауза между врагами
    public float decreaseTime = 0.05f;   // Насколько ускоряется спавн
    public float minTime = 0.8f;         // Минимальный интервал

    private float timeBtwSpawn;

    private void Start()
    {
        // Задаем стартовую задержку, чтобы первый враг не спавнился в 0-й кадр
        timeBtwSpawn = startTimeBtwSpawn;
    }

    private void Update()
    {
        if (timeBtwSpawn <= 0)
        {
            // 1. Выбираем случайного врага
            int randEnemy = Random.Range(0, enemyVariants.Length);

            // 2. Выбираем случайную высоту
            float y = spawnYPositions[Random.Range(0, spawnYPositions.Length)];

            // 3. Создаем позицию и спавним
            Vector3 spawnPos = new Vector3(spawnX, y, 0f);
            Instantiate(enemyVariants[randEnemy], spawnPos, Quaternion.identity);

            // 4. Сбрасываем таймер и ускоряем игру
            timeBtwSpawn = startTimeBtwSpawn;
            if (startTimeBtwSpawn > minTime)
            {
                startTimeBtwSpawn -= decreaseTime;
            }
        }
        else
        {
            timeBtwSpawn -= Time.deltaTime;
        }
    }
}