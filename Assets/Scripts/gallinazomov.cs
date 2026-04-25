using UnityEngine;

public class gallinazomov : MonoBehaviour
{
    private Color originalColor;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            SpriteRenderer playerSprite = other.GetComponentInChildren<SpriteRenderer>();

            if (playerSprite != null)
            {
                // Guardar color original
                originalColor = playerSprite.color;

                // Cambiar a rojo
                playerSprite.color = Color.red;
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            SpriteRenderer playerSprite = other.GetComponentInChildren<SpriteRenderer>();

            if (playerSprite != null)
            {
                // Restaurar color original
                playerSprite.color = originalColor;
            }
        }
    }
}