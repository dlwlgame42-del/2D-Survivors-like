using UnityEngine;
using UnityEngine.UIElements;

public class CameraController : MonoBehaviour
{
    private StageData stageData;

    [SerializeField]
    private GameObject player;

    private Movement movement;
    [SerializeField]
    private float followThreshold = 2f;

    private Camera cam;
    private float halfy;
    private float halfx;

    private void Awake()
    {
        stageData = StageManager.Instance.CurrentStageData;
        movement = GetComponent<Movement>();
        cam = GetComponent<Camera>();

        halfy = cam.orthographicSize;
        halfx = halfy * cam.aspect;
    }

    private void Update()
    {
        Vector3 camPos = transform.position;
        Vector3 playerPos = player.transform.position;

        Vector3 dist = playerPos - camPos;

        if(Mathf.Abs(dist.x) > followThreshold)
        {
            camPos.x = playerPos.x - Mathf.Sign(dist.x) * followThreshold;
        }
        if (Mathf.Abs(dist.y) > followThreshold)
        {
            camPos.y = playerPos.y - Mathf.Sign(dist.y) * followThreshold;
        }

        camPos.x = Mathf.Clamp(camPos.x, stageData.LimitMin.x + halfx, stageData.LimitMax.x - halfx);
        camPos.y = Mathf.Clamp(camPos.y, stageData.LimitMin.y + halfy, stageData.LimitMax.y - halfy);

        transform.position = camPos;
    }
}
