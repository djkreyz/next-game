using UnityEngine;

public class Worker : MonoBehaviour
{
    [Header("Body Transforms")]
    [SerializeField] Transform eyes;
    [SerializeField] Transform ears;
    [SerializeField] Transform brows;
    [SerializeField] Transform mouth;
    [SerializeField] Transform hat;

    [Header("Body Parts")]
    [SerializeField] GameObject[] eyesRandom;
    [SerializeField] GameObject[] earsRandom;
    [SerializeField] GameObject[] browsRandom;
    [SerializeField] GameObject[] mouthRandom;
    [SerializeField] GameObject[] hatRandom;

    [Header("Current Body Parts")]
    public GameObject eyesCurrent;
    public GameObject earsCurrent;
    public GameObject browsCurrent;
    public GameObject mouthCurrent;
    public GameObject hatCurrent;

    void Start()
    {
        RandomiseBodyParts();
    }

    private void RandomiseBodyParts()
    {
        eyesCurrent = eyesRandom[Random.Range(0, eyesRandom.Length)];
        Instantiate(eyesCurrent, eyes);

        earsCurrent = earsRandom[Random.Range(0, earsRandom.Length)];
        Instantiate(earsCurrent, ears);

        mouthCurrent = mouthRandom[Random.Range(0, mouthRandom.Length)];
        Instantiate(mouthCurrent, mouth);

        hatCurrent = hatRandom[Random.Range(0, hatRandom.Length)];
        Instantiate(hatCurrent, hat);

        browsCurrent = browsRandom[Random.Range(0, browsRandom.Length)];
        Instantiate(browsCurrent, brows);
    }
}
