using UnityEngine;

public class LapCheckpoint : MonoBehaviour
{
    [SerializeField] private int _checkpointIndex = 1;
    [SerializeField] private FinishTrigger _finishTrigger;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (_finishTrigger != null)
        {
            _finishTrigger.ReachCheckpoint(_checkpointIndex);
        }
    }
}
