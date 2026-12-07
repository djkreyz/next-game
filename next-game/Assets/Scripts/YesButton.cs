using UnityEngine;

public class YesButton : MonoBehaviour
{
    [SerializeField] RightAnswer rightAnswer;
    bool isItWrong = false;

    public void OnButtonPressed()
    {
        rightAnswer.CompareBodyParts();

        if (isItWrong == rightAnswer.whatIsRightAnswer)
        {
            Debug.Log("NE GANDON, PROPUSTIT");
        }
        else
        {
            Debug.Log("GANDON, TI LOH, CHTO PROPUSTIL EGO");
        }
    }
}
