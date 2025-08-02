using UnityEngine;

public class Shooter : MonoBehaviour
{
    [SerializeField] private BulletSpawner _spawner;
    [SerializeField] private float _bulletSpeed;
    [SerializeField] private Transform _spawnPoint;

    public void Shoot()
    {
        _spawner.SpawnBullet(_spawnPoint.position, _spawnPoint.rotation, _bulletSpeed);
    }

    public void SetBulletSpawner(BulletSpawner spawner)
    {
        _spawner = spawner;
    }
}