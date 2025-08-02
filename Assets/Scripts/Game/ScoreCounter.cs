using System;
using UnityEngine;

public class ScoreCounter : MonoBehaviour
{
    [SerializeField] private ObjectRemover _objectRemover;

    private int _score;

    public event Action<int> Changed;

    public int Score => _score;

    private void OnEnable()
    {
        _objectRemover.EnemyCollided += Add;
    }

    private void OnDisable()
    {
        _objectRemover.EnemyCollided -= Add;
    }

    public void Add()
    {
        _score++;

        Changed?.Invoke(_score);
    }

    public void Reset()
    {
        _score = 0;

        Changed?.Invoke(_score);
    }
}