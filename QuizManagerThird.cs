using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class QuizManagerThird : MonoBehaviour
{
    public List<QnA> QnA;
    public string[] isGreat = {"Congrats", "You did well", "Great Job", "Amazing"};
    public string[] isOkay = {"It's okay", "Next time", "Unlucky", "You can do it"};
    public GameObject[] options3;
    public int currentQuestion;

    public GameObject Chapter3;
    public GameObject GoPanel3;

    public Text QuestionTxt;
    public Text Congrats;
    public Text Boohoo;
    public Text ScoreTxt3;
    public Text ScoreTxtPass3;

    int totalQuestions = 0;
    public int score3 = 0;

    private bool isPanelOpen;

    private void Start()
    {
        totalQuestions = QnA.Count;
        GoPanel3.SetActive(false);
        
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
        Chapter3.SetActive(false);
        GoPanel3.SetActive(true);
        ScoreTxt3.text = score3 + "/" + totalQuestions;
        if(score3 >= 5)
        {
            ScoreTxtPass3.text = "You passed";
        }
        else
        {
            ScoreTxtPass3.text = "You failed";
        }
    }

    public void correct()
    {
        score3 += 1;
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
        for (int i = 0; i < options3.Length; i++)
        {
            options3[i].GetComponent<AnswerScript>().isCorrect3 = false;
            options3[i].transform.GetChild(0).GetComponent<Text>().text = QnA[currentQuestion].Answers[i];

            if (QnA[currentQuestion].CorrectAnswer == i + 1)
            {
                options3[i].GetComponent<AnswerScript>().isCorrect3 = true;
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
}