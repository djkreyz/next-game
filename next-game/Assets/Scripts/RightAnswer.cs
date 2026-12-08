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
            currentWorker.eyesCurrent == guideBook.eyesWrong ||
            currentWorker.earsCurrent == guideBook.earsWrong ||
            currentWorker.browsCurrent == guideBook.browsWrong ||
            currentWorker.mouthCurrent == guideBook.mouthWrong ||
            currentWorker.hatCurrent == guideBook.hatWrong;
    }
}
