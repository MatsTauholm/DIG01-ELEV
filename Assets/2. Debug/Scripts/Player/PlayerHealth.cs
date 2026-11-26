using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int playerHealth = 5;
    [SerializeField] private float invinsibleTime = 3f;
    private bool isInvinsible;

    private void ResetInvinsibility()
    {
        isInvinsible = false;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemies") && !isInvinsible)
        {
            if (playerHealth <= 1)
            {
                Destroy(gameObject);
            }
            else
            {
                playerHealth--;
                isInvinsible = true;
                Invoke("ResetInvinsibility", invinsibleTime);
                Debug.Log("Player health:" + playerHealth);
            }
        }
    }
}
