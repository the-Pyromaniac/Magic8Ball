using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UpdateAnswer : MonoBehaviour
{
    public string[] answers;
    public string currentAnswer;
    public TextMeshProUGUI answerText;

    void Start()
    {
        answerText.text = currentAnswer;
    }

    public void NewAnswer()
    {
        int rand = Random.Range(0, answers.Length);
        currentAnswer = answers[rand];
        answerText.text = currentAnswer;
    }
}
