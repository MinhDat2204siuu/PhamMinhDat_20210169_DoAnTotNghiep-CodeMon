using System.Collections.Generic;
using UnityEngine;

public class CharacterAnimator : MonoBehaviour
{
    [SerializeField] List<Sprite> walkDownSprites;
    [SerializeField] List<Sprite> walkUpSprites;
    [SerializeField] List<Sprite> walkRightSprites;
    [SerializeField] List<Sprite> walkLeftSprites;

    // Các tham số trạng thái
    public float MoveX { get; set; }
    public float MoveY { get; set; }
    public bool IsMoving { get; set; }

    // Các bộ animation
    SpriteAnimator walkDownAnim;
    SpriteAnimator walkUpAnim;
    SpriteAnimator walkRightAnim;
    SpriteAnimator walkLeftAnim;

    SpriteAnimator currentAnim;
    bool wasMoving; // Biến để kiểm tra trạng thái cũ

    SpriteRenderer spriteRenderer;

    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        walkDownAnim = new SpriteAnimator(walkDownSprites, spriteRenderer);
        walkUpAnim = new SpriteAnimator(walkUpSprites, spriteRenderer);
        walkRightAnim = new SpriteAnimator(walkRightSprites, spriteRenderer);
        walkLeftAnim = new SpriteAnimator(walkLeftSprites, spriteRenderer);

        // Khởi tạo mặc định để tránh lỗi Null
        currentAnim = walkDownAnim;
    }

    private void Update()
    {
        var prevAnim = currentAnim;

        // Chọn Animation dựa trên hướng
        if (MoveX == 1)
            currentAnim = walkRightAnim;
        else if (MoveX == -1)
            currentAnim = walkLeftAnim;
        else if (MoveY == 1)
            currentAnim = walkUpAnim;
        else if (MoveY == -1)
            currentAnim = walkDownAnim;

        // Nếu thay đổi hướng hoặc thay đổi trạng thái di chuyển -> Reset lại animation
        if (currentAnim != prevAnim || IsMoving != wasMoving)
        {
            currentAnim.Start();
        }

        if (IsMoving)
        {
            currentAnim.HandleUpdate();
        }
        else
        {
            // Khi đứng yên, hiện frame đầu tiên của hướng đó
            spriteRenderer.sprite = currentAnim.Frames[0];
        }

        wasMoving = IsMoving; // Lưu trạng thái để so sánh vòng sau
    }

    // --- THÊM CÁC HÀM NÀY ĐỂ TƯƠNG THÍCH VỚI SCRIPT CHARACTER ---
    public void SetFloat(string name, float value)
    {
        if (name == "moveX") MoveX = value;
        else if (name == "moveY") MoveY = value;
    }

    public void SetBool(string name, bool value)
    {
        if (name == "isMoving") IsMoving = value;
    }
}