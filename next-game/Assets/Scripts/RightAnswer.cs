using UnityEngine;

public class RightAnswer : MonoBehaviour
{
    [SerializeField] Worker currentWorker;
    [SerializeField] GuideBook guideBook;
    public bool whatIsRightAnswer;

    public void SetCurrentWorker(Worker worker)
    {
        currentWorker = worker;
    }

    public void CompareBodyParts()
    {
        if (currentWorker.eyeLeftCurrent == guideBook.eyeLeftWrong)
        {
            whatIsRightAnswer = true;
        }
        else
        {
            whatIsRightAnswer = false;
        }
    }
}
