using System;
using DG.Tweening;
using pixelook;
using UnityEngine;

public enum FeetPosition
{
    Left,
    Right,
}

public class FeetTickle : MonoBehaviour
{
    [SerializeField] private float laughIncreaseRate = 0.01f;
    [SerializeField] private float laughDecreaseRate = 1f;
    [SerializeField] private float maxLaughLevel = 0.85f;
    [SerializeField] private float timeToReset = 0.5f;
    
    [SerializeField] private FeetPosition feetPosition;
    
    private SpriteRenderer _spriteRenderer;
    private Collider2D[] _colliders;
    private Camera _camera;
    
    private bool _isGameRunning;
    private bool _isTracking;
    private Vector2 _lastPosition;
    private float _resetTime;
    
    [SerializeField] private float _laughLevel;

    private void Awake()
    {
        _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        _colliders = GetComponentsInChildren<Collider2D>();
        
        _camera = Camera.main;
    }

    private void OnEnable()
    {
        EventManager.AddListener(Events.GAME_STARTED, OnGameStarted);
        EventManager.AddListener(Events.LEVEL_FINISHED, OnLevelFinished);
        EventManager.AddListener(Events.GAME_OVER, OnGameOver);
    }

    void FixedUpdate()
    {
        if (!_isGameRunning) return;
        
        TrackMouse();
    }

    private void OnDisable()
    {
        EventManager.RemoveListener(Events.GAME_STARTED, OnGameStarted);
        EventManager.RemoveListener(Events.LEVEL_FINISHED, OnLevelFinished);
        EventManager.RemoveListener(Events.GAME_OVER, OnGameOver);
    }

    private void OnGameStarted()
    {
        _isGameRunning = true;
    }

    private void OnLevelFinished()
    {
        if (!_isTracking) return;

        _isTracking = false;
        _spriteRenderer.sortingOrder = 1;
        
        var sequence = DOTween.Sequence();
        sequence.Append(_spriteRenderer.transform.DOScale(Vector3.one * 0.95f, 0.5f))
           .Append(_spriteRenderer.transform.DOScale(Vector3.one * 8f, 0.2f))
           .AppendCallback(() => EventManager.TriggerEvent(Events.KICK))
           .Append(_spriteRenderer.transform.DOScale(Vector3.one * 1f, 0.5f))
           .OnComplete(() => EventManager.TriggerEvent(Events.GAME_OVER));
    }
    
    private void OnGameOver()
    {
        _spriteRenderer.transform.localScale = Vector2.zero;
    }

    void TrackMouse()
    {
        switch (_isTracking)
        {
            case false when Input.GetMouseButtonDown(0):
                OnStartTracking();
                return;
            case true when !Input.GetMouseButton(0):
                OnStopTracking();
                return;
            case false:
                OnNotTracking();
                break;
            case true:
                OnTracking();
                break;
        }
    }

    private void OnStartTracking()
    {
        _isTracking = true;
        _lastPosition = Input.mousePosition;
        _resetTime = timeToReset;
    }
    
    private void OnStopTracking()
    {
        _isTracking = false;
    }

    private void OnTracking()
    {
        Vector2 currentPosition = Input.mousePosition;

        if (!IsPointingAtFeet(currentPosition))
        {
            OnStopTracking();
            return;       
        }
        
        var deltaPerTime = (currentPosition - _lastPosition) / Time.deltaTime;
        var speed = deltaPerTime.magnitude;

        _lastPosition = currentPosition;

        _laughLevel = Mathf.Min(_laughLevel + speed * laughIncreaseRate, maxLaughLevel);

        if (speed < 0.01f)
        {
            _resetTime -= Time.deltaTime;
            if (_resetTime <= 0)
            {
                OnStopTracking();
            }
        }
        else
        {
            _resetTime = timeToReset;
        }
        
        UpdateLaughLevel();
    }
    
    private bool IsPointingAtFeet(Vector2 position)
    {
        var ray = _camera.ScreenPointToRay(position);
        
        foreach (var selectedCollider in _colliders)
        {
            var hit = Physics2D.GetRayIntersection(ray, Mathf.Infinity);
            if (hit.collider == selectedCollider)
            {
                return true;
            }
        }
        
        return false;
    }

    private void OnNotTracking()
    {
        _laughLevel = Mathf.Max(_laughLevel - Time.deltaTime * laughDecreaseRate, 0);
        
        UpdateLaughLevel();
    }

    private void UpdateLaughLevel()
    {
        switch (feetPosition)
        {
            case FeetPosition.Left:
                GameState.LaughLevelLeft = _laughLevel;
                break;
            case FeetPosition.Right:
                GameState.LaughLevelRight = _laughLevel;
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }
    }
}
