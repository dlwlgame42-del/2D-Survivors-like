using UnityEngine;

public class PlayerVisual : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite[] walkFrames;
    [SerializeField] private float frameInterval = 0.15f;

    private int currentFrame;
    private float frameTimer;
    private bool isMoving;

    public void UpdateVisual(Vector2 moveInput)
    {
        isMoving = moveInput.sqrMagnitude > 0.01f;

        if (Mathf.Abs(moveInput.x) > 0.01f)
        {
            spriteRenderer.flipX = moveInput.x > 0;
        }

        if (isMoving)
        {
            frameTimer += Time.deltaTime;
            if (frameTimer >= frameInterval)
            {
                frameTimer -= frameInterval;
                currentFrame = (currentFrame + 1) % walkFrames.Length;
                spriteRenderer.sprite = walkFrames[currentFrame];
            }
        }
        else
        {
            currentFrame = 0;
            frameTimer = 0f;
            spriteRenderer.sprite = walkFrames[0];
        }
    }
}