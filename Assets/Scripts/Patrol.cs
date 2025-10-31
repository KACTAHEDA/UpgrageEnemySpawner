
using System.Collections.Generic;
using UnityEngine;

public class Patrol : MonoBehaviour
{
    [SerializeField] private List<MovePoint> _pathPoints;
    [SerializeField] private float _moveSpeed;

    private int _curentPointIndex = 0;

    private void Update()
    {
        if (_pathPoints == null || _pathPoints.Count == 0)
        {
            return;
        }

        Move();
    }

    private void Move()
    {
        Vector3 targetPoint = _pathPoints[_curentPointIndex].transform.position;
        transform.position = Vector3.MoveTowards(transform.position, targetPoint, _moveSpeed * Time.deltaTime);
        float minDistance = 0.1f;

        bool isTargetReached = transform.position.IsEnoughClose(targetPoint, minDistance);

        if (isTargetReached == true)
        {
            _curentPointIndex = ++_curentPointIndex % _pathPoints.Count;
        }
    }
}
