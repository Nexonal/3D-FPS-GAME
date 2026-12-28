using UnityEngine;
using System.Collections;
public class Respawner : MonoBehaviour
{

    [Header("Prefab Settings")]
    [SerializeField] private GameObject Prefab;
    [SerializeField] private Transform[] spawnPoints;

    [Header("Respawn Settings")]
    [SerializeField] private float respawnDelay = 3f;

    private void Start()
    {
        SpawnAll();
    }
    private void SpawnAll()
    {
        foreach (Transform spawnPoint in spawnPoints)
        {
            SpawnBot(spawnPoint);
        }
    }

    public void Destroyed(Transform spawnPoint)
    {
        StartCoroutine(Respawn(spawnPoint));
    }

    private IEnumerator Respawn(Transform spawnPoint)
    {
        yield return new WaitForSeconds(respawnDelay);

        SpawnBot(spawnPoint);
    }

    private void SpawnBot(Transform spawnPoint)
    {
        GameObject bot = Instantiate(
            Prefab,
            spawnPoint.position,
            spawnPoint.rotation
        );

        bot.GetComponent<Damageable>().SetRespawnPoint(spawnPoint, this);
    }

}
