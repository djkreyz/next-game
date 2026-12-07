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
        whatIsRightAnswer =
            currentWorker.eyeLeftCurrent  == guideBook.eyeLeftWrong  ||
            currentWorker.eyeRightCurrent == guideBook.eyeRightWrong ||
            currentWorker.earLeftCurrent  == guideBook.earLeftWrong  ||
            currentWorker.earRightCurrent == guideBook.earRightWrong ||
            currentWorker.mouthCurrent    == guideBook.mouthWrong    ||
            currentWorker.hatCurrent      == guideBook.hatWrong;
    }
}
