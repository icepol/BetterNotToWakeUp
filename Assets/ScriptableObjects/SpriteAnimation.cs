using UnityEngine;

[CreateAssetMenu(fileName = "SpriteAnimation", menuName = "Scriptable Objects/SpriteAnimation")]
public class SpriteAnimation : ScriptableObject
{
    public Sprite[] sprites;

    public bool isRandom;

    public float delayBetweenFrames = 0.1f;
    public float delayVariation = 0.1f;
}
