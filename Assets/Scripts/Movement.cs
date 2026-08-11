using UnityEngine;

public class Movement : MonoBehaviour
{
    [SerializeField]
    public float moveSpeed = 0;
    [SerializeField]
    public Vector3 moveDirection = Vector3.zero;

    private void Update()
    {
        transform.position += moveDirection * moveSpeed * Time.deltaTime;
    }

    public void MoveTo(Vector3 direction)
    {
        moveDirection = direction;
    }
}
