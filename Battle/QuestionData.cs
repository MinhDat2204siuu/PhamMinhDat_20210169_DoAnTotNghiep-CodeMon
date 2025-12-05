using UnityEngine;

// 1. Tạo Enum để phân loại câu hỏi
public enum QuestionType
{
    Typing,         // Dạng 1: Người chơi tự gõ phím
    MultipleChoice  // Dạng 2: Người chơi chọn nút
}

[CreateAssetMenu(fileName = "New Question", menuName = "CodeMon/Question")]
public class QuestionData : ScriptableObject
{
    [Header("Cấu hình chung")]
    public QuestionType type; // Chọn loại bài ở đây
    [TextArea(2, 3)] public string questionTitle; // Đề bài
    public string correctAnswer; // Đáp án đúng

    [Header("Hiển thị Code")]
    // Ví dụ: "double result = Math."
    [TextArea(1, 5)] public string codePrefix;

    // Ví dụ: "(5, 10);"
    [TextArea(1, 5)] public string codeSuffix;

    [Header("Chỉ dành cho Trắc Nghiệm")]
    // Danh sách các đáp án gây nhiễu (Bao gồm cả đáp án đúng)
    // Ví dụ: "Min", "Max", "Sqrt", "Abs"
    public string[] options;
}