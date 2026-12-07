using UnityEngine;

public class RightAnswer : MonoBehaviour
{
    [SerializeField] Worker currentWorker;
    [SerializeField] GameObject guideBook;

    public void SetCurrentWorker(Worker worker)
    {
        currentWorker = worker;
    }
}
