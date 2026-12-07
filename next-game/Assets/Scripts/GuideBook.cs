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

    void Start()
    {
        RandomiseBodyParts();
    }

    private void RandomiseBodyParts()
    {
        Instantiate(eyeLeftRandom[Random.Range(0, eyeLeftRandom.Length)]);
        Instantiate(eyeRightRandom[Random.Range(0, eyeRightRandom.Length)]);

        Instantiate(earLeftRandom[Random.Range(0, earLeftRandom.Length)]);
        Instantiate(earRightRandom[Random.Range(0, earRightRandom.Length)]);

        Instantiate(mouthRandom[Random.Range(0, mouthRandom.Length)]);

        Instantiate(hatRandom[Random.Range(0, hatRandom.Length)]);
    }
}
