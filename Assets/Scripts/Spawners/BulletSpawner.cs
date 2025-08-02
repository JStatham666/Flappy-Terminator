using UnityEngine;
using System.Collections.Generic;

public class BulletSpawner : Spawner<Bullet>
{
    private float _currentBulletSpeed;
    private Vector2 _currentBulletPosition;
    private Quaternion _currentBulletRotation;

    private List<Bullet> _currentBullets = new List<Bullet>();

    public void SpawnBullet(Vector2 position, Quaternion rotation, float speed)
    {
        _currentBulletPosition = position;
        _currentBulletRotation = rotation;  
        _currentBulletSpeed = speed;
        Pool.Get();
    }

    public void Reset()
    {
        foreach (Bullet bullet in _currentBullets)
            bullet.Remove();
    }

    protected override Bullet Create()
    {
        Bullet bullet = Instantiate(Prefab);
        bullet.Destroyed += PoolRealese;
        _currentBullets.Add(bullet);

        return bullet;
    }

    protected override void ActionOnGet(Bullet bullet)
    {
        bullet.Init(_currentBulletSpeed, _currentBulletPosition, _currentBulletRotation);
    }   
}