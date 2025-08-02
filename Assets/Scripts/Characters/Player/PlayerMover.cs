using UnityEngine;

[RequireComponent(typeof(PlayerInput))]
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMover : MonoBehaviour
{
    [SerializeField] private float _jumpForce;
    [SerializeField] private float _speed;
    [SerializeField] private float _rotationSpeed;
    [SerializeField] private float _maxRotationZ;
    [SerializeField] private float _minRotationZ;  

    private PlayerInput _input;
    private Rigidbody2D _rigidbody;

    private Vector3 _startPosition;
    private Quaternion _maxRotation;
    private Quaternion _minRotation;

    private float _rotationThreshold = 0.1f;
    private bool _isRotatingToMin = true;

    private bool _canMove = false;

    private void Awake()
    {
        _input = GetComponent<PlayerInput>();
        _rigidbody = GetComponent<Rigidbody2D>();
    }

    private void OnEnable()
    {
        _input.JumpKeyPressed += Jump;
    }

    private void OnDisable()
    {
        _input.JumpKeyPressed -= Jump;
    }

    private void Start()
    {
        _startPosition = transform.position;

        _maxRotation = Quaternion.Euler(0,0, _maxRotationZ);
        _minRotation = Quaternion.Euler(0,0, _minRotationZ);
    }

    private void Update()
    {
        if (_isRotatingToMin)
        {
            transform.rotation = Quaternion.Lerp(transform.rotation, _minRotation, _rotationSpeed * Time.deltaTime);

            if (Quaternion.Angle(transform.rotation, _minRotation) < _rotationThreshold)
            {
                transform.rotation = _minRotation;
                _isRotatingToMin = false;
            }
        }
    }

    public void Reset()
    {
        _rigidbody.velocity = Vector2.zero;
        transform.position = _startPosition;
        transform.rotation = Quaternion.identity;
    }

    public void StartMove()
    {
        _canMove = true;
        _rigidbody.simulated = true;
    }
    
    public void StopMove()
    {
        _canMove = false;
        _rigidbody.simulated = false;
    }

    private void Jump()
    {
        if (_canMove)
        {
            _rigidbody.velocity = new Vector2(_speed, _jumpForce);
            transform.rotation = _maxRotation;
            _isRotatingToMin = true;
        }
    }
}