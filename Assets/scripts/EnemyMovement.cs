using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class EnemyMovement : MonoBehaviour
{

    [SerializeField]
    private float _speed;

    [SerializeField]
    private float _rotationSpeed;

    [SerializeField]
    private float _screenBorder;

    [SerializeField]
    private float _obstacleCheckCircleRadius;

    [SerializeField]
    private float _obstacleChechDistance;

    [SerializeField]
    private LayerMask _obstacleLayerMask;

    private Rigidbody2D _rigidbody;
    private PlayerAwarenessController _playerAwarenessController;
    private Vector2 _targetDirection;
    private float _changeDirectionCooldown;
    //private Camera _camera;
    private RaycastHit2D[] _obstacleCollision;
    private float _obstacleAvoidanceCooldown;
    private Vector2 _obstacleAvoidanceTargetDirection;

    [SerializeField] private float _soundInterval = 2f;
    [SerializeField] private float _soundRandomness = 0.5f;
    private float _soundCooldown;
    public AudioSource SoundZ;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _playerAwarenessController = GetComponent<PlayerAwarenessController>();
        _targetDirection = transform.up;
        //_camera = Camera.main;
        _obstacleCollision = new RaycastHit2D[10];
    }


    private void Update()
    {
        HandlePeriodicSound();
    }

    private void FixedUpdate()
    {
        UpdateTargetDirection();
        RotateTowardTarget();
        SetVelocity();
    }
    private void HandlePeriodicSound()
    {
        if (SoundZ == null || SoundZ.clip == null) return;
        if (SoundZ.isPlaying) return;

        _soundCooldown -= Time.deltaTime;

        if (_soundCooldown <= 0)
        {
            float randomOffset = Random.Range(-_soundRandomness, _soundRandomness);
            _soundCooldown = Mathf.Max(0.1f, _soundInterval + randomOffset);
        }
    }

    private void UpdateTargetDirection()
    {
        HandleRandomDirectionChange();
        HandlePlayerTargeting();
        HandleObstacles();
    }

    private void HandleRandomDirectionChange()
    {
        _changeDirectionCooldown -= Time.deltaTime;

        if (_changeDirectionCooldown <= 0 )
        {
            float angleChange = Random.Range(-90f, 90f);
            Quaternion rotation = Quaternion.AngleAxis(angleChange, transform.forward);
            _targetDirection = rotation * _targetDirection;

            _changeDirectionCooldown = Random.Range(1f,5f);
        }
    }

    private void HandlePlayerTargeting()
    {
        if (_playerAwarenessController.AwareOfPlayer)
        {
            _targetDirection = _playerAwarenessController.DirectionToPlayer;
        }
    }

    private void HandleObstacles()
    {

        _obstacleAvoidanceCooldown -= Time.deltaTime;

        var contactFilter = new ContactFilter2D();
        contactFilter.SetLayerMask(_obstacleLayerMask);

        int numberOfColision = Physics2D.CircleCast(transform.position, _obstacleCheckCircleRadius, transform.up, contactFilter, _obstacleCollision, _obstacleChechDistance);

        for (int index = 0; index < numberOfColision; index++)
        {
            var obstacleCollision = _obstacleCollision[index];

            if (obstacleCollision.collider.gameObject == gameObject)
            {
                continue;
            }

            if (_obstacleAvoidanceCooldown <= 0)
            {
                _obstacleAvoidanceTargetDirection = obstacleCollision.normal;
                _obstacleAvoidanceCooldown = 0.5f;
            }

            var targetRotation = Quaternion.LookRotation(transform.forward, _obstacleAvoidanceTargetDirection);
            var rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, _rotationSpeed * Time.deltaTime);

            _targetDirection = rotation * Vector2.up;
            break;
        }
    }

    private void RotateTowardTarget()
    {
        Quaternion targetRotate = Quaternion.LookRotation(transform.forward, _targetDirection);
        Quaternion rotation = Quaternion.RotateTowards(transform.rotation, targetRotate, _rotationSpeed * Time.deltaTime);

        _rigidbody.SetRotation(rotation);
    }

    private void SetVelocity()
    {
        _rigidbody.velocity = transform.up * _speed;
    }
}
