using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private StageData stageData;

    [SerializeField]
    private GameObject player;

    private Movement movement;
    [SerializeField] private PlayerVisual playerVisual;

    private void Awake()
    {
        stageData = StageManager.Instance.CurrentStageData;
        movement = GetComponent<Movement>();
    }

    private void Update()
    {
        float x = 0f, y = 0f;

        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) x -= 1f;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) x += 1f;
        if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) y -= 1f;
        if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) y += 1f;

        Vector2 input = new Vector2(x, y).normalized;
        movement.MoveTo(new Vector3(input.x, input.y, 0));

        playerVisual?.UpdateVisual(input);
    }

    private void LateUpdate()
    {
        transform.position = new Vector3(Mathf.Clamp(transform.position.x, stageData.LimitMin.x+2, stageData.LimitMax.x - 2),
                                        Mathf.Clamp(transform.position.y, stageData.LimitMin.y+2, stageData.LimitMax.y - 2), 0);
    }
}
