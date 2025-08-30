using pixelook;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private float smoothX;
    [SerializeField] private float smoothY;
    
    [SerializeField] private bool forwardOnly;
    [SerializeField] private bool upOnly;
    
    [SerializeField] private bool keepYOffset = true;
    [SerializeField] private bool lockYAxis = false;
    [SerializeField] private bool followY = false;
    
    [SerializeField] private bool keepXOffset = true;
    [SerializeField] private bool lockXAxis = false;
    
    private Rigidbody2D _targetBody;
    private Transform _target;
    private Vector2 _velocity;

    private float _width;
    private float _height;
    
    private float _originalZ;
    private float _offsetY;

    private bool _isFollowing;

    private void Awake()
    {
        EventManager.AddListener(Events.GAME_OVER, OnGameOver);
    }

    private void Start()
    {
        _height = Camera.main.orthographicSize * 2f;
        _width = _height * Camera.main.aspect;
        
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        
        _target = player.transform;
        _targetBody = player.GetComponent<Rigidbody2D>();

        _originalZ = transform.position.z;
        _offsetY = keepYOffset ? _target.position.y : 0f;

        _isFollowing = true;
    }

    private void OnDestroy()
    {
        EventManager.AddListener(Events.GAME_OVER, OnGameOver);
    }

    private void LateUpdate() {
        FollowPlayer();
    }

    private void FollowPlayer()
    {
        if (!_isFollowing)
            return;
        
        Vector2 currentPosition = transform.position;
        Vector2 targetPosition = _target.position;

        var velocity = _targetBody.linearVelocity;

        var targetX = targetPosition.x + velocity.x * 0.5f;
        targetX = forwardOnly ? Mathf.Max(targetX, currentPosition.x) : targetX;

        float targetY = followY ? _target.position.y : targetPosition.y + velocity.y * 0.5f;
        targetY = upOnly ? Mathf.Max(targetY, currentPosition.y) : targetY;

        var x = lockXAxis
            ? currentPosition.x
            : Mathf.SmoothDamp(currentPosition.x, targetX, ref _velocity.x, smoothX);


        var y = lockYAxis
            ? currentPosition.y
            : Mathf.SmoothDamp(currentPosition.y, targetY, ref _velocity.y, smoothY) - _offsetY;
        
        transform.position = new Vector3(x, y, _originalZ);
    }

    void OnGameOver()
    {
        _isFollowing = false;
    }
}