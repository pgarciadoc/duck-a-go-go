using UnityEngine;

public class GizmoRange : MonoBehaviour
{
    private void OnTriggerStay2D(Collider2D collision)
    {
        //Compara se o objeto que colidiu com o range do Keeper é o Player
        if (collision.CompareTag("Player"))
        {
            //Se colidir com o player, chama a animação de ataque do Keeper
            GetComponentInParent<Animator>().Play("Attack");
        }
    }
}
