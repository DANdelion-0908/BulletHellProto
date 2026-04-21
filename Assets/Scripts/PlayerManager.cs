using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class PlayerManager : MonoBehaviour
{
    [Header("Ajustes de Movimiento")]
    [SerializeField] private float moveSpeed = 5f;

    private Vector2 moveInput;

    void Update()
    {
        MovePlayer();
    }

    void MovePlayer()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        float moveX = 0;
        float moveY = 0;

        if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) moveY = 1;
        if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) moveY = -1;
        if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) moveX = -1;
        if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) moveX = 1;

        moveInput = new Vector2(moveX, moveY).normalized;

        transform.Translate(moveInput * moveSpeed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Bullet"))
        {
            Die();
        }
    }

    void Die()
    {
        gameObject.SetActive(false);
        SceneManager.LoadScene("GameOver");
    }
}