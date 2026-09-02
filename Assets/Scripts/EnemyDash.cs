using UnityEngine;

public class EnemyDash : EnemyBase
{
    [Header("대시 설정")]
    [SerializeField] private float idleDuration = 1f;
    [SerializeField] private float dashSpeed = 12f;
    [SerializeField] private float dashDuration = 0.3f;

    private enum DashState { Idle, Charging, Dashing }
    private DashState state = DashState.Idle;

    private float stateTimer;
    private Vector3 dashDirection;

    protected override void Update()
    {
        base.Update();
    }

    protected override void Move()
    {
        if (target == null) return;

        stateTimer -= Time.deltaTime;
        Vector3 currentMoveDir = Vector3.zero;

        switch (state)
        {
            case DashState.Idle:
                Vector3 dir = (target.position - transform.position).normalized;
                transform.position += dir * moveSpeed * Time.deltaTime;
                currentMoveDir = dir;

                if (stateTimer <= 0)
                {
                    dashDirection = (target.position - transform.position).normalized;
                    state = DashState.Charging;
                    stateTimer = 0.3f;
                }
                break;

            case DashState.Charging:
                currentMoveDir = dashDirection;

                if (stateTimer <= 0)
                {
                    state = DashState.Dashing;
                    stateTimer = dashDuration;
                }
                break;

            case DashState.Dashing:
                transform.position += dashDirection * dashSpeed * Time.deltaTime;
                currentMoveDir = dashDirection;

                if (stateTimer <= 0)
                {
                    state = DashState.Idle;
                    stateTimer = idleDuration;
                }
                break;
        }

        UpdateVisual(currentMoveDir);
    }
}