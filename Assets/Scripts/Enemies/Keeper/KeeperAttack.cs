using UnityEngine;

public class KeeperAttack : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerController player = collision.GetComponentInParent<PlayerController>();

        if (collision.CompareTag("Player"))
        {
            player.life--;
        }
    }
}
