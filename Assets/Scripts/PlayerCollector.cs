using UnityEngine;

public class PlayerCollector : MonoBehaviour
{
    public GameManage gameManager;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Coin"))
        {
            if (gameManager != null)
            {
                gameManager.AddCoin();
            }

            Destroy(other.gameObject);
        }
        else if (other.CompareTag("Bonus"))
        {
            if (gameManager != null)
            {
                gameManager.AddBonus();
            }

            Destroy(other.gameObject);
        }
        else if (other.CompareTag("Malus"))
        {
            if (gameManager != null)
            {
                gameManager.RemoveScore();
            }

            Destroy(other.gameObject);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            if (gameManager != null)
            {
                gameManager.HitObstacle();
            }
        }
    }
}