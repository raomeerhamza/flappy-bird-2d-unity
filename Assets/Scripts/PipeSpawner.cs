using UnityEngine;

public class PipeSpawner : MonoBehaviour
{
    public GameObject pipePrefab;
    public float spawnInterval = 1.8f;
    public float minY = -1.5f;
    public float maxY = 2.5f;

    private float timer;

    void Start()
    {
        timer = spawnInterval;  
    }

    void Update()
    {
        if (GameManager.Instance.IsGameOver) return;

        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer = 0f;
            float y = Random.Range(minY, maxY);
            Instantiate(pipePrefab, new Vector3(transform.position.x, y, 0f), Quaternion.identity);
        }
    }
}