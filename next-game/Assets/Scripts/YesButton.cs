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
            Debug.Log("NE GANDON");
        }
        else
        {
            Debug.Log("GANDON");
        }
    }

}
