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

    void Start()
    {
        RandomiseBodyParts();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void RandomiseBodyParts()
    {
        Instantiate(eyeLeftRandom[Random.Range(0, eyeLeftRandom.Length)], eyeLeft);
        Instantiate(eyeRightRandom[Random.Range(0, eyeRightRandom.Length)], eyeRight);

        Instantiate(earLeftRandom[Random.Range(0, earLeftRandom.Length)], earLeft);
        Instantiate(earRightRandom[Random.Range(0, earRightRandom.Length)], earRight);

        Instantiate(mouthRandom[Random.Range(0, mouthRandom.Length)], mouth);

        Instantiate(hatRandom[Random.Range(0, hatRandom.Length)], hat);
    }
}
