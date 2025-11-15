using UnityEngine;

namespace Prototype2
{
    [RequireComponent(typeof(PoolableObject))]
    public class DestroyOutOfBounds : MonoBehaviour
    {
        [SerializeField]
        private float _upperBound = 20f;

        [SerializeField]
        private float _lowerBound = -5f;

        private PoolableObject _poolable;
        private bool _gameOverTriggered = false;

        void Start()
        {
            _poolable = GetComponent<PoolableObject>();
        }

        void Update()
        {
            if (transform.position.z > _upperBound)
            {
                _poolable.ReturnCallback();
            }
            else if (transform.position.z < _lowerBound && !_gameOverTriggered)
            {
                _poolable.ReturnCallback();
                Debug.Log("GAME OVER");

                // Вызываем Game Over через менеджер
                TriggerGameOver();
            }
        }

        private void TriggerGameOver()
        {
            _gameOverTriggered = true;

            // Находим GameOverManager и вызываем Game Over
            GameOverManager gameOverManager = FindObjectOfType<GameOverManager>();
            if (gameOverManager != null)
            {
                gameOverManager.ShowGameOver();
            }
            else
            {
                Debug.LogError("GameOverManager не найден на сцене!");
                // Fallback: просто ставим паузу
                Time.timeScale = 0f;
            }
        }
    }
}