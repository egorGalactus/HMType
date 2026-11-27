using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletLifetime : MonoBehaviour
{
    [Header("Настройки")]
    [Tooltip("Через сколько секунд пуля удалится")]
    public float lifetime = 2f;

    void Start()
    {
        // Встроенный метод Unity: удаляет объект через указанное время
        Destroy(gameObject, lifetime);
    }
}
