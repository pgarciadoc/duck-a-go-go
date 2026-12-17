using UnityEngine;

public class KeeperController : MonoBehaviour
{
    public int health;
    public float speed;
    public Transform a;
    public Transform b;
    public GameObject range;

    private CapsuleCollider2D colliderKeeper;
    private Animator anime;
    private bool goRight;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        colliderKeeper = GetComponent<CapsuleCollider2D>();
        anime = GetComponentInChildren<Animator>();
    }

    // Update is called once per frame  
    void Update()
    {
        if (anime.GetCurrentAnimatorStateInfo(0).IsName("Attack"))
        {
            //Looping de animação de ataque, não faz nada mais enquanto estiver atacando
            return;
        }

        if (goRight)
        {
            if (Vector2.Distance(transform.position, b.position) < 0.1f)
            {
                goRight = false;
            }

            transform.eulerAngles = new Vector3(0, 0, 0);
            transform.position = Vector2.MoveTowards(transform.position, b.position, speed * Time.deltaTime);
        }
        else
        {
            if (Vector2.Distance(transform.position, a.position) < 0.1f)
            {
                goRight = true;
            }

            transform.eulerAngles = new Vector3(0, 180, 0);
            transform.position = Vector2.MoveTowards(transform.position, a.position, speed * Time.deltaTime);
        }

        //se a vida do Keeper for menor ou igual a zero, ele morre
        //Se a vida do jogador for menor ou igual a zero, destrua o objeto
        if (health <= 0)
        {
            anime.Play("Die", -1);
            this.enabled = false;
            colliderKeeper.enabled = false;
            //desativando range de ataque do Keeper
            range.SetActive(false);
            
        }
    }
}