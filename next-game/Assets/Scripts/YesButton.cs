using UnityEngine;

public class YesButton : MonoBehaviour
{
    [SerializeField] SpawnWorker spawnWorker;

    public void OnButtonPressed()
    {
        spawnWorker.OnDecision(approved: true);
    }
}
