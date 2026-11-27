using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class playerShoot : MonoBehaviour
{
    [SerializeField]
    private GameObject _gun;

    [SerializeField]
    private float _idWeapon;

    [SerializeField]
    private GameObject _bulletPrefab;

    [SerializeField]
    private float _bulletSpeed;

    [SerializeField]
    private Transform _gunOffset;

    [SerializeField]
    private float _timeBetweenShot;

    private bool _fireSingle;

    private bool _fireContinously;

    private float _lastFireTime;

    public AudioSource Shot;

    public Transform firePoint;
    public GameObject bulletPrefab;
    public AudioSource shotSound;
    public float fireRate = 0.15f;

    [SerializeField] private bool _haveGun;


    void Update()
    {
        // Логика стрельбы через Input System (OnFire устанавливает флаги)
        if (_fireContinously || _fireSingle)
        {
            float timeSinceLastFire = Time.time - _lastFireTime;

            if (timeSinceLastFire >= _timeBetweenShot)
            {
                FireBullet();
                _lastFireTime = Time.time;
                _fireSingle = false;
            }
        }
    }

    private void FireBullet()
    {
        GameObject bullet = Instantiate(_bulletPrefab, _gunOffset.position, transform.rotation);
        Rigidbody2D rigidbody = bullet.GetComponent<Rigidbody2D>();
        rigidbody.velocity = _bulletSpeed * transform.right;

        //  Звук выстрела
        if (Shot != null)
        {
            Shot.Play();
        }
    }

    //  Метод для NEW INPUT SYSTEM (привязывается в Input Actions)
    public void OnFire(InputValue inputValue)
    {
        _fireContinously = inputValue.isPressed;

        if (inputValue.isPressed)
        {
            _fireSingle = true;
        }
        //// Если нет оружия или оно выключено - игнорируем нажатие
        //if (_gun == null || !_gun.activeInHierarchy)
        //    return;

        //_fireContinously = inputValue.isPressed;

        //if (inputValue.isPressed)
        //{
        //    _fireSingle = true;
        //}
    }

}

