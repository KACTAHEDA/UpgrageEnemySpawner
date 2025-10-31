using System;
using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float _maxLifeTime = 5f;
    [SerializeField]private EnemyMover _mover;

    public event Action<Enemy> LifeEnd;

    private void OnEnable()
    {
        StartCoroutine(LifeCoroutine());
    }

    private void OnDisable()
    {
        StopAllCoroutines();
    }

    private IEnumerator LifeCoroutine()
    {
        yield return new WaitForSeconds(_maxLifeTime);

        LifeEnd?.Invoke(this);
    }

    public void Init(Vector3 position, Target target)
    {
        _mover.Init(target);
        transform.position = position;
    }  
}
