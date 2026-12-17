using UnityEngine;

public class GizmoTrigger : MonoBehaviour
{
    public Transform gizmo;

    //quando o player entrar na trigger, habilite o script do gizmo
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            gizmo.GetComponent<GizmoController>().enabled = true;
            gizmo.GetComponent<Animator>().SetBool("isRun", true);  
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            gizmo.GetComponent<GizmoController>().enabled = false;
            gizmo.GetComponent<Animator>().SetBool("isRun", false);
        }
    }
}