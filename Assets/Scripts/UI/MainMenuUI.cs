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
    private const string DeleteText = "Bạn có chắc chắn muốn xóa dữ liệu chơi này không?";

    private enum ConfirmMode { NewGame, Continue, Delete }
    private ConfirmMode mode;
    private int pendingSlot = -1;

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

    private void ShowMainButtons()
    {
        continueButton.SetActive(AnySaveExists());
        playButton.SetActive(true);
        exitButton.SetActive(true);
    }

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

    public void OnBackPressed()
    {
        AudioManager.Instance?.PlayButtonClick();
        saveSlotPanel.SetActive(false);
        confirmPanel.SetActive(false);
        ShowMainButtons();
    }

    public void OnPlayPressed()
    {
        AudioManager.Instance?.PlayButtonClick();
        if (!AnySaveExists())
        {
            GameFlowManager.Instance.StartNewGame();
            return;
        }

        mode = ConfirmMode.NewGame;
        pendingSlot = -1;
        confirmText.text = NewGameText;
        confirmPanel.SetActive(true);
        playButton.SetActive(false);
        exitButton.SetActive(false);
        continueButton.SetActive(false);
    }

    public void OnSlotClicked(int slotIndex)
    {
        AudioManager.Instance?.PlayButtonClick();
        if (!SaveManager.Instance.HasData(slotIndex)) return;   // slot trống: Không làm gì

        mode = ConfirmMode.Continue;
        pendingSlot = slotIndex;
        saveSlotPanel.SetActive(false);
        confirmText.text = ContinueText;
        confirmPanel.SetActive(true);
    }

    public void OnDeleteClicked(int slotIndex)
    {
        AudioManager.Instance?.PlayButtonClick();
        if (!SaveManager.Instance.HasData(slotIndex)) return;

        mode = ConfirmMode.Delete;
        pendingSlot = slotIndex;
        saveSlotPanel.SetActive(false);
        confirmText.text = DeleteText;
        confirmPanel.SetActive(true);
    }

    public void OnConfirmYes()
    {
        AudioManager.Instance?.PlayButtonClick();

        if (mode == ConfirmMode.Delete)
        {
            SaveManager.Instance.Delete(pendingSlot);
            pendingSlot = -1;
            confirmPanel.SetActive(false);
            RefreshSlots();

            if (AnySaveExists())
                saveSlotPanel.SetActive(true);      // còn save: Quay lại danh sách slot
            else
                ShowMainButtons();                  // hết save: Về main menu
            return;
        }

        confirmPanel.SetActive(false);
        saveSlotPanel.SetActive(false);

        if (mode == ConfirmMode.Continue)
            GameFlowManager.Instance.ContinueFromSlot(pendingSlot);
        else
            GameFlowManager.Instance.StartNewGame();
    }

    public void OnConfirmNo()
    {
        AudioManager.Instance?.PlayButtonClick();
        confirmPanel.SetActive(false);

        if (mode == ConfirmMode.Continue || mode == ConfirmMode.Delete)
        {
            pendingSlot = -1;
            saveSlotPanel.SetActive(true);
        }
        else
        {
            ShowMainButtons();
        }
    }

    public void OnExitPressed()
    {
        AudioManager.Instance?.PlayButtonClick();
        GameFlowManager.Instance?.QuitGame();
    }
}