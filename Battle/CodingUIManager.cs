using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CodingUIManager : MonoBehaviour
{
    [Header("UI References (Kéo thả vào đây)")]
    [SerializeField] GameObject codingExercisePanel;
    [SerializeField] TextMeshProUGUI questionText;

    [Header("Code Block Area")]
    [SerializeField] TextMeshProUGUI staticCodeText; // Dòng code tĩnh phía trên
    [SerializeField] TextMeshProUGUI prefixText;     // Đoạn đầu
    [SerializeField] TMP_InputField answerInputField;// Ô điền
    [SerializeField] TextMeshProUGUI suffixText;     // Đoạn đuôi

    [Header("Multiple Choice Area")]
    [SerializeField] Transform optionsArea;          // Nơi chứa các nút
    [SerializeField] GameObject optionButtonPrefab;  // Nút mẫu (Prefab)

    private QuestionData currentQuestion;
    private Action<bool> onResultCallback;

    // --- HÀM 1: KHỞI TẠO (Sẽ được gọi từ BattleSystem) ---
    public void OpenCodingPanel(QuestionData question, Action<bool> callback)
    {
        codingExercisePanel.SetActive(true);
        currentQuestion = question;
        onResultCallback = callback;

        // 1. Hiển thị nội dung cơ bản
        questionText.text = question.questionTitle;
        prefixText.text = question.codePrefix;
        suffixText.text = question.codeSuffix;

        // (Tạm thời để trống dòng này hoặc bạn có thể thêm field vào QuestionData sau)
        staticCodeText.text = "int a = 5; int b = 10;";

        // Reset ô điền
        answerInputField.text = "";

        // 2. Kiểm tra loại câu hỏi để setup giao diện
        if (question.type == QuestionType.Typing)
        {
            SetupTypingMode();
        }
        else
        {
            SetupMultipleChoiceMode();
        }
    }

    // --- HÀM 2: CHẾ ĐỘ GÕ PHÍM ---
    void SetupTypingMode()
    {
        // Cho phép gõ
        answerInputField.readOnly = false;

        // Ẩn khu vực trắc nghiệm
        optionsArea.gameObject.SetActive(false);

        // Tự động focus vào ô nhập để người chơi gõ luôn
        answerInputField.Select();
        answerInputField.ActivateInputField();
    }

    // --- HÀM 3: CHẾ ĐỘ TRẮC NGHIỆM ---
    void SetupMultipleChoiceMode()
    {
        // Khóa không cho gõ (chỉ được nhìn)
        answerInputField.readOnly = true;

        // Hiện khu vực trắc nghiệm
        optionsArea.gameObject.SetActive(true);

        // Xóa các nút cũ (nếu có)
        foreach (Transform child in optionsArea)
        {
            Destroy(child.gameObject);
        }

        // Tạo nút mới từ danh sách Options trong Data
        if (currentQuestion.options != null)
        {
            foreach (string optionText in currentQuestion.options)
            {
                // Tạo nút
                GameObject btnObj = Instantiate(optionButtonPrefab, optionsArea);

                // Đổi tên nút
                btnObj.GetComponentInChildren<TextMeshProUGUI>().text = optionText;

                // Gắn sự kiện Click
                Button btn = btnObj.GetComponent<Button>();
                btn.onClick.AddListener(() => OnOptionSelected(optionText));
            }
        }
    }

    // Khi người chơi bấm nút chọn đáp án
    void OnOptionSelected(string answer)
    {
        answerInputField.text = answer; // Điền chữ vào ô
    }

    // --- HÀM 4: NỘP BÀI (Gắn vào nút Submit) ---
    public void OnSubmitButton()
    {
        if (currentQuestion == null) return;

        string playerAnswer = answerInputField.text.Trim(); // Xóa khoảng trắng thừa

        // So sánh đáp án (Bỏ qua viết hoa/thường)
        bool isCorrect = playerAnswer.Equals(currentQuestion.correctAnswer, StringComparison.OrdinalIgnoreCase);

        // Tắt bảng
        codingExercisePanel.SetActive(false);

        // Báo kết quả về BattleSystem
        if (onResultCallback != null)
        {
            onResultCallback(isCorrect);
        }
    }
}