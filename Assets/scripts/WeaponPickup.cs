using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class WeaponPickup : MonoBehaviour
{
    public string name;
    //public float fireRate;
    WeaponAttack wa;
    public bool gun;
    private float cooldown = 0.1f; 
    private float lastPickupTime = 0f;
    private bool canPickup = true;

    void Start()
    {

    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {

        }
    }

    void OnTriggerStay2D(Collider2D coll)
    {

        if (Time.time < lastPickupTime + cooldown)
            return;

        if (coll.gameObject.tag == "Player" && Input.GetKey(KeyCode.F))
        {
            PlayerMovement playerMovement = coll.gameObject.GetComponent<PlayerMovement>();

            // Если у игрока уже есть оружие - меняем местами
            if (playerMovement.wp != null && playerMovement.wp != this)
            {
                PlayerMovement player = coll.gameObject.GetComponent<PlayerMovement>();

                // Если у игрока уже есть оружие — меняем местами
                if (player.wp != null && player.wp != this)
                {
                    // Активируем старое оружие на позиции текущего
                    player.wp.gameObject.SetActive(true);
                    player.wp.transform.position = transform.position;
                }
            }

            // Подбираем текущее оружие
            playerMovement.wp = this;

            // Отключаем оружие на земле
            gameObject.SetActive(false);

            lastPickupTime = Time.time;
        }
    }
    void ResetPickup()
    {
        canPickup = true;
    }
}
