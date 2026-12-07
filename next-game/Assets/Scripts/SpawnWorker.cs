using ExternPropertyAttributes;
using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using TMPro;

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
    [SerializeField] int scoreToWin;
    [SerializeField] TextMeshProUGUI scoreText;

    [SerializeField] Timer timer;

    private Worker currentWorker;
    private bool isChangingWorker;

    void Start()
    {
        scoreToWin = Random.Range(3,10);
        UpdateScoreText();
        SpawnNextWorker();
    }

    public void OnDecision(bool isCorrect)
    {
        if (isChangingWorker || currentWorker == null || !timer.CanPlay())
        return;

        isChangingWorker = true;

        if (isCorrect)
        {
            score += pointsForCorrect;
        }
        else
        {
            score = Mathf.Max(0, score - pointsForIncorrect);
        }

        UpdateScoreText();

        if (score >= scoreToWin)
        {
            timer.Win();
            return;
        }

        StartCoroutine(ReplaceWorker());
    }

    private void UpdateScoreText()
    {
        scoreText.text = $"{score} / {scoreToWin}";
    }

    private void SpawnNextWorker()
    {
        currentWorker = Instantiate(workerPrefab, spawnPoint.position, spawnPoint.rotation);
        rightAnswer.SetCurrentWorker(currentWorker);
    }

    private IEnumerator ReplaceWorker()
    {
        //add animation here
        yield return new WaitForSeconds(deathDelay);

        if (!timer.CanPlay())
        yield break;

        Destroy(currentWorker.gameObject);
        SpawnNextWorker();

        yield return null;
        isChangingWorker = false;
    }
}
