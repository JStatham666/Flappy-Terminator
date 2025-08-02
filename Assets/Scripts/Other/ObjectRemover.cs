using System;
using UnityEngine;

public class ObjectRemover : MonoBehaviour
{
    public event Action EnemyCollided;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out IRemovable removable))
        {
            if (collision.TryGetComponent(out Enemy enemy))
                EnemyCollided?.Invoke();

            removable.Remove();
        }
    }
}