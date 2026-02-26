using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AnswerScript : MonoBehaviour
{
    public bool isCorrect = false;
    public bool isCorrect2 = false;
    public bool isCorrect3 = false;
    public QuizManager quizManager;
    public QuizManagerSecond quizSec;
    public QuizManagerThird quizThird;

    public void Answer()
    {
        if (isCorrect)
        {
            // GetComponent<Image>().color = Color.green;
            Debug.Log("Correct Answer");
            quizManager.correct();
        }
        else
        {
            // GetComponent<Image>().color = Color.red;
            Debug.Log("Wrong Answer");
            quizManager.wrong();
        }
    }

    public void Answer2()
    {
        if (isCorrect2)
        {
            Debug.Log("Correct Answer");
            quizSec.correct();
        }
        else
        {
            Debug.Log("Wrong Answer");
            quizSec.wrong();
        }
    }

    public void Answer3()
    {
        if (isCorrect3)
        {
            Debug.Log("Correct Answer");
            quizThird.correct();
        }
        else
        {
            Debug.Log("Wrong Answer");
            quizThird.wrong();
        }
    }
}