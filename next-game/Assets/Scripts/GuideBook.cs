using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GuideBook : MonoBehaviour
{
    [System.Serializable]
    public class Trait
    {
        public GameObject prefab;
        public string description;
    }

    [Header("Wrong Body Parts")]
    [SerializeField] Trait[] eyesRandom;
    [SerializeField] Trait[] earsRandom;
    [SerializeField] Trait[] browsRandom;
    [SerializeField] Trait[] mouthRandom;
    [SerializeField] Trait[] hatRandom;

    [Header("Current Wrong Body Parts")]
    public Trait eyesWrong;
    public Trait earsWrong;
    public Trait browsWrong;
    public Trait mouthWrong;
    public Trait hatWrong;

    [Header("Handbook")]
    [SerializeField] GameObject bookPanel;
    [SerializeField] TextMeshProUGUI bookText;
    [SerializeField] Button bookButton;
    [SerializeField] Button closeButton;
    [SerializeField] Button approveButton;

    bool bookUsed;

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

    public void OpenBook()
    {
        if (bookUsed)
            return;

        bookUsed = true;
        bookButton.interactable = false;
        bookText.text =
            "<b>Eyes</b>   " + eyesWrong.description + "\n" +
            "<b>Ears</b>   " + earsWrong.description + "\n" +
            "<b>Brows</b>   " + browsWrong.description + "\n" +
            "<b>Mouth</b>   " + mouthWrong.description + "\n" +
            "<b>Hair</b>   " + hatWrong.description;

        bookPanel.SetActive(true);
        closeButton.Select();
    }

    public void CloseBook()
    {
        bookPanel.SetActive(false);
        approveButton.Select();
    }
}
