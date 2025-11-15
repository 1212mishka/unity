using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

namespace Prototype5
{
    public class Pause : MonoBehaviour
    {
        [SerializeField] private GameObject pausePanel;
        private bool isPaused = false;

        private void Start()
        {
            isPaused = false;
            Time.timeScale = 1;

            // ✅ Устанавливаем курсор видимым и свободным один раз в начале игры.
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            if (pausePanel != null)
                pausePanel.SetActive(false);
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
                TogglePause();
        }

        public void TogglePause()
        {
            isPaused = !isPaused;

            if (pausePanel != null)
            {
                pausePanel.SetActive(isPaused);

                if (isPaused)
                {
                    CanvasGroup cg = pausePanel.GetComponent<CanvasGroup>();
                    if (cg == null)
                        cg = pausePanel.AddComponent<CanvasGroup>();

                    cg.interactable = true;
                    cg.blocksRaycasts = true;
                    cg.ignoreParentGroups = false;
                }
            }

            Time.timeScale = isPaused ? 0 : 1;

            // ❌ Управление курсором удалено, чтобы он всегда оставался видимым и свободным.
        }


        public void ResumeGame()
        {
            if (isPaused)
                TogglePause();
        }

        public void ReturnToMainMenu()
        {
            Time.timeScale = 1;

            // ✅ Убедимся, что курсор виден, если вдруг улетел в другое место
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            SceneManager.LoadScene("MainMenu");
        }

        public void QuitGame()
        {
            Application.Quit();

#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
        }

        public void TestButton(string buttonName)
        {
            Debug.Log($"Кнопка '{buttonName}' работает!");
        }
    }
}