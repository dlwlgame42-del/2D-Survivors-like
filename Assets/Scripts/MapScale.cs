using UnityEngine;

public class MapScale : MonoBehaviour
{
    private StageData stageData;

    [Header("벽 설정")]
    [SerializeField] private Transform wallTop;
    [SerializeField] private Transform wallBottom;
    [SerializeField] private Transform wallLeft;
    [SerializeField] private Transform wallRight;
    [SerializeField] private float wallThickness = 2f;
    [SerializeField] private float wallInset = 2f;

    private void Awake()
    {
        stageData = StageManager.Instance.CurrentStageData;

        float width = stageData.LimitMax.x - stageData.LimitMin.x;
        float height = stageData.LimitMax.y - stageData.LimitMin.y;

        transform.localScale = new Vector3(width, height, 1);

        PlaceWalls(width, height);
    }

    private void PlaceWalls(float width, float height)
    {
        Vector2 center = (stageData.LimitMax + stageData.LimitMin) / 2f;

        float insetMinX = stageData.LimitMin.x + wallInset;
        float insetMaxX = stageData.LimitMax.x - wallInset;
        float insetMinY = stageData.LimitMin.y + wallInset;
        float insetMaxY = stageData.LimitMax.y - wallInset;

        float insetWidth = insetMaxX - insetMinX;
        float insetHeight = insetMaxY - insetMinY;

        // 위쪽 벽
        wallTop.position = new Vector3(center.x, insetMaxY + wallThickness / 2f, 0);
        wallTop.localScale = new Vector3(insetWidth + wallThickness * 2, wallThickness, 1);

        // 아래쪽 벽
        wallBottom.position = new Vector3(center.x, insetMinY - wallThickness / 2f, 0);
        wallBottom.localScale = new Vector3(insetWidth + wallThickness * 2, wallThickness, 1);

        // 왼쪽 벽
        wallLeft.position = new Vector3(insetMinX - wallThickness / 2f, center.y, 0);
        wallLeft.localScale = new Vector3(wallThickness, insetHeight, 1);

        // 오른쪽 벽
        wallRight.position = new Vector3(insetMaxX + wallThickness / 2f, center.y, 0);
        wallRight.localScale = new Vector3(wallThickness, insetHeight, 1);
    }
}