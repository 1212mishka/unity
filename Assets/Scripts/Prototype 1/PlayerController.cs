using UnityEngine;

namespace Prototype1
{
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private float speed = 20f;
        [SerializeField] private float turnSpeed = 25f;
        [SerializeField] private GameOverManager gameOverManager; // <-- добавили ссылку!

        private float horInput;
        private bool isGameOver = false;

        private void Update()
        {
            if (isGameOver)
                return;

            horInput = Input.GetAxis("Horizontal");

            transform.Rotate(Vector3.up, Time.deltaTime * turnSpeed * horInput);
            transform.Translate(Vector3.forward * Time.deltaTime * speed);
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (isGameOver)
                return;

            // столкновение с объектом, у которого тег Crate
            if (collision.gameObject.CompareTag("Crate"))
            {
                Debug.Log("Столкновение с ящиком! Game Over!");

                isGameOver = true;
                gameOverManager.ShowGameOver();
            }
        }
    }
}