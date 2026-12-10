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
        whatIsRightAnswer = guideBook.HasForbiddenTrait(currentWorker);
    }
}
