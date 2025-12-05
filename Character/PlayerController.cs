using System;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Vector2 input;
    private Character character;

    public event Action OnEncoutered;
    public event Action<Collider2D> OnEnterTrainersView; // Sự kiện gặp Trainer

    private void Awake()
    {
        character = GetComponent<Character>();
    }

    public void HandleUpdate()
    {
        if (!character.IsMoving)
        {
            input.x = Input.GetAxisRaw("Horizontal");
            input.y = Input.GetAxisRaw("Vertical");

            if (input.x != 0) input.y = 0;

            if (input != Vector2.zero)
            {
                // SỬA LỖI 1: Truyền hàm 'OnMoveOver' vào đây thay vì 'CheckForEncounters'
                // Để sau khi đi xong, nó sẽ kiểm tra cả Quái hoang dã lẫn Trainer
                StartCoroutine(character.Move(input, OnMoveOver));
            }
        }

        character.HandleUpdate();

        if (Input.GetKeyDown(KeyCode.Z))
        {
            Interact();
        }
    }

    void Interact()
    {
        var facingDir = new Vector3(character.Animator.MoveX, character.Animator.MoveY);
        if (facingDir == Vector3.zero) facingDir = Vector3.down;

        var interactPos = transform.position + facingDir;

        var collider = Physics2D.OverlapCircle(interactPos, 0.3f, GameLayers.i.InteractableLayer);
        if (collider != null)
        {
            // SỬA: Truyền 'transform' vào hàm Interact
            collider.GetComponent<Interactable>()?.Interact(transform);
        }
    }

    // Hàm này được gọi khi nhân vật đi xong 1 ô
    private void OnMoveOver()
    {
        // Kiểm tra xem có giẫm phải vùng nhìn của Trainer không
        CheckIfInTrainersView();

        // Kiểm tra xem có gặp quái trong cỏ không
        CheckForEncounters();
    }

    private void CheckIfInTrainersView()
    {
        // Cần đảm bảo GameLayers đã có FovLayer
        var collider = Physics2D.OverlapCircle(transform.position, 0.2f, GameLayers.i.FovLayer);
        if (collider != null)
        {
            // SỬA LỖI 2: Gọi đúng tên sự kiện đã khai báo (có chữ 's')
            // Bắn ra sự kiện để GameController xử lý
            OnEnterTrainersView?.Invoke(collider);
        }
    }

    private void CheckForEncounters()
    {
        if (Physics2D.OverlapCircle(transform.position, 0.2f, GameLayers.i.GrassLayer) != null)
        {
            if (UnityEngine.Random.Range(1, 101) <= 10)
            {
                character.Animator.SetBool("isMoving", false);
                OnEncoutered?.Invoke();
            }
        }
    }
}