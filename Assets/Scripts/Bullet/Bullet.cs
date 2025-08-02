using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(BulletCollisionHandler))]
public class Bullet : MonoBehaviour, IInteractable, IRemovable
{
    private Rigidbody2D _rigidbody;
    private BulletCollisionHandler _collisionHandler;

    public event Action<Bullet> Destroyed;

    private void Awake()
    {
        _collisionHandler = GetComponent<BulletCollisionHandler>();
        _rigidbody = GetComponent<Rigidbody2D>();
        _rigidbody.gravityScale = 0;
    }

    private void OnEnable()
    {
        _collisionHandler.Hit += OnHit;
    }

    private void OnDisable()
    {
        _collisionHandler.Hit -= OnHit;
    }

    public void Init(float speed, Vector2 position, Quaternion rotation)
    {
        transform.position = position;
        transform.rotation = rotation;
        gameObject.SetActive(true);
        _rigidbody.velocity = transform.right * speed;
    }

    public void Remove()
    {
        if (isActiveAndEnabled)
            Destroyed?.Invoke(this);
    }

    private void OnHit(IHitable hitable)
    {
        hitable.Hit();
        Destroyed?.Invoke(this);
    }
}