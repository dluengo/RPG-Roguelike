using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : ActorController
{
    // ---------- Members ----------
    protected string m_animDirXParamName = "dirX";
    protected string m_animDirYParamName = "dirY";


    // ---------- Class Methods ----------
    public override bool Attack(Vector2 direction)
    {
        SetAnimationDirection(direction);
        return base.Attack(direction);
    }


    // ---------- Unity Input System Methods ----------
    public void OnMove(InputValue value)
    {
        Vector2 moveDir = value.Get<Vector2>();
        SetAnimationDirection(moveDir);
    }

    public void OnAttack(InputValue value)
    {
        // NOTE: Input System doesn't support knowing which device generated
        // the event. For now we assume keyboard and mouse and will always
        // read the position of the mouse and use it as attack direction.
        Vector2 mousePosition = Mouse.current.position.ReadValue();
        Vector3 worldPosition = Camera.main.ScreenToWorldPoint(new Vector3(mousePosition.x, mousePosition.y, -Camera.main.transform.position.z));
        Vector2 lookDir = (worldPosition - transform.position).normalized;

        SetAnimationDirection(lookDir);
        attack.StartAttack(lookDir);
    }

    private void SetAnimationDirection(Vector2 direction)
    {
        animator.SetFloat(m_animDirXParamName, direction.x);
        animator.SetFloat(m_animDirYParamName, direction.y);
    }
}
