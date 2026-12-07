using UnityEngine;

public class NoButton : MonoBehaviour
{
    [SerializeField] RightAnswer rightAnswer;
    bool isItWrong = true;

    public void OnButtonPressed()
    {
        rightAnswer.CompareBodyParts();

        if (isItWrong == rightAnswer.whatIsRightAnswer)
        {
            Debug.Log("GANDON, molodec, ne propustil");
        }
        else
        {
            Debug.Log("NE GANDON, TI LOH, CHTO NE PROPUSTIL EGO");
        }
    }
}
