using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SaveSlotButton : MonoBehaviour
{
    [SerializeField] private int slotIndex;            // 0, 1, 2
    [SerializeField] private GameObject progressRoot;  // Progress_1/2/3
    [SerializeField] private TMP_Text progressText;    // Text trong Progress
    [SerializeField] private Button deleteButton;      // nút Xóa bên phải slot

    private MainMenuUI menu;

    private void Awake()
    {
        menu = GetComponentInParent<MainMenuUI>();
        GetComponent<Button>().onClick.AddListener(() => menu.OnSlotClicked(slotIndex));

        if (deleteButton != null)
            deleteButton.onClick.AddListener(() => menu.OnDeleteClicked(slotIndex));
    }

    public void Refresh()
    {
        SaveData data = SaveManager.Instance.Load(slotIndex);
        bool has = data != null;

        progressRoot.SetActive(has);
        if (deleteButton != null) deleteButton.gameObject.SetActive(has); // chỉ hiện khi có file save
        if (has) progressText.text = "- " + data.sceneName;
    }
}