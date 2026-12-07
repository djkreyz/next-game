using ExternPropertyAttributes;
using UnityEngine;
using System.Collections;

public class SpawnWorker : MonoBehaviour
{
    [Header("Spawn")]
    [SerializeField] Transform spawnPoint;
    [SerializeField] Worker workerPrefab;
    [SerializeField] RightAnswer rightAnswer;
    [SerializeField] float deathDelay = 0.6f;

    [Header("Score")]
    [SerializeField] int score = 0;
    [SerializeField] int pointsForCorrect = 1;
    [SerializeField] int pointsForIncorrect = 1;

    private Worker currentWorker;
    private bool isChangingWorker;

    void Start()
    {
        SpawnNextWorker();
    }

    private void SpawnNextWorker()
    {
        currentWorker = Instantiate(workerPrefab, spawnPoint.position, spawnPoint.rotation);
        rightAnswer.SetCurrentWorker(currentWorker);
    }

    public void OnDecision(bool isCorrect)
    {
        if (isChangingWorker || currentWorker == null)
        return;

        isChangingWorker = true;

        if (isCorrect)
        {
            score += pointsForCorrect;
            Debug.Log($"Верно! {score}");
        }
        else
        {
            score -= pointsForIncorrect;
            Debug.Log($"Ошибка! {score}");
        }

        StartCoroutine(ReplaceWorker());
    }

    private IEnumerator ReplaceWorker()
    {
        //add animation here
        yield return new WaitForSeconds(deathDelay);

        Destroy(currentWorker.gameObject);
        SpawnNextWorker();

        yield return null;
        isChangingWorker = false;
    }
}
