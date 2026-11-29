using UnityEngine;
using System;
using System.Collections.Generic;
using System.Linq;

public class RunTracker : MonoBehaviour
{
    [SerializeField]
    private Transform _player;

    [SerializeField]
    private MazeCell _startCell;

    [SerializeField]
    private float _arriveRadius = 1.5f;

    [SerializeField]
    private float _timePerCell = 12f;

    private List<MazeCell> _visitedCells = new List<MazeCell>();
    private MazeCell _currentCell;
    private float _cellTimer;
    private int _laps;

    public int Laps
    {
        get { return _laps; }
    }

    void Start()
    {
        if (_player == null || _startCell == null)
        {
            Debug.LogWarning("RunTracker: player or start cell not assigned.");
            return;
        }

        BeginRun();
    }

    void Update()
    {
        if (_player == null)
        {
            return;
        }

        _cellTimer -= Time.deltaTime;

        if (_cellTimer <= 0)
        {
            Debug.Log("Run failed - out of time.");
            BeginRun();
            return;
        }

        MazeCell nearestCell = GetNearestCell();

        if (nearestCell == null)
        {
            return;
        }

        float distance = Vector3.Distance(_player.position, nearestCell.GetCentrePosition());

        if (distance > _arriveRadius)
        {
            return;
        }

        _currentCell = nearestCell;
        _cellTimer = _timePerCell;

        if (_visitedCells.Contains(nearestCell) == false)
        {
            _visitedCells.Add(nearestCell);
            CheckForLap();
        }
    }

    private void BeginRun()
    {
        _laps = 0;
        _visitedCells.Clear();
        _currentCell = _startCell;
        _cellTimer = _timePerCell;

        if (_startCell != null)
        {
            _visitedCells.Add(_startCell);
        }
    }

    private MazeCell GetNearestCell()
    {
        MazeCell nearestCell = null;
        float nearestDistance = float.MaxValue;

        for (int i = 0; i < MazeCell.All.Count; i++)
        {
            float distance = Vector3.Distance(_player.position, MazeCell.All[i].GetCentrePosition());

            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestCell = MazeCell.All[i];
            }
        }

        return nearestCell;
    }

    private void CheckForLap()
    {
        for (int i = 0; i < MazeCell.All.Count; i++)
        {
            if (_visitedCells.Contains(MazeCell.All[i]) == false)
            {
                return;
            }
        }

        _laps++;
        Debug.Log("Lap completed: " + _laps)
    }

}
