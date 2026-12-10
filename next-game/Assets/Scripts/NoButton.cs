using UnityEngine;

public class NoButton : MonoBehaviour
{
    [SerializeField] SpawnWorker spawnWorker;

    public void OnButtonPressed()
    {
        spawnWorker.OnDecision(approved: false);
    }
}
