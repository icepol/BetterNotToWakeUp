using System.Linq;
using pixelook;
using UnityEngine;
using Random = UnityEngine.Random;

public class Feet : MonoBehaviour
{
    [SerializeField] private FeetSetting[] legSettings;
    
    private SpriteRenderer _spriteRenderer;
    
    private SpriteAnimation _currentAnimation;
    private Sprite[] _animationFrames;
    private int _currentAnimationIndex;
    private float _selectedFrameDelay;
    private float _frameDuration;
    
    private bool _isTouching;
    private float _passedDistance;

    private void Awake()
    {
        _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        
        PickNextAnimation();
    }

    void Update()
    {
        Animate();
    }

    private void PickNextAnimation()
    {
        var setting = legSettings.ToList().FindLast(item => item.availableThreshold <= GameState.LaughLevelPercent);
        _currentAnimation = setting.animations[Random.Range(0, setting.animations.Length)];
        
        _animationFrames = _currentAnimation.sprites;
        if (_currentAnimation.isRandom)
        {
            _animationFrames = _animationFrames.OrderBy(x => Random.value).ToArray();
        }
        
        _selectedFrameDelay = _currentAnimation.delayBetweenFrames + Random.Range(-_currentAnimation.delayVariation, _currentAnimation.delayVariation);
        _frameDuration = 0;
        _currentAnimationIndex = 0;
        
        Animate();
    }

    private void Animate()
    {
        if (_frameDuration > 0)
        {
            // wait for the next frame
            _frameDuration -= Time.deltaTime;
            return;
        }
        
        if (_currentAnimationIndex >= _animationFrames.Length)
        {
            // time to pick the next animation
            PickNextAnimation();
            return;
        }
        
        _spriteRenderer.sprite = _animationFrames[_currentAnimationIndex];
        _currentAnimationIndex++;
        
        _frameDuration = _selectedFrameDelay;
    }
}
