using UnityEngine;

public class Worker : MonoBehaviour
{
    [Header("Body Transforms")]
    [SerializeField] Transform eyeLeft;
    [SerializeField] Transform eyeRight;
    [SerializeField] Transform earLeft;
    [SerializeField] Transform earRight;
    [SerializeField] Transform mouth;
    [SerializeField] Transform hat;

    [Header("Body Parts")]
    [SerializeField] GameObject[] eyeLeftRandom;
    [SerializeField] GameObject[] eyeRightRandom;
    [SerializeField] GameObject[] earLeftRandom;
    [SerializeField] GameObject[] earRightRandom;
    [SerializeField] GameObject[] mouthRandom;
    [SerializeField] GameObject[] hatRandom;

    [Header("Current Body Parts")]
    public GameObject eyeLeftCurrent;
    public GameObject eyeRightCurrent;
    public GameObject earLeftCurrent;
    public GameObject earRightCurrent;
    public GameObject mouthCurrent;
    public GameObject hatCurrent;

    void Start()
    {
        RandomiseBodyParts();
    }

    private void RandomiseBodyParts()
    {
        eyeLeftCurrent = eyeLeftRandom[Random.Range(0, eyeLeftRandom.Length)];
        Instantiate(eyeLeftCurrent, eyeLeft);
        eyeRightCurrent = eyeRightRandom[Random.Range(0, eyeRightRandom.Length)];
        Instantiate(eyeRightCurrent, eyeRight);

        earLeftCurrent = earLeftRandom[Random.Range(0, earLeftRandom.Length)];
        Instantiate(earLeftCurrent, earLeft);
        earRightCurrent = earRightRandom[Random.Range(0, earRightRandom.Length)];
        Instantiate(earRightCurrent, earRight);

        mouthCurrent = mouthRandom[Random.Range(0, mouthRandom.Length)];
        Instantiate(mouthCurrent, mouth);

        hatCurrent = hatRandom[Random.Range(0, hatRandom.Length)];
        Instantiate(hatCurrent, hat);
    }
}
