using UnityEngine;
using System.Collections;
using System;

[RequireComponent(typeof(Shooter))]
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(CollisionHandler))]
public class Enemy : MonoBehaviour, IInteractable, IHitable, IRemovable
{
    [SerializeField] private float _speed;
    [SerializeField] private float _fireRate;

    private Shooter _shooter;
    private Rigidbody2D _rigidbody;

    private Coroutine _shootingCoroutine;

    public event Action<Enemy> Destroyed;
    private void Awake()
    {
        _shooter = GetComponent<Shooter>();
        _rigidbody = GetComponent<Rigidbody2D>();
    }

    public void Init(Vector2 position, BulletSpawner spawner)
    {
        transform.position = position;
        gameObject.SetActive(true);
        _rigidbody.velocity = Vector2.left * _speed;
        _shooter.SetBulletSpawner(spawner);

        _shootingCoroutine = StartCoroutine(ShootWithDelay());
    }

    public void Hit()
    {
        StopCoroutine(_shootingCoroutine);
        Destroyed.Invoke(this);
    }

    public void Remove()
    {
        if (isActiveAndEnabled)
            Destroyed?.Invoke(this);
    }

    private IEnumerator ShootWithDelay()
    {
        WaitForSeconds wait = new WaitForSeconds(1.0f / _fireRate);

        while (enabled)
        {
            yield return wait;

            _shooter.Shoot();
        }
    }
}