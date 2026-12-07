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

    [Header("Current Wrong Body Parts")]
    public GameObject eyeLeftWrong;
    public GameObject eyeRightWrong;
    public GameObject earLeftWrong;
    public GameObject earRightWrong;
    public GameObject mouthWrong;
    public GameObject hatWrong;

    void Start()
    {
        RandomiseBodyParts();
    }

    public void RandomiseBodyParts()
    {
        eyeLeftWrong = eyeLeftRandom[Random.Range(0, eyeLeftRandom.Length)];
        eyeRightWrong = eyeLeftRandom[Random.Range(0, eyeLeftRandom.Length)];

        earLeftWrong = eyeLeftRandom[Random.Range(0, eyeLeftRandom.Length)];
        earRightWrong = eyeLeftRandom[Random.Range(0, eyeLeftRandom.Length)];

        mouthWrong = eyeLeftRandom[Random.Range(0, eyeLeftRandom.Length)];

        hatWrong = eyeLeftRandom[Random.Range(0, eyeLeftRandom.Length)];
    }
}
