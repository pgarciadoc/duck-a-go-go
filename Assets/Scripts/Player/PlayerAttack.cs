using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private Collider2D colliderAttack;
    //tornando a linha acima acessível pelos demais scripts por meio de um método público
    public void ActivateColliderAttack (bool activate)
    {
        colliderAttack.enabled = activate;
    }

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
