using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
namespace Prototype2
{
    public class PauseMenu : MonoBehaviour
    {

        private bool isPaused = false;

        private void Start()
        {
            isPaused = false;
            Time.timeScale = 1;

            // Сразу скрываем панель
            if (pausePanel != null)
            {
                pausePanel.SetActive(false);
            }
            else
            {
                Debug.LogError("PausePanel не установлен в инспекторе!");
            }

            // Скрываем курсор в начале
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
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

                // Настраиваем CanvasGroup только при открытии
                if (isPaused)
                {
                    CanvasGroup cg = pausePanel.GetComponent<CanvasGroup>();
                    if (cg == null)
                        cg = pausePanel.AddComponent<CanvasGroup>();

                    cg.interactable = true;
                    cg.blocksRaycasts = true;
                    cg.ignoreParentGroups = false;

                    // Выбираем первую кнопку
                    if (firstSelectedButton != null)
                    {
                        EventSystem.current.SetSelectedGameObject(null);
                        EventSystem.current.SetSelectedGameObject(firstSelectedButton);
                    }
                }
            }

            Time.timeScale = isPaused ? 0 : 1;

            Cursor.lockState = isPaused ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = isPaused;

            Debug.Log(isPaused ? "Пауза включена" : "Пауза выключена");
        }

        public void ResumeGame()
        {
            if (isPaused)
                TogglePause();
        }

        public void ReturnToMainMenu()
        {
            Time.timeScale = 1;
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
}
