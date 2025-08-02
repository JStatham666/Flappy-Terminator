using System;
using UnityEngine;

public class BulletCollisionHandler : MonoBehaviour
{
    public event Action<IHitable> Hit;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.TryGetComponent(out IHitable hitable))
        {
            Hit?.Invoke(hitable);
        }
    }
}