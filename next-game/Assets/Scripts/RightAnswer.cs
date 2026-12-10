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
            currentWorker.eyesCurrent == guideBook.eyesWrong.prefab ||
            currentWorker.earsCurrent == guideBook.earsWrong.prefab ||
            currentWorker.browsCurrent == guideBook.browsWrong.prefab ||
            currentWorker.mouthCurrent == guideBook.mouthWrong.prefab ||
            currentWorker.hatCurrent == guideBook.hatWrong.prefab;
    }
}
