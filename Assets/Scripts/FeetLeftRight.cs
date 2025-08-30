using UnityEngine;
using DG.Tweening;

public class FeetLeftRight : MonoBehaviour
{
    [SerializeField] private float maxAngleDegrees = 10f;
    [SerializeField] private float maxDurationSeconds = 0.25f;
    [SerializeField] private float minDurationSeconds = 0.05f;

    private Tween _leftRightTween;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        LeftRightAnimation();
    }

    private void LeftRightAnimation()
    {
        // Kill any existing tween to avoid stacking
        _leftRightTween?.Kill();

        // Random target rotation amount (relative) and duration
        float angle = Random.Range(-maxAngleDegrees, maxAngleDegrees);
        float duration = Random.Range(minDurationSeconds, maxDurationSeconds);

        // Ensure we actually move a little if angle is ~0
        if (Mathf.Abs(angle) < 0.5f)
        {
            angle = Mathf.Sign(Random.Range(-1f, 1f)) == 0 ? 1f : Mathf.Sign(Random.Range(-1f, 1f));
            angle *= Random.Range(0.5f * maxAngleDegrees, maxAngleDegrees);
        }

        _leftRightTween = transform
            .DOLocalRotate(new Vector3(0f, 0f, angle), duration, RotateMode.LocalAxisAdd)
            .SetEase(Ease.InOutSine)
            .SetLoops(2, LoopType.Yoyo) // go left/right then return
            .OnComplete(LeftRightAnimation); // repeat with new randoms
    }

    private void OnDestroy()
    {
        _leftRightTween?.Kill();
    }
}