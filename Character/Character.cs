using System;
using System.Collections;
using UnityEngine;

public class Character : MonoBehaviour
{
    public float moveSpeed = 5f;
    public bool IsMoving { get; private set; }

    // SỬA: Đổi từ 'Animator' thành 'CharacterAnimator' (Script của bạn)
    CharacterAnimator animator;

    private void Awake()
    {
        // SỬA: Lấy component CharacterAnimator
        animator = GetComponent<CharacterAnimator>();
    }

    public IEnumerator Move(Vector2 moveVec, Action OnMoveOver = null)
    {
        // Gọi hàm SetFloat trong script CharacterAnimator của bạn
        animator.SetFloat("moveX", Mathf.Clamp(moveVec.x, -1f, 1f));
        animator.SetFloat("moveY", Mathf.Clamp(moveVec.y, -1f, 1f));

        var targetPos = transform.position;
        targetPos.x += moveVec.x;
        targetPos.y += moveVec.y;

        if (!IsWalkable(targetPos))
        {
            yield break;
        }

        IsMoving = true;

        while ((targetPos - transform.position).sqrMagnitude > Mathf.Epsilon)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);
            yield return null;
        }

        transform.position = targetPos;
        IsMoving = false;

        OnMoveOver?.Invoke();
    }
    // Hàm quay mặt về phía mục tiêu
    public void LookTowards(Vector3 targetPos)
    {
        // Tính vector hướng: Đích - Mình
        float xDiff = Mathf.Floor(targetPos.x) - Mathf.Floor(transform.position.x);
        float yDiff = Mathf.Floor(targetPos.y) - Mathf.Floor(transform.position.y);

        if (xDiff == 0 || yDiff == 0) // Chỉ quay nếu đang thẳng hàng (tránh lỗi chéo)
        {
            animator.SetFloat("moveX", Mathf.Clamp(xDiff, -1f, 1f));
            animator.SetFloat("moveY", Mathf.Clamp(yDiff, -1f, 1f));
        }
        else
        {
            Debug.LogError("Character không thẳng hàng, không thể quay mặt!");
        }
    }
    public void HandleUpdate()
    {
        // Gọi hàm SetBool trong script CharacterAnimator
        animator.SetBool("isMoving", IsMoving);
    }

    private bool IsWalkable(Vector3 targetPos)
    {
        var collisionLayer = GameLayers.i.SolidLayer | GameLayers.i.InteractableLayer;
        if (Physics2D.OverlapCircle(targetPos, 0.2f, collisionLayer) != null)
        {
            return false;
        }
        return true;
    }

    // Getter public
    public CharacterAnimator Animator { get => animator; }
}