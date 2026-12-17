using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Keeper"))
        {
            collision.GetComponentInChildren<KeeperController>().health--;
        }

        if (collision.CompareTag("Gizmo"))
        {
            collision.GetComponentInChildren<GizmoController>().health--;
        }
    }
}
