using TMPro;
using UnityEngine;

public class MainMenuUI : MonoBehaviour
{
    [Header("Main")]
    [SerializeField] private GameObject continueButton;   // ẩn khi không có save
    [SerializeField] private GameObject saveSlotPanel;    // SaveSlot
    [SerializeField] private GameObject confirmPanel;     // ContinueConfirm
    [SerializeField] private TMP_Text confirmText;        // Text câu hỏi trong ContinueConfirm
    [SerializeField] private GameObject playButton;
    [SerializeField] private GameObject exitButton;

    [SerializeField] private SaveSlotButton[] slots;      // Save_1, Save_2, Save_3

    private const string NewGameText = "Bạn có đồng ý bắt đầu màn chơi mới không?";
    private const string ContinueText = "Vào màn chơi đã lưu này?";

    private int pendingSlot = -1;   // -1 = confirm cho Chơi mới

    private void Start()
    {
        continueButton.SetActive(AnySaveExists());
        playButton.SetActive(true);
        exitButton.SetActive(true);

        saveSlotPanel.SetActive(false);
        confirmPanel.SetActive(false);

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
        AudioManager.Instance?.PlayButtonClick();
        RefreshSlots();

        continueButton.SetActive(false);
        playButton.SetActive(false);
        exitButton.SetActive(false);

        saveSlotPanel.SetActive(true);
        confirmPanel.SetActive(false);
    }

    // Gắn vào nút Chơi mới
    public void OnPlayPressed()
    {
        AudioManager.Instance?.PlayButtonClick();
        if (!AnySaveExists())
        {
            GameFlowManager.Instance.StartNewGame();
            return;
        }

        pendingSlot = -1;
        confirmText.text = NewGameText;
        confirmPanel.SetActive(true);
        playButton.SetActive(false);
        exitButton.SetActive(false);
        continueButton.SetActive(false);
    }

    // SaveSlotButton gọi lên
    public void OnSlotClicked(int slotIndex)
    {
        AudioManager.Instance?.PlayButtonClick();
        if (!SaveManager.Instance.HasData(slotIndex)) return;   // slot trống: không làm gì

        pendingSlot = slotIndex;
        saveSlotPanel.SetActive(false);
        confirmPanel.SetActive(true);
        confirmText.text = ContinueText;
        confirmPanel.SetActive(true);
    }

    // Gắn vào nút Đồng ý
    public void OnConfirmYes()
    {
        AudioManager.Instance?.PlayButtonClick();
        confirmPanel.SetActive(false);
        saveSlotPanel.SetActive(false);

        if (pendingSlot >= 0)
            GameFlowManager.Instance.ContinueFromSlot(pendingSlot);
        else
            GameFlowManager.Instance.StartNewGame();
    }

    // Gắn vào nút Không — slot context thì SaveSlot vẫn mở sẵn nên tự quay lại
    public void OnConfirmNo()
    {
        AudioManager.Instance?.PlayButtonClick();
        confirmPanel.SetActive(false);

        if (pendingSlot >= 0)
        {
            saveSlotPanel.SetActive(true);
        }
        else
        {
            continueButton.SetActive(AnySaveExists());
            playButton.SetActive(true);
            exitButton.SetActive(true);
        }
    }

    // Gắn vào nút Thoát
    public void OnExitPressed()
    {
        AudioManager.Instance?.PlayButtonClick();
        GameFlowManager.Instance?.QuitGame();
    }
}