using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class QuizManagerSecond : MonoBehaviour
{
    public List<QnA> QnA;
    public string[] isGreat = {"Congrats", "You did well", "Great Job", "Amazing"};
    public string[] isOkay = {"It's okay", "Next time", "Unlucky", "You can do it"};
    public GameObject[] options2;
    public int currentQuestion;

    public GameObject Chapter2;
    public GameObject GoPanel2;

    public Text QuestionTxt;
    public Text Congrats;
    public Text Boohoo;
    public Text ScoreTxt2;
    public Text ScoreTxtPass2;

    int totalQuestions = 0;
    public int score2 = 0;

    private bool isPanelOpen;

    private void Start()
    {
        totalQuestions = QnA.Count;
        GoPanel2.SetActive(false);
        
        GenerateQue();
    }

    public void retry()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

 

    public void QuitGame()
    {
        Application.Quit();
        UnityEditor.EditorApplication.isPlaying = false;
    }

    void GameOver()
    {
        Chapter2.SetActive(false);
        GoPanel2.SetActive(true);
        ScoreTxt2.text = score2 + "/" + totalQuestions;
        if(score2 >= 3)
        {
            ScoreTxtPass2.text = "You passed";
        }
        else
        {
            ScoreTxtPass2.text = "You failed";
        }
    }

    public void correct()
    {
        score2 += 1;
        QnA.RemoveAt(currentQuestion);
        System.Random rand = new System.Random();
        string myString = isGreat[rand.Next(isGreat.Length)];
        Congrats.text = myString;
        GenerateQue();
    }

    public void wrong()
    {
        QnA.RemoveAt(currentQuestion);
        System.Random rand = new System.Random();
        string myString = isOkay[rand.Next(isOkay.Length)];
        Boohoo.text = myString;
        GenerateQue();
    }

    void SetAnswers()
    {
        for (int i = 0; i < options2.Length; i++)
        {
            options2[i].GetComponent<AnswerScript>().isCorrect2 = false;
            options2[i].transform.GetChild(0).GetComponent<Text>().text = QnA[currentQuestion].Answers[i];

            if (QnA[currentQuestion].CorrectAnswer == i + 1)
            {
                options2[i].GetComponent<AnswerScript>().isCorrect2 = true;
            }
        }
    }

    void GenerateQue()
    {
        if (QnA.Count > 0)
        {
            currentQuestion = Random.Range(0, QnA.Count);

            QuestionTxt.text = QnA[currentQuestion].Questions;
            SetAnswers();
        }
        else
        {
            Debug.Log("Out of questions");
            GameOver();
        }

    }
    public void OpenNewPanel(GameObject gameObject)
     {
        Chapter2.SetActive(false);
        GoPanel2.SetActive(false);
        gameObject.SetActive(true);
      }
}