using UnityEngine;
using UnityEngine.Serialization;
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
    [FormerlySerializedAs("scoreToWin")]
    [SerializeField, Min(1)] int minScoreToWin = 10;
    [SerializeField, Min(1)] int maxScoreToWin = 13;
    [SerializeField] TextMeshProUGUI scoreText;

    [SerializeField] Timer timer;

    private Worker currentWorker;
    private bool isChangingWorker;
    private int roundTarget;

    void OnValidate()
    {
        minScoreToWin = Mathf.Max(1, minScoreToWin);
        maxScoreToWin = Mathf.Max(minScoreToWin, maxScoreToWin);
    }

    void Start()
    {
        roundTarget = Random.Range(minScoreToWin - 1, maxScoreToWin) + 1;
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

        int points = isCorrect ? pointsForCorrect : -pointsForIncorrect;
        score = Mathf.Max(0, score + points);
        StartCoroutine(FlyPointsToScore(points));

        Vector3 exitOffset = approved ? Vector3.left * 10f : Vector3.down * 5f;
        IEnumerator exit = MoveWorker(currentWorker.transform.position + exitOffset, exitTime);
        if (score >= roundTarget)
        {
            StartCoroutine(timer.WinAfter(exit));
            return;
        }

        StartCoroutine(ReplaceWorker(exit));
    }

    private void UpdateScoreText()
    {
        scoreText.text = $"{score} / {roundTarget}";
    }

    private IEnumerator FlyPointsToScore(int points)
    {
        TextMeshProUGUI popup = Instantiate(scoreText, scoreText.transform.parent);
        popup.text = points > 0 ? "+" + points : points.ToString();
        popup.color = points > 0 ? scoreText.color : new Color32(237, 80, 80, 255);
        popup.margin = Vector4.zero;
        popup.raycastTarget = false;

        RectTransform canvas = (RectTransform)scoreText.canvas.transform;
        Vector3 start = canvas.TransformPoint(canvas.rect.center);
        Vector3 target = scoreText.rectTransform.TransformPoint(scoreText.textBounds.center);
        float duration = Mathf.Min(0.65f, exitTime);

        for (float elapsed = 0f; elapsed < duration; elapsed += Time.deltaTime)
        {
            float t = elapsed / duration;
            popup.rectTransform.position = Vector3.Lerp(start, target, t * t);
            popup.rectTransform.localScale = Vector3.one * Mathf.Lerp(1f, 0.6f, t);
            yield return null;
        }

        popup.rectTransform.position = target;
        UpdateScoreText();
        Destroy(popup.gameObject);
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
