using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Collectable : MonoBehaviour
{
    private ICollectebleBehavior _collectebleBehavior;
    private void Awake()
    {
        _collectebleBehavior = GetComponent<ICollectebleBehavior>();
    }

    private void OnTiggerEnter2D(Collider2D collision)
    {
        var player = collision.GetComponent<PlayerMovement>();

        if (player != null)
        {
            _collectebleBehavior.OnCollected(player.gameObject);
            Destroy(gameObject);
        }
    }
}
