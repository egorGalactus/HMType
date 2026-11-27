using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponAttack : MonoBehaviour
{
    GameObject bullet, curWeapon;
    bool gun = false;
    float timer = 0.1f, timerReset = 0.1f;
    //PlayerAnimate pa;
    SpriteContainer sc;

    float weaponChange = 0.5f;
    bool changingWeapon = false;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
