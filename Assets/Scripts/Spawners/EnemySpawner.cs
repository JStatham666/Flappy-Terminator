using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : Spawner<Enemy>
{ 
    [SerializeField] private float _delay;
    [SerializeField] private SpawnPoint[] _spawnPoints;
    [SerializeField] private BulletSpawner _bulletSpawner;

    private Coroutine _spawingCoroutine;
    private List<Enemy> _currentEnemies = new List<Enemy>();

    public void StartSpawning()
    {
        _spawingCoroutine = StartCoroutine(SpawnEnemyWithDelay());
    }

    public void StopSpawning()
    {
        if (_spawingCoroutine != null)
            StopCoroutine(_spawingCoroutine);
    }

    public void Reset()
    {
        foreach (Enemy enemy in _currentEnemies)
        {
            enemy.Remove();
        }
    }

    protected override Enemy Create()
    {
        Enemy enemy = Instantiate(Prefab);
        enemy.Destroyed += PoolRealese;
        _currentEnemies.Add(enemy);

        return enemy;
    }

    protected override void ActionOnGet(Enemy enemy)
    {
        enemy.Init(_spawnPoints[Random.Range(0, _spawnPoints.Length)].Position, _bulletSpawner);
    }

    private IEnumerator SpawnEnemyWithDelay()
    {
        WaitForSeconds wait = new WaitForSeconds(_delay);

        while (enabled)
        {
            yield return wait;

            SpawnEnemy();
        }
    }

    private void SpawnEnemy()
    {
        Pool.Get();
    }
}