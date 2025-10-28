using System;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float _speed = 5f;

    private float _maxLifeTime = 30f;
    private float _lifetime;
    private bool _isReleased;
    private Transform _target;

    public event Action<Enemy> LifeEnd;

    private void OnEnable()
    {
        LifeEnd = null;
        _lifetime = _maxLifeTime;
    }

    private void Update()
    {
        _lifetime -= Time.deltaTime;

        if (_lifetime <= 0f)
        {
            LifeEnd?.Invoke(this);
        }
        else
        {
            Move();
        }
    }

    public void Init(Vector3 position, Transform target)
    {
        transform.position = position;
        _target = target;
    }

    private void Move()
    {
        if(_target == null)
        {
            return;
        }

        Vector3 moveDirection = (_target.position - transform.position).normalized;
        transform.position += moveDirection * _speed * Time.deltaTime ;
        transform.forward = moveDirection;
    }
}
