using System.Collections;
using UnityEngine;

public class HealSpawner : MonoBehaviour
{
    [SerializeField] private Transform _spawnPoint;
    [SerializeField] private Transform _pelletPrefab;

    void Start()
    {
        StartCoroutine(Spawn());
    }

    private IEnumerator Spawn()
    {
        while (true)
        {
            Instantiate(_pelletPrefab, _spawnPoint.position, Quaternion.identity);
            yield return new WaitForSeconds(7f);
        }

    }
}
