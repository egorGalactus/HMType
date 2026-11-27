using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponData : MonoBehaviour
{
    public string weaponName;
    public int idWeapon; // 1 или 2


    public GameObject bulletPrefab;
    public float bulletSpeed = 20f;
    public float timeBetweenShot = 0.2f;

    public Transform gunOffset; // Можно назначить в инспекторе или использовать дефолтную

    public string fireAnimationTrigger = "Fire";
}

