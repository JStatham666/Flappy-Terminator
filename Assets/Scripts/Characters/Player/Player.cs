using System;
using UnityEngine;

[RequireComponent(typeof(Shooter))]
[RequireComponent(typeof(PlayerMover))]
[RequireComponent(typeof(PlayerInput))]
[RequireComponent(typeof(ScoreCounter))]
[RequireComponent(typeof(CollisionHandler))]
public class Player : MonoBehaviour, IHitable
{
    private Shooter _shooter;
    private PlayerMover _mover;
    private PlayerInput _input;
    private ScoreCounter _scoreCounter;
    private CollisionHandler _collisionHandler;

    public event Action GameOver;

    private void Awake()
    {
        _shooter = GetComponent<Shooter>();
        _mover = GetComponent<PlayerMover>();
        _input = GetComponent<PlayerInput>();
        _scoreCounter = GetComponent<ScoreCounter>();
        _collisionHandler = GetComponent<CollisionHandler>();
    }

    private void OnEnable()
    {
        _collisionHandler.CollisionDetected += ProcessCollosion;
        _input.ShootKeyPressed += Shoot;
    }

    private void OnDisable()
    {
        _collisionHandler.CollisionDetected -= ProcessCollosion;
        _input.ShootKeyPressed -= Shoot;
    }

    public void StartMove() =>
        _mover.StartMove();
    
    public void StopMove() =>
        _mover.StopMove();

    public void Reset()
    {
        _mover.Reset();
        _scoreCounter.Reset();
    }

    public void Hit()
    {
        GameOver?.Invoke();
    }

    private void Shoot()
    {
        _shooter.Shoot();
    }

    private void ProcessCollosion(IInteractable interactable)
    {
        if (interactable is Enemy || interactable is Bullet || interactable is Ground) 
            GameOver?.Invoke();
    }
}