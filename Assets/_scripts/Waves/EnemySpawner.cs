using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public Transform spawnPoint;
    public int cantidad = 1;


    public void ActivarSpawner()
    {
        if (enemyPrefab == null || spawnPoint == null) return;

        for (int i = 0; i < cantidad; i++)
        {
            Vector3 offset = new Vector3(Random.Range(-1f, 1f), 0, Random.Range(-1f, 1f));
            Instantiate(enemyPrefab, spawnPoint.position + offset, Quaternion.identity);
        }

    }


}
