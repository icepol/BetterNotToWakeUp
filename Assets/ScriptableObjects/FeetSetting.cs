using UnityEngine;


[CreateAssetMenu(fileName = "FeetSetting", menuName = "Scriptable Objects/FeetSetting")]
public class FeetSetting : ScriptableObject
{
    public SpriteAnimation[] animations;
    
    public float availableThreshold = 0;
}
