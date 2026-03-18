using UnityEngine;

public class AutoEnemySpawner : MonoBehaviour
{
    [Header("Spawner Settings")]
    [Tooltip("Kéo thả các Prefab Variant của Enemy vào mảng này")]
    public GameObject[] enemyVariants;

    [Tooltip("Thời gian (giây) giữa mỗi lần tạo Enemy")]
    public float spawnInterval = 2f;

    private float timer = 0f;

    void Update()
    {
        // Tăng timer theo thời gian thực
        timer += Time.deltaTime;

        // Kiểm tra nếu timer vượt quá thời gian chờ (spawnInterval)
        if (timer >= spawnInterval)
        {
            SpawnRandomEnemy();
            timer = 0f; // Reset timer sau khi spawn
        }
    }

    void SpawnRandomEnemy()
    {
        // Kiểm tra an toàn nếu chưa gán prefab nào
        if (enemyVariants.Length == 0)
        {
            Debug.LogWarning("Chưa có Enemy Prefab nào được gán vào Spawner!");
            return;
        }

        // Chọn ngẫu nhiên 1 index trong mảng
        int randomIndex = Random.Range(0, enemyVariants.Length);
        GameObject selectedEnemy = enemyVariants[randomIndex];

        // Tạo enemy tại vị trí của Spawner
        Instantiate(selectedEnemy, transform.position, Quaternion.identity);
    }
}