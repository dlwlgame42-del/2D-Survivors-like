using UnityEngine;

public class MapScale : MonoBehaviour
{
    private StageData stageData;

    private void Awake()
    {
        stageData = StageManager.Instance.CurrentStageData;
        transform.localScale = new Vector3((stageData.LimitMax.x - stageData.LimitMin.x),
                                        (stageData.LimitMax.y - stageData.LimitMin.y), 1);
    }


}
