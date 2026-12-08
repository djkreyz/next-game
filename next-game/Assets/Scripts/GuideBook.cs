using UnityEngine;

public class GuideBook : MonoBehaviour
{
    [Header("Wrong Body Parts")]
    [SerializeField] GameObject[] eyesRandom;
    [SerializeField] GameObject[] earsRandom;
    [SerializeField] GameObject[] browsRandom;
    [SerializeField] GameObject[] mouthRandom;
    [SerializeField] GameObject[] hatRandom;

    [Header("Current Wrong Body Parts")]
    public GameObject eyesWrong;
    public GameObject earsWrong;
    public GameObject browsWrong;
    public GameObject mouthWrong;
    public GameObject hatWrong;

    void Start()
    {
        RandomiseBodyParts();
    }

    public void RandomiseBodyParts()
    {
        eyesWrong = eyesRandom[Random.Range(0, eyesRandom.Length)];
        earsWrong = earsRandom[Random.Range(0, earsRandom.Length)];
        browsWrong = browsRandom[Random.Range(0, browsRandom.Length)];
        mouthWrong = mouthRandom[Random.Range(0, mouthRandom.Length)];
        hatWrong = hatRandom[Random.Range(0, hatRandom.Length)];
    }
}
