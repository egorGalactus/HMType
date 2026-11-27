using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpriteContainer : MonoBehaviour
{
    public Sprite[] pUnarmedWalk, pPunch, pM4A4Walk, pM4A4Attack, pShotgunWalk, pShotgunAttack;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public Sprite[] getPlayerUnarmesWalk()
    {
        return pUnarmedWalk;
    }

    public Sprite[] getPlayerPuch()
    {
        return pPunch;
    }

    public Sprite[] getWeapon(string weapon)
    {
        switch(weapon)
        {
            case "M4A4":
                return pM4A4Attack;
                break;
            case "Shotgun":
                return pShotgunAttack;
                break ;
            default:
                return getPlayerPuch ();
                break ;
        }
    }

    //public Sprite[] getWeaponWalk(string weapon)
    //{
    //    switch (weapon)
    //    {
    //        case "M4A4":
    //            return pM4A4Walk;
    //            break;
    //        case "Shotgun":
    //            return pShotgunWalk;
    //        //    break;
    //        //default:
    //            //return getPlayerUnarmedWalk();
    //            //break;
    //    }
    //}
}
