using UnityEngine;

public class Ground : MonoBehaviour, IInteractable
{
    [SerializeField] private Animator _animator;

    private void Start()
    {
        StopAnimation();
    }

    public void StartAnimation()
    {
        _animator.speed = 1;
    }

    public void StopAnimation()
    {
        _animator.speed = 0;
    }
}
