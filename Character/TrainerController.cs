using System; // Để dùng Action
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrainerController : MonoBehaviour, Interactable
{
    [Header("Components")]
    [SerializeField] GameObject exclamation; // Kéo cái hình dấu chấm than vào đây
    [SerializeField] GameObject fov;         // Vùng nhìn thấy của Trainer (Field of View)

    [Header("Dialogs")]
    [SerializeField] Dialog dialogIntro;     // Thoại trước khi đánh
    [SerializeField] Dialog dialogLost;      // Thoại sau khi Trainer thua
    [SerializeField] Dialog dialogAfter;     // Thoại khi quay lại nói chuyện sau này

    Character character;
    bool battleLost = false; // Biến kiểm tra xem Trainer đã thua chưa

    private void Awake()
    {
        character = GetComponent<Character>();
    }

    private void Start()
    {
        // Ẩn dấu chấm than đi lúc đầu
        exclamation.SetActive(false);
    }

    // --- HÀM 1: KÍCH HOẠT THÁCH ĐẤU (Được gọi từ GameController) ---
    public IEnumerator TriggerTrainerBattle(PlayerController player)
    {
        // 1. Hiện dấu chấm than gây bất ngờ
        exclamation.SetActive(true);
        yield return new WaitForSeconds(0.5f); // Đợi 0.5 giây
        exclamation.SetActive(false);

        // 2. Tính toán đường đi đến chỗ người chơi
        // Lấy vị trí người chơi trừ vị trí mình -> Ra vector khoảng cách
        var diff = player.transform.position - transform.position;

        // Di chuyển đến ô liền kề người chơi (Cách 1 ô)
        // moveVec = Vector tổng - 1 đơn vị hướng đó
        var moveVec = diff - diff.normalized;

        // Làm tròn số để đảm bảo đi đúng ô lưới (Grid)
        moveVec = new Vector2(Mathf.Round(moveVec.x), Mathf.Round(moveVec.y));

        // Gọi Character để di chuyển
        yield return character.Move(moveVec);

        // 3. Hiện hội thoại thách đấu
        DialogManager.Instance.ShowDialog(dialogIntro);

        // 4. Đăng ký sự kiện: Khi nói xong -> Vào trận đánh
        Action onDialogClose = null;
        onDialogClose = () =>
        {
            DialogManager.Instance.OnCloseDialog -= onDialogClose; // Hủy đăng ký

            // Bắt đầu trận chiến (Gọi hàm bên GameController)
            Debug.Log("Bắt đầu trận đấu Trainer!");

            // TODO: Kết nối với BattleSystem tại đây
            // GameController.Instance.StartTrainerBattle(this);
        };
        DialogManager.Instance.OnCloseDialog += onDialogClose;
    }

    // --- HÀM 2: TƯƠNG TÁC THỦ CÔNG (Khi bấm Z) ---
    public void Interact()
    {
        if (!battleLost)
        {
            // Nếu chưa đánh bại thì nói câu thách đấu (nhưng không tự đi lại)
            DialogManager.Instance.ShowDialog(dialogIntro);
        }
        else
        {
            // Nếu đánh bại rồi thì nói chuyện phiếm
            DialogManager.Instance.ShowDialog(dialogAfter);
        }
    }

    // Hàm xử lý khi Trainer thua (GameController sẽ gọi hàm này sau trận đấu)
    public void BattleLost()
    {
        battleLost = true;
        fov.gameObject.SetActive(false); // Tắt vùng nhìn để không bắt nạt người chơi nữa
        DialogManager.Instance.ShowDialog(dialogLost);
    }
}