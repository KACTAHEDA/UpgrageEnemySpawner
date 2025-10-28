
using System.Collections.Generic;
using System.Collections;
using UnityEngine.Pool;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private List<SpawnPoint> _points;
    [SerializeField] private float _interval = 2f;
    [SerializeField] private int _poolCapacity = 50;
    [SerializeField] private int _maxPoolSize = 100;

    private Dictionary<Enemy, ObjectPool<Enemy>> _pools = new();

    private void OnEnable()
    {
        StartCoroutine(SpawnCoroutine());
    }
    private void OnDisable()
    {
        StopAllCoroutines();
    }

    private IEnumerator SpawnCoroutine()
    {
        var delay = new WaitForSeconds(_interval);

        while (gameObject.activeInHierarchy)
        {
            SpawnEnemy();
            yield return delay;
        }
    }

    private void SpawnEnemy()
    {
        if(_points == null || _points.Count == 0)
        {
            return;
        }

        int randomPointIndex = Random.Range(0, _points.Count);
        var point = _points[randomPointIndex];
        var pool = GetPool(point.EnemyPrefab);
        Enemy enemy = pool.Get();

        enemy.Init(point.transform.position, point.Target.transform);
        enemy.LifeEnd += (enemy) => EnemyIsDead(enemy, pool);      
    }

    private void EnemyIsDead(Enemy enemy, ObjectPool<Enemy> pool)
    {
        enemy.LifeEnd -= (enemy) => EnemyIsDead(enemy, pool);
        pool.Release(enemy);
    }

    private ObjectPool<Enemy> GetPool(Enemy prefab)
    {
        if (_pools.TryGetValue(prefab, out var pool) == false)
        {
            pool = new ObjectPool<Enemy>(
            createFunc: () => Instantiate(prefab),
            actionOnGet: (enemy) => enemy.gameObject.SetActive(true),
            actionOnRelease: (enemy) => enemy.gameObject.SetActive(false),
            actionOnDestroy: (enemy) => Destroy(enemy.gameObject),
            collectionCheck: true,
            defaultCapacity: _poolCapacity,
            maxSize: _maxPoolSize);

            _pools[prefab] = pool;
        }

        return pool;
    }
}
