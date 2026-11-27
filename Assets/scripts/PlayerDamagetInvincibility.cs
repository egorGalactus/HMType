using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerDamagetInvincibility : MonoBehaviour
{
    [SerializeField]
    private float _invicibilityDuration;

    [SerializeField]
    private Color _flashColor;

    [SerializeField]
    private int _numberOfFlashes;

    private InvincibillityController _invincibillityController;

    private void Awake()
    {
        _invincibillityController = GetComponent<InvincibillityController>();
    }

    public void StartInvicibility()
    {
        _invincibillityController.StartInvincibility(_invicibilityDuration/*, _flashColor, _numberOfFlashes*/);
    }
}
