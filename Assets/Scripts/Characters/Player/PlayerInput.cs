using System;
using UnityEngine;

public class PlayerInput : MonoBehaviour
{
   private bool _isJumpKeyPressed => Input.GetKey(KeyCode.Space);
   private bool _isShootKeyPressed => Input.GetMouseButtonDown(0);

    public event Action JumpKeyPressed;
    public event Action ShootKeyPressed;

    private void Update()
    {
        if (_isJumpKeyPressed)
            JumpKeyPressed?.Invoke();

        if (_isShootKeyPressed)
            ShootKeyPressed?.Invoke();
    }
}