using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InvicibBuff : MonoBehaviour, ICollectebleBehavior
{
    [SerializeField]
    private float _invicibDuration;

    public void OnCollected(GameObject player)
    {
        throw new System.NotImplementedException();
    }
}
