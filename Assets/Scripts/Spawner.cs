using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject Bomb;
    public float BombChance;

    [SerializeField] private GameObject[] fruits;
    [SerializeField] private float _minAngle;
    [SerializeField] private float _maxAngle;
    [SerializeField] private float _minForce;
    [SerializeField] private float _maxForce;
    [SerializeField] private float _minSpawnDelay;
    [SerializeField] private float _maxSpawnDelay;
    [SerializeField] private float _maxLifeTime;

    private Collider _spawnArea;
    private bool _canSpawn;

    private void Awake()
    {
        _spawnArea = GetComponent<Collider>();
        _canSpawn = true;
    }

    private IEnumerator Spawn()
    {
        yield return new WaitForSeconds(2);

        while (enabled)
        {
            yield return new WaitWhile(() => !_canSpawn);

            GameObject prefab = fruits[Random.Range(0, fruits.Length)];
            if (Random.value < BombChance)
            {
                prefab = Bomb;
            }
            Vector3 spawnPosition = new Vector3(
                Random.Range(_spawnArea.bounds.min.x, _spawnArea.bounds.max.x),
                Random.Range(_spawnArea.bounds.min.y, _spawnArea.bounds.max.y),
                Random.Range(_spawnArea.bounds.min.z, _spawnArea.bounds.max.z)
            );
            Quaternion rotation = Quaternion.Euler(0, 0, Random.Range(_minAngle, _maxAngle));
            GameObject fruit = Instantiate(prefab, spawnPosition, rotation);
            Rigidbody rb = fruit.GetComponent<Rigidbody>();

            if (rb != null)
            {
                float force = Random.Range(_minForce, _maxForce);
                Vector3 direction = rotation * Vector3.up;
                rb.AddForce(direction * force, ForceMode.Impulse);
            }

            float delay = Random.Range(_minSpawnDelay, _maxSpawnDelay);
            float timer = 0;
            while (timer < delay)
            {
                if (_canSpawn) timer += Time.deltaTime;
                yield return null;
            }
        }
    }


    private void OnEnable()
    {
        StartCoroutine(Spawn());
        PauseManager.OnGamePaused += StopSpawn;
        PauseManager.OnGameResumed += ContinueSpawn;
    }

    private void OnDisable()
    {
        StopCoroutine(Spawn());
        PauseManager.OnGamePaused -= StopSpawn;
        PauseManager.OnGameResumed -= ContinueSpawn;
    }

    private void StopSpawn()
    {
        _canSpawn = false;
    }

    private void ContinueSpawn()
    {
        _canSpawn = true;
    }
}
