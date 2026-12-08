using TMPro;
using UnityEngine;

public class MainMenuUI : MonoBehaviour
{
    [Header("Main")]
    [SerializeField] private GameObject continueButton;   // ẩn khi không có save
    [SerializeField] private GameObject saveSlotPanel;    // SaveSlot
    [SerializeField] private GameObject confirmPanel;     // ContinueConfirm
    [SerializeField] private TMP_Text confirmText;        // Text câu hỏi trong ContinueConfirm

    [SerializeField] private SaveSlotButton[] slots;      // Save_1, Save_2, Save_3

    private const string NewGameText = "Bạn có đồng ý bắt đầu màn chơi mới không?";
    private const string ContinueText = "Vào màn chơi đã lưu này?";

    private int pendingSlot = -1;   // -1 = confirm cho Chơi mới

    private void Start()
    {
        confirmPanel.SetActive(false);
        saveSlotPanel.SetActive(false);
        continueButton.SetActive(AnySaveExists());
        RefreshSlots();
    }

    private bool AnySaveExists()
    {
        for (int i = 0; i < slots.Length; i++)
            if (SaveManager.Instance.HasData(i)) return true;
        return false;
    }

    private void RefreshSlots()
    {
        foreach (SaveSlotButton slot in slots)
            slot.Refresh();
    }

    // Gắn vào nút Tiếp tục
    public void OnContinuePressed()
    {
        RefreshSlots();
        saveSlotPanel.SetActive(true);
    }

    // Gắn vào nút Chơi mới
    public void OnPlayPressed()
    {
        if (!AnySaveExists())
        {
            GameFlowManager.Instance.StartNewGame();
            return;
        }

        pendingSlot = -1;
        confirmText.text = NewGameText;
        confirmPanel.SetActive(true);
    }

    // SaveSlotButton gọi lên
    public void OnSlotClicked(int slotIndex)
    {
        if (!SaveManager.Instance.HasData(slotIndex)) return;   // slot trống: không làm gì

        pendingSlot = slotIndex;
        confirmText.text = ContinueText;
        confirmPanel.SetActive(true);
    }

    // Gắn vào nút Đồng ý
    public void OnConfirmYes()
    {
        confirmPanel.SetActive(false);
        saveSlotPanel.SetActive(false);

        if (pendingSlot >= 0)
            GameFlowManager.Instance.ContinueFromSlot(pendingSlot);
        else
            GameFlowManager.Instance.StartNewGame();
    }

    // Gắn vào nút Không — slot context thì SaveSlot vẫn mở sẵn nên tự quay lại
    public void OnConfirmNo() => confirmPanel.SetActive(false);

    // Gắn vào nút Thoát
    public void OnExitPressed() => GameFlowManager.Instance?.QuitGame();
}