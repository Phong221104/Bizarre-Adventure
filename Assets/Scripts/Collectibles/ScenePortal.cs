using UnityEngine;
using UnityEngine.SceneManagement;

public class ScenePortal : MonoBehaviour
{
    [SerializeField] private string targetSceneName;
    private bool used;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (used || !collision.CompareTag("Player"))
            return;

        if (string.IsNullOrEmpty(targetSceneName))
            return;

        used = true;

        if (GameFlowManager.Instance != null)
            GameFlowManager.Instance.GoToLevel(targetSceneName);
        else
            SceneManager.LoadScene(targetSceneName);
    }
}