using UnityEngine;
using System.Collections;
using TMPro;

public class SpawnWorker : MonoBehaviour
{
    [Header("Spawn")]
    [SerializeField] Transform spawnPoint;
    [SerializeField] Worker workerPrefab;
    [SerializeField] RightAnswer rightAnswer;
    [SerializeField, Min(0.01f)] float fallTime = 0.65f;
    [SerializeField, Min(0.01f)] float exitTime = 0.85f;

    [Header("Score")]
    [SerializeField] int score = 0;
    [SerializeField] int pointsForCorrect = 1;
    [SerializeField] int pointsForIncorrect = 1;
    [SerializeField] int scoreToWin;
    [SerializeField] TextMeshProUGUI scoreText;

    [SerializeField] Timer timer;

    private Worker currentWorker;
    private bool isChangingWorker;

    void Start()
    {
        scoreToWin = Random.Range(10, 14);
        UpdateScoreText();
        StartCoroutine(SpawnNextWorker());
    }

    public void OnDecision(bool approved)
    {
        if (isChangingWorker || currentWorker == null || !timer.CanPlay())
            return;

        isChangingWorker = true;
        rightAnswer.CompareBodyParts();
        bool isCorrect = approved != rightAnswer.whatIsRightAnswer;

        if (isCorrect)
        {
            score += pointsForCorrect;
        }
        else
        {
            score = Mathf.Max(0, score - pointsForIncorrect);
        }

        UpdateScoreText();

        Vector3 exitOffset = approved ? Vector3.left * 10f : Vector3.down * 5f;
        IEnumerator exit = MoveWorker(currentWorker.transform.position + exitOffset, exitTime);
        if (score >= scoreToWin)
        {
            StartCoroutine(timer.WinAfter(exit));
            return;
        }

        StartCoroutine(ReplaceWorker(exit));
    }

    private void UpdateScoreText()
    {
        scoreText.text = $"{score} / {scoreToWin}";
    }

    private IEnumerator SpawnNextWorker()
    {
        isChangingWorker = true;
        Vector3 start = spawnPoint.position + Vector3.up * 5f;
        currentWorker = Instantiate(workerPrefab, start, spawnPoint.rotation);
        rightAnswer.SetCurrentWorker(currentWorker);
        yield return MoveWorker(spawnPoint.position, fallTime);
        isChangingWorker = false;
    }

    private IEnumerator ReplaceWorker(IEnumerator exit)
    {
        yield return exit;
        Destroy(currentWorker.gameObject);

        if (timer.CanPlay())
            yield return SpawnNextWorker();
    }

    private IEnumerator MoveWorker(Vector3 target, float duration)
    {
        Transform worker = currentWorker.transform;
        Vector3 start = worker.position;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            worker.position = Vector3.Lerp(start, target, t * t);
            yield return null;
        }

        worker.position = target;
    }
}
