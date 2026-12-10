using System.Collections;
using UnityEngine;
using TMPro;

public class Timer : MonoBehaviour
{
    [Header("Timer")]
    [SerializeField] TextMeshProUGUI timerText;
    [SerializeField] float currentTime;
    [SerializeField] SceneLoader sceneLoader;

    float endTime;
    bool roundFinished;

    private void Awake()
    {
        endTime = Time.time + currentTime;
    }

    void Update()
    {
        if (roundFinished)
        return;

        currentTime = Mathf.Max(0f, endTime - Time.time);
        timerText.text = Mathf.CeilToInt(currentTime).ToString();

        if (currentTime <= 0f)
        {
            roundFinished = true;
            sceneLoader.LoadGameOver();
        }
    }

    public bool CanPlay()
    {
        return !roundFinished && Time.time < endTime;
    }

    public IEnumerator WinAfter(IEnumerator exitAnimation)
    {
        if (!CanPlay())
            yield break;

        roundFinished = true;
        yield return exitAnimation;
        sceneLoader.LoadWin();
    }
}
