using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using System;

public enum NPCState { Idle, Walking, Dialog }

public class NPCController : MonoBehaviour, Interactable
{
    [SerializeField] Dialog dialog;
    [SerializeField] List<Sprite> sprites; // Danh sách ảnh cho NPC

    [Header("Movement AI")]
    [SerializeField] List<Vector2> movementPattern;
    [SerializeField] float timeBetweenPattern;

    NPCState state;
    float idleTimer = 0f;
    int currentPattern = 0;

    Character character;
    SpriteAnimator spriteAnimator; // Animator riêng cho NPC

    private void Awake()
    {
        character = GetComponent<Character>();
    }

    private void Start()
    {
        // Khởi tạo SpriteAnimator nếu có danh sách ảnh
        if (sprites != null && sprites.Count > 0)
        {
            spriteAnimator = new SpriteAnimator(sprites, GetComponent<SpriteRenderer>());
            spriteAnimator.Start();
        }
    }

    private void Update()
    {
        // --- AN TOÀN TUYỆT ĐỐI ---
        if (character == null) return;

        // Cập nhật Sprite Animator nếu có
        if (spriteAnimator != null)
        {
            spriteAnimator.HandleUpdate();
        }

        if (state == NPCState.Dialog) return;

        if (state == NPCState.Idle)
        {
            idleTimer += Time.deltaTime;
            if (idleTimer > timeBetweenPattern)
            {
                idleTimer = 0f;
                if (movementPattern != null && movementPattern.Count > 0)
                    StartCoroutine(Walk());
            }
        }

        character.HandleUpdate();
    }

    IEnumerator Walk()
    {
        state = NPCState.Walking;
        Vector2 nextMove = movementPattern[currentPattern];
        yield return character.Move(nextMove);
        currentPattern = (currentPattern + 1) % movementPattern.Count;
        state = NPCState.Idle;
    }

    public void Interact(Transform initiator) // Sửa: Nhận thêm biến 'initiator' (người gọi)
    {
        if (state == NPCState.Idle)
        {
            state = NPCState.Dialog;

            
            character.LookTowards(initiator.position);
            // ---------------------

            DialogManager.Instance.ShowDialog(dialog);

            Action onDialogClose = null;
            onDialogClose = () =>
            {
                if (this == null) return;
                state = NPCState.Idle;
                DialogManager.Instance.OnCloseDialog -= onDialogClose;
            };

            DialogManager.Instance.OnCloseDialog += onDialogClose;
        }
    }
}