using UnityEngine;

public class NoButton : MonoBehaviour
{
    [SerializeField] RightAnswer rightAnswer;
    [SerializeField] SpawnWorker spawnWorker;

    public void OnButtonPressed()
    {
        rightAnswer.CompareBodyParts();

        bool isCorrect = rightAnswer.whatIsRightAnswer;
        spawnWorker.OnDecision(isCorrect);
    }
}
