using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlusHealth : MonoBehaviour, ICollectebleBehavior
{
    [SerializeField]
    private float _healthAmount;

    public void OnCollected(GameObject player)
    {
        player.GetComponent<HealthController>().AddHealth(_healthAmount);
    }
}
