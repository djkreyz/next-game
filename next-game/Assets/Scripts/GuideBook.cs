using UnityEngine;

public class GuideBook : MonoBehaviour
{
    [Header("Wrong Body Parts")]
    [SerializeField] GameObject[] eyeLeftRandom;
    [SerializeField] GameObject[] eyeRightRandom;
    [SerializeField] GameObject[] earLeftRandom;
    [SerializeField] GameObject[] earRightRandom;
    [SerializeField] GameObject[] mouthRandom;
    [SerializeField] GameObject[] hatRandom;

    public string eyeLeftWrong;
    public string eyeRightWrong;
    public string earLeftWrong;
    public string earRightWrong;
    public string mouthWrong;
    public string hatWrong;

    void Start()
    {
        RandomiseBodyParts();
    }

    public void RandomiseBodyParts()
    {
        eyeLeftWrong = eyeLeftRandom[Random.Range(0, eyeLeftRandom.Length)].ToString();
        eyeRightWrong = eyeLeftRandom[Random.Range(0, eyeLeftRandom.Length)].ToString();

        earLeftWrong = eyeLeftRandom[Random.Range(0, eyeLeftRandom.Length)].ToString();
        earRightWrong = eyeLeftRandom[Random.Range(0, eyeLeftRandom.Length)].ToString();

        mouthWrong = eyeLeftRandom[Random.Range(0, eyeLeftRandom.Length)].ToString();

        hatWrong = eyeLeftRandom[Random.Range(0, eyeLeftRandom.Length)].ToString();
    }
}
