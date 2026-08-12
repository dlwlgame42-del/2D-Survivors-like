using UnityEngine;

[CreateAssetMenu]
public class StageData : ScriptableObject
{
    [Header("STAGE_SIZE")]
    [SerializeField]
    private Vector2 limitMax;
    [SerializeField]
    private Vector2 limitMin;

    public Vector2 LimitMax => limitMax;
    public Vector2 LimitMin => limitMin;
}
