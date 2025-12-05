using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum BattleState { Start, ActionSelection, MoveSelection, CodingTest, PerformMove, Busy, PartyScreen, Bag }

public class BattleSystem : MonoBehaviour
{
    [SerializeField] BattleUnit playerUnit;
    [SerializeField] BattleUnit enemyUnit;

    // Đã xóa biến Hud riêng lẻ, giờ truy cập qua Unit
    [SerializeField] BattleDialogBox dialogBox;
    [SerializeField] PartyScreen partyScreen;

    [Header("Hệ thống giáo dục")]
    [SerializeField] CodingUIManager codingUIManager;
    [SerializeField] List<QuestionData> questions;

    public event Action<bool> OnBattleOver;

    BattleState state;
    int currentMove;

    MonsterParty playerParty;
    MonsterParty TrainerParty;
    Monster wildMonster;
    int currentMember;

    bool isTrainerBattle = false;
    PlayerController player;
    TrainerController trainer;

    public void StartBattle(MonsterParty playerParty, Monster wildMonster)
    {
        this.playerParty = playerParty;
        this.wildMonster = wildMonster;
        StartCoroutine(SetUpBattle());
    }
    public void StartTrainerBattle(MonsterParty playerParty, MonsterParty trainerParty)
    {
        this.playerParty = playerParty ;
        this.trainerParty = trainerParty ;
    }
    public IEnumerator SetUpBattle()
    {
        // Unit tự setup HUD bên trong hàm này rồi
        playerUnit.Setup(playerParty.GetHealthyMonster());
        enemyUnit.Setup(wildMonster);

        dialogBox.SetMoveName(playerUnit.Monster.Moves);
        partyScreen.Init();

        yield return dialogBox.TypeDialog($"Ban Da trieu hoi {playerUnit.Monster.Base.Name}");

        ActionSelection();
    }

    public void HandleUpdate()
    {
        if (state == BattleState.ActionSelection)
        {
            HandleActionSelection();
        }
        else if (state == BattleState.MoveSelection)
        {
            HandleMoveSelection();
        }
        else if (state == BattleState.PartyScreen)
        {
            HandlePartySelection();
        }
    }

    void ActionSelection()
    {
        state = BattleState.ActionSelection;
        dialogBox.EnableDialogText(true);
        dialogBox.EnableMoveSelector(false);
        dialogBox.EnableActionSelector(true);

        currentMove = 0;
        dialogBox.UpdateActionSelection(currentMove);
        StartCoroutine(dialogBox.TypeDialog("Hay chon hanh dong"));
    }

    void MoveSelection()
    {
        state = BattleState.MoveSelection;
        dialogBox.EnableActionSelector(false);
        dialogBox.EnableDialogText(false);
        dialogBox.EnableMoveSelector(true);

        currentMove = 0;
        dialogBox.UpdateMoveSelection(currentMove, playerUnit.Monster.Moves[currentMove]);
    }

    void OpenPartyScreen()
    {
        state = BattleState.PartyScreen;
        partyScreen.SetPartyData(playerParty.Monsters);
        partyScreen.gameObject.SetActive(true);
    }

    void OpenBag()
    {
        state = BattleState.Bag;
        Debug.Log("Mo giao dien Tui do");
    }

    IEnumerator StartCodingTest()
    {
        state = BattleState.CodingTest;

        yield return dialogBox.TypeDialog("Giải mã để kích hoạt chiêu thức!");

        if (questions.Count == 0)
        {
            Debug.LogError("Chưa có câu hỏi nào trong danh sách!");
            StartCoroutine(PerformPlayerMove(1.0f));
            yield break;
        }
        QuestionData randomQ = questions[UnityEngine.Random.Range(0, questions.Count)];

        bool isAnswered = false;
        bool isCorrect = false;

        codingUIManager.OpenCodingPanel(randomQ, (result) =>
        {
            isCorrect = result;
            isAnswered = true;
        });

        yield return new WaitUntil(() => isAnswered);

        float damageMultiplier = 1.0f;

        if (isCorrect)
        {
            yield return dialogBox.TypeDialog("Code chính xác! Sức mạnh tối đa!");
            damageMultiplier = 1.5f;
        }
        else
        {
            yield return dialogBox.TypeDialog("Lỗi cú pháp (Syntax Error)! Chiêu thức bị yếu đi...");
            damageMultiplier = 0.5f;
        }

        StartCoroutine(PerformPlayerMove(damageMultiplier));
    }

    IEnumerator PerformPlayerMove(float damageMultiplier)
    {
        state = BattleState.PerformMove;
        var move = playerUnit.Monster.Moves[currentMove];
        move.PP--;

        yield return dialogBox.TypeDialog($"{playerUnit.Monster.Base.Name} su dung {move.Base.name}!");

        playerUnit.PlayAttackAnimation();
        yield return new WaitForSeconds(1f);

        enemyUnit.PlayHitAnimation();

        var damageDetails = enemyUnit.Monster.TakeDamage(move, playerUnit.Monster, damageMultiplier);

        // --- CẬP NHẬT MÁU THÔNG QUA UNIT ---
        yield return enemyUnit.Hud.UpdateHP();
        // -----------------------------------

        yield return ShowDamageDetails(damageDetails);

        if (damageDetails.Fainted)
        {
            yield return dialogBox.TypeDialog($"{enemyUnit.Monster.Base.Name} guc nga");
            yield return enemyUnit.PlayFaintAnimation();
            yield return new WaitForSeconds(2f);

            OnBattleOver(true);
            yield break;
        }

        yield return StartCoroutine(EnemyMove());
    }

    IEnumerator EnemyMove()
    {
        state = BattleState.PerformMove;

        var move = enemyUnit.Monster.GetRandomMove();
        if (move == null)
        {
            yield return dialogBox.TypeDialog($"{enemyUnit.Monster.Base.Name} khong biet lam gi ca!");
            ActionSelection();
            yield break;
        }

        move.PP--;
        dialogBox.EnableMoveSelector(false);
        dialogBox.EnableActionSelector(false);
        dialogBox.EnableDialogText(true);

        yield return dialogBox.TypeDialog($"{enemyUnit.Monster.Base.Name} su dung {move.Base.name}!");

        enemyUnit.PlayAttackAnimation();
        yield return new WaitForSeconds(1f);

        playerUnit.PlayHitAnimation();

        var damageDetails = playerUnit.Monster.TakeDamage(move, enemyUnit.Monster);

        // --- CẬP NHẬT MÁU THÔNG QUA UNIT ---
        yield return playerUnit.Hud.UpdateHP();
        // -----------------------------------

        yield return ShowDamageDetails(damageDetails);

        if (damageDetails.Fainted)
        {
            yield return dialogBox.TypeDialog($"{playerUnit.Monster.Base.Name} guc nga");
            yield return playerUnit.PlayFaintAnimation();
            yield return new WaitForSeconds(2f);

            var nextMonster = playerParty.GetHealthyMonster();
            if (nextMonster != null)
            {
                OpenPartyScreen();
            }
            else
            {
                OnBattleOver(false);
            }
            yield break;
        }

        ActionSelection();
    }

    IEnumerator ShowDamageDetails(DamageDetails damageDetails)
    {
        if (damageDetails.Critical > 1f)
            yield return dialogBox.TypeDialog("Don danh bao kich");

        if (damageDetails.TypeEffectiveness > 1f)
            yield return dialogBox.TypeDialog("Don Danh duoc tang manh hieu ung");
        else if (damageDetails.TypeEffectiveness < 1f)
            yield return dialogBox.TypeDialog("Don danh bi giam di do bi khac he");
    }

    void HandleActionSelection()
    {
        if (Input.GetKeyDown(KeyCode.RightArrow)) ++currentMove;
        else if (Input.GetKeyDown(KeyCode.LeftArrow)) --currentMove;
        else if (Input.GetKeyDown(KeyCode.DownArrow)) currentMove += 2;
        else if (Input.GetKeyDown(KeyCode.UpArrow)) currentMove -= 2;

        currentMove = Mathf.Clamp(currentMove, 0, 3);
        dialogBox.UpdateActionSelection(currentMove);

        if (Input.GetKeyDown(KeyCode.Z))
        {
            if (currentMove == 0) MoveSelection();
            else if (currentMove == 1) OpenBag();
            else if (currentMove == 2) OpenPartyScreen();
            else if (currentMove == 3) StartCoroutine(RunMove());
        }
    }

    void HandleMoveSelection()
    {
        if (Input.GetKeyDown(KeyCode.RightArrow)) ++currentMove;
        else if (Input.GetKeyDown(KeyCode.LeftArrow)) --currentMove;
        else if (Input.GetKeyDown(KeyCode.DownArrow)) currentMove += 2;
        else if (Input.GetKeyDown(KeyCode.UpArrow)) currentMove -= 2;

        currentMove = Mathf.Clamp(currentMove, 0, playerUnit.Monster.Moves.Count - 1);
        dialogBox.UpdateMoveSelection(currentMove, playerUnit.Monster.Moves[currentMove]);

        if (Input.GetKeyDown(KeyCode.Z))
        {
            dialogBox.EnableMoveSelector(false);
            dialogBox.EnableDialogText(true);
            StartCoroutine(StartCodingTest());
        }
        else if (Input.GetKeyDown(KeyCode.X))
        {
            if (playerUnit.Monster.HP <= 0)
            {
                partyScreen.SetMessageText("Bạn phải chọn một Pokemon để ra trận!");
                return;
            }
            partyScreen.gameObject.SetActive(false);
            ActionSelection();
        }
    }
    IEnumerator RunMove()
    {
        state = BattleState.Busy; // Khóa không cho người chơi bấm linh tinh

        yield return dialogBox.TypeDialog("Đang cố chạy trốn...");
        yield return new WaitForSeconds(1f);

        // --- KHÔNG CẦN TÍNH TOÁN GÌ CẢ, LUÔN LUÔN THÀNH CÔNG ---

        yield return dialogBox.TypeDialog("Chạy trốn thành công!");
        yield return new WaitForSeconds(1.5f);

        // Kết thúc trận đấu và thoát ra
        OnBattleOver(true);
    }
    void HandlePartySelection()
    {
        if (Input.GetKeyDown(KeyCode.RightArrow)) ++currentMember;
        else if (Input.GetKeyDown(KeyCode.LeftArrow)) --currentMember;
        else if (Input.GetKeyDown(KeyCode.DownArrow)) currentMember += 2;
        else if (Input.GetKeyDown(KeyCode.UpArrow)) currentMember -= 2;

        currentMember = Mathf.Clamp(currentMember, 0, playerParty.Monsters.Count - 1);
        partyScreen.UpdateMemberSelection(currentMember);

        if (Input.GetKeyDown(KeyCode.Z))
        {
            var selectedMember = playerParty.Monsters[currentMember];
            if (selectedMember.HP <= 0)
            {
                partyScreen.SetMessageText("Bạn không thể triệu hồi quái thú này");
                return;
            }
            if (selectedMember == playerUnit.Monster)
            {
                partyScreen.SetMessageText("Bạn Không thể triệu hồi quái thú giống hệt ");
                return;
            }
            partyScreen.gameObject.SetActive(false);
            state = BattleState.Busy;
            StartCoroutine(SwitchMonster(selectedMember));
        }
        else if (Input.GetKeyDown(KeyCode.X))
        {
            if (playerUnit.Monster.HP <= 0)
            {
                partyScreen.SetMessageText("Bạn phải chọn một Pokemon để ra trận!");
                return;
            }
            partyScreen.gameObject.SetActive(false);
            ActionSelection();
        }
    }

    IEnumerator SwitchMonster(Monster newMonster)
    {
        if (playerUnit.Monster.HP > 0)
        {
            yield return dialogBox.TypeDialog($"Trở lại {playerUnit.Monster.Base.Name}");
            playerUnit.PlayFaintAnimation();
            yield return new WaitForSeconds(2f);
        }

        playerUnit.Setup(newMonster);
        // Lưu ý: Trong hàm Setup đã gọi hud.SetData rồi, nhưng nếu bạn muốn gọi lại cũng không sao.
        // Để chắc chắn, tôi sẽ gọi thông qua Unit
        playerUnit.Hud.SetData(newMonster);

        dialogBox.SetMoveName(newMonster.Moves);
        yield return dialogBox.TypeDialog($"Chiến đấu đi {newMonster.Base.Name}");

        StartCoroutine(EnemyMove());
    }
}