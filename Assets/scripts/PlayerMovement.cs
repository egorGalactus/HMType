using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public bool moving = true;
    private int previousStateHash;
    public bool isAttacking = true;
    float speed = 3.0f;
    Animator anim;
    public WeaponPickup wp;
    private float lockTimer = 1.0f;
    private bool isLocked = false;
    public float lockDuration = 1.0f;
    public GameManager gm;
    private Vector2 moveInput;
    Rigidbody2D rb;
    public Transform KnifeAttack;
    public float attackRange = 0.5f;
    public LayerMask enemyLayers;
    //public float moveSpeed = 10f;
    public AudioSource Walk, KSound;

    [SerializeField]
    private string attackTrigger = "Knife";

    [SerializeField]
    private string attackStateName = "Knife";

    void Start()
    {
        anim = GetComponent<Animator>();
    }
    //private void Awake()
    //{
    //    rb = GetComponent<Rigidbody2D>();
    //    // Критично для предотвращения "проскакивания" сквозь стены
    //    rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
    //}

    void Update()
    {

        if (moving == true)
        {
            movement();
            anim.SetBool("isMove", true);
        }
        else
        {
            anim.SetBool("isMove", false);
        }

        if (moving == true)
        {
            movement();
            anim.SetBool("isWalk", true);
        }
        else
        {
            anim.SetBool("isWalk", false);
        }

        if (moving == true)
        {
            movement();
            anim.SetBool("isGo", true);
        }
        else
        {
            anim.SetBool("isGo", false);
        }

        movementCheck();

      
        if (wp != null)
        {
            switch (wp.name)
            {
                case "m4":
                    anim.SetInteger("idWeapon", 1);
                    break;
            }
        }

        if (wp != null)
        {
            switch (wp.name)
            {
                case "HardGun":
                    anim.SetInteger("idWeapon", 2);
                    break;
            }
        }

        dropWeapon();

        if (Input.GetMouseButtonDown(0))
            anim.SetBool("ShootM4", true);
        if (Input.GetMouseButtonUp(0))
            anim.SetBool("ShootM4", false);


        if (Input.GetMouseButtonDown(0))
            anim.SetBool("ShootHG", true);
        if (Input.GetMouseButtonUp(0))
            anim.SetBool("ShootHG", false);

        //if (isAttacking) return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            KSound.Play();
            Attack();
        }

        //// Считываем ввод (работает с WASD и стрелками по умолчанию)
        //moveInput.x = Input.GetAxisRaw("Horizontal");
        //moveInput.y = Input.GetAxisRaw("Vertical");
        //moveInput.Normalize(); // Чтобы по диагонали не бежал быстрее
    }

    void Attack()
    {
        anim.SetTrigger("Knife");

        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(KnifeAttack.position, attackRange, enemyLayers);
        foreach (Collider2D enemy in hitEnemies)
        {
            enemy.GetComponent<HealthController>().TakeDamage(5);
        }
    }

    //private void FixedUpdate()
    //{
    //    // MovePosition двигает объект ВНУТРИ физического шага → коллайдеры работают
    //    Vector2 targetPos = rb.position + moveInput * moveSpeed * Time.fixedDeltaTime;
    //    rb.MovePosition(targetPos);
    //}

    public void PickupWeapon(WeaponPickup weapon)
    {
        wp = weapon;
    }

    public void dropWeapon()
    {
        if (wp != null && Input.GetKeyDown(KeyCode.Q))
        {
            wp.gameObject.SetActive(true);
            wp.gameObject.transform.position = transform.position;
            wp = null;
            anim.SetInteger("idWeapon", 0);
        } 
    }

    public void setMoving(bool val)
    {
        moving = val;
    }

     void movement()
    {
        if (Input.GetKey(KeyCode.W))
        {
            transform.Translate(Vector3.up * speed * Time.deltaTime, Space.World);
            moving = true;
        }

        if (Input.GetKey(KeyCode.S))
        {
            transform.Translate(Vector3.down * speed * Time.deltaTime, Space.World);
            moving = true;
        }

        if (Input.GetKey(KeyCode.A))
        {
            transform.Translate(Vector3.left * speed * Time.deltaTime, Space.World);
            moving = true;
        }

        if (Input.GetKey(KeyCode.D))
        {
            transform.Translate(Vector3.right * speed * Time.deltaTime, Space.World);
            moving = true;
        }
    }
    void movementCheck()
    {
        if (Input.GetKey(KeyCode.D) != true && Input.GetKey(KeyCode.A) != true && Input.GetKey(KeyCode.S) != true && Input.GetKey(KeyCode.W) != true)
        {
            Walk.Play();
            moving = false;
        }
        else
        {
            moving = true;
        }
    }
}
