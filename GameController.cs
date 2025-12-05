using UnityEngine;

public enum GameState { FreeRoam, Battle, Dialog, Cutscene } // Thêm Cutscene nếu cần chặn di chuyển khi Trainer nhìn thấy

public class GameController : MonoBehaviour
{
    [SerializeField] PlayerController playerController;
    [SerializeField] BattleSystem battleSystem;
    [SerializeField] Camera worldCamera;

    // Thêm tham chiếu DialogManager nếu chưa kéo trong Inspector (hoặc dùng Singleton như code cũ)
    // [SerializeField] DialogManager dialogManager; 

    GameState state;

    private void Start()
    {
        playerController.OnEncoutered += StartBattle;
        battleSystem.OnBattleOver += EndBattle;

        // --- ĐOẠN SỬA LỖI ---
        playerController.OnEnterTrainersView += (Collider2D trainerCollider) =>
        {
            var trainer = trainerCollider.GetComponentInParent<TrainerController>();
            if (trainer != null)
            {
                // Chặn người chơi di chuyển (Cần thiết!)
                state = GameState.Cutscene;

                // Gọi hàm chúng ta vừa viết
                StartCoroutine(trainer.TriggerTrainerBattle(playerController));
            }
        };
        // --------------------

        DialogManager.Instance.OnShowDialog += () =>
        {
            state = GameState.Dialog;
        };

        DialogManager.Instance.OnCloseDialog += () =>
        {
            if (state == GameState.Dialog)
                state = GameState.FreeRoam;
        };
    }

    // Hàm này dành cho Wild Monster (Gặp quái trong cỏ)
    void StartBattle()
    {
        state = GameState.Battle;
        battleSystem.gameObject.SetActive(true);
        worldCamera.gameObject.SetActive(false);

        var playerParty = playerController.GetComponent<MonsterParty>();

        // Tìm MapArea để lấy quái
        var wildMonster = FindFirstObjectByType<MapArea>().GetRandomWildMonster();

        battleSystem.StartBattle(playerParty, wildMonster);
    }

    // Bạn có thể cần thêm hàm này để Trainer gọi khi bắt đầu trận đấu
    // Vì hàm StartBattle() ở trên đang tự random quái (sai logic với Trainer)
    public void StartTrainerBattle(TrainerController trainer)
    {
        state = GameState.Battle;
        battleSystem.gameObject.SetActive(true);
        worldCamera.gameObject.SetActive(false);

        var playerParty = playerController.GetComponent<MonsterParty>();
        var trainerParty = trainer.GetComponent<MonsterParty>(); // Lấy party của Trainer

        // Gọi hàm StartTrainerBattle bên BattleSystem (bạn cần viết hàm này bên BattleSystem nếu chưa có)
        // battleSystem.StartTrainerBattle(playerParty, trainerParty); 
    }

    void EndBattle(bool won)
    {
        state = GameState.FreeRoam;
        battleSystem.gameObject.SetActive(false);
        worldCamera.gameObject.SetActive(true);
    }

    private void Update()
    {
        if (state == GameState.FreeRoam)
        {
            playerController.HandleUpdate();
        }
        else if (state == GameState.Battle)
        {
            battleSystem.HandleUpdate();
        }
        else if (state == GameState.Dialog)
        {
            DialogManager.Instance.HandleUpdate();
        }
        // Cutscene thì không làm gì cả, chặn Input
    }
}