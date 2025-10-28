
using System.Collections.Generic;
using UnityEngine;

public class Target : MonoBehaviour
{
    [SerializeField] private List<MovePoint> _pathPoints;
    [SerializeField] private float _moveSpeed;

    private int _curentPointIndex = 0;

    private void Update()
    {
        if(_pathPoints == null || _pathPoints.Count == 0)
        {
            return;
        }

        Move();
    }

    private void Move()
    {
        var targetPoint = _pathPoints[_curentPointIndex].transform.position;
        transform.position = Vector3.MoveTowards(transform.position, targetPoint, _moveSpeed * Time.deltaTime);

        if(Vector3.Distance(transform.position , targetPoint) <= 0.1f)
        {
            _curentPointIndex = (_curentPointIndex + 1) % _pathPoints.Count;
        }
    }
}
