using UnityEngine;

public class GizmoController : MonoBehaviour
{
    private CapsuleCollider2D colliderGizmo;
    private Animator anime;
    //para a sprite virar de acordo com a direção do player
    private float sideSign;
    private string side;

    public int health;
    public float speed;
    public Transform player;
    public GameObject range;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        colliderGizmo = GetComponent<CapsuleCollider2D>();
        anime = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {

        if (anime.GetCurrentAnimatorStateInfo(0).IsName("Attack"))
        {
            //Looping de animação de ataque, não faz nada mais enquanto estiver atacando
            return;
        }
        //Calculando a direção do player em relação ao Gizmo
        sideSign = Mathf.Sign(player.position.x - transform.position.x);
        //Verificação ternária
        if (Mathf.Abs(sideSign) == 1.0f)
        {
            //se for 1, verdadeiro, se for -1, falso (alternando entre um ou outro)
            side = sideSign == 1.0f ? "right" : "left";
          
        }
        //virando a sprite do Gizmo
        switch (side)
        {
            case "right":
                transform.eulerAngles = new Vector3(0, 0, 0);
                break;

            case "left":
                transform.eulerAngles = new Vector3(0, 180f, 0);
                break;
        }
        //movendo o Gizmo em direção ao player
        //0.5f é a distância mínima para o Gizmo parar de se mover em direção ao player
        if (Vector2.Distance(transform.position, player.position) > 0.5f)
        {
            //se a distância entre o Gizmo e o player for menor que 1, ele para de se mover
            //se a distância for maior que 1, ele se move em direção ao player
            transform.position = Vector2.MoveTowards(transform.position,
                new Vector2(player.position.x, transform.position.y),
                speed * Time.deltaTime);
            
        }

        //se a vida do Gizmo for menor ou igual a zero, ele morre
        //Se a vida do jogador for menor ou igual a zero, destrua o objeto
        if (health <= 0)
        {
            anime.Play("Die", -1);
            this.enabled = false;
            colliderGizmo.enabled = false;
            //desativando range de ataque do Gizmo
            range.SetActive(false);

        }
    }
}
