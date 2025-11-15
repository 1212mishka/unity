using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Menumain : MonoBehaviour
{
        [Header("Налаштування")]
        [SerializeField] private float clickDelay = 0.2f;

        private bool isLoading = false;

        // Методи для кнопок
        public void LoadPrototype1() => LoadScene(1);
        public void LoadPrototype2() => LoadScene(2);
        public void LoadPrototype3() => LoadScene(3);
        public void LoadPrototype4() => LoadScene(4);
        public void LoadPrototype5() => LoadScene(5);

        private void LoadScene(int sceneIndex)
        {
            if (isLoading) return;

            // Проверка, существует ли индекс в Build Settings
            if (sceneIndex >= 0 && sceneIndex < SceneManager.sceneCountInBuildSettings)
            {
                StartCoroutine(LoadSceneWithDelay(sceneIndex));
            }
            else
            {
                Debug.LogError($"Сцена с индексом {sceneIndex} отсутствует в Build Settings!");
            }
        }

        private IEnumerator LoadSceneWithDelay(int sceneIndex)
        {
            isLoading = true;
            yield return new WaitForSeconds(clickDelay);

            Debug.Log($"Загружаю сцену по индексу {sceneIndex}");

            // Загрузка по индексу — пробелы, имена не важны
            SceneManager.LoadScene(sceneIndex);
        }

        public void QuitGame()
        {
            Debug.Log("Вихід з гри");
            Application.Quit();

#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
        }
    }

