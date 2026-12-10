using System.Collections.Generic;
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
    [SerializeField, Range(1, 5)] int forbiddenTraitCount = 3;
    [SerializeField] Trait[] eyesRandom;
    [SerializeField] Trait[] earsRandom;
    [SerializeField] Trait[] browsRandom;
    [SerializeField] Trait[] mouthRandom;
    [SerializeField] Trait[] hatRandom;

    [Header("Handbook")]
    [SerializeField] GameObject bookPanel;
    [SerializeField] TextMeshProUGUI bookText;
    [SerializeField] Button bookButton;
    [SerializeField] Button closeButton;
    [SerializeField] Button approveButton;

    enum BodyPart { Eyes, Ears, Brows, Mouth, Hair }

    readonly List<(BodyPart part, Trait trait)> rules = new List<(BodyPart, Trait)>();
    int displayedCount;
    bool bookUsed;

    int ActiveCount => Mathf.Clamp(forbiddenTraitCount, 1, 5);

    void Start()
    {
        RandomiseBodyParts();
    }

    public void RandomiseBodyParts()
    {
        rules.Clear();
        AddRule(BodyPart.Eyes, eyesRandom);
        AddRule(BodyPart.Ears, earsRandom);
        AddRule(BodyPart.Brows, browsRandom);
        AddRule(BodyPart.Mouth, mouthRandom);
        AddRule(BodyPart.Hair, hatRandom);

        for (int i = rules.Count - 1; i > 0; i--)
        {
            int other = Random.Range(0, i + 1);
            var rule = rules[i];
            rules[i] = rules[other];
            rules[other] = rule;
        }

        UpdateBookText();
    }

    private void AddRule(BodyPart part, Trait[] variants)
    {
        rules.Add((part, variants[Random.Range(0, variants.Length)]));
    }

    void Update()
    {
        if (displayedCount != ActiveCount)
            UpdateBookText();
    }

    private void UpdateBookText()
    {
        displayedCount = ActiveCount;
        string[] lines = new string[displayedCount];
        for (int i = 0; i < lines.Length; i++)
        {
            var rule = rules[i];
            lines[i] = $"<b>{rule.part}</b>   {rule.trait.description}";
        }
        bookText.text = string.Join("\n", lines);
    }

    public bool HasForbiddenTrait(Worker worker)
    {
        for (int i = 0; i < ActiveCount; i++)
        {
            var rule = rules[i];
            GameObject current = rule.part switch
            {
                BodyPart.Eyes => worker.eyesCurrent,
                BodyPart.Ears => worker.earsCurrent,
                BodyPart.Brows => worker.browsCurrent,
                BodyPart.Mouth => worker.mouthCurrent,
                BodyPart.Hair => worker.hatCurrent,
                _ => null
            };
            if (current == rule.trait.prefab)
                return true;
        }
        return false;
    }

    public void OpenBook()
    {
        if (bookUsed)
            return;

        bookUsed = true;
        bookButton.interactable = false;

        bookPanel.SetActive(true);
        closeButton.Select();
    }

    public void CloseBook()
    {
        bookPanel.SetActive(false);
        approveButton.Select();
    }
}
