using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class QuizManager : MonoBehaviour
{
    public List<QnA> QnA;
    public string[] isGreat = {"Congrats", "You did well", "Great Job", "Amazing"};
    public string[] isOkay = {"It's okay", "Next time", "Unlucky", "You can do it"};
    public GameObject[] options;
    public int currentQuestion;

    public GameObject Quizpanel;
    public GameObject GoPanel;
    public GameObject Chapter2;
    public GameObject Chapter3;

    public Text QuestionTxt;
    public Text Congrats;
    public Text Boohoo;
    public Text ScoreTxt;
    public Text ScoreTxtPass;

    int totalQuestions = 0;
    public int score = 0;

    private bool isPanelOpen;

    private void Start()
    {
        //Quizpanel.SetActive(true);
        totalQuestions = QnA.Count;
        GoPanel.SetActive(false);
        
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
        Quizpanel.SetActive(false);
        GoPanel.SetActive(true);
        ScoreTxt.text = score + "/" + totalQuestions;
        if(score >= 2)
        {
            ScoreTxtPass.text = "You passed";
        }
        else
        {
            ScoreTxtPass.text = "You failed";
        }
    }

    public void correct()
    {
        score += 1;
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
        for (int i = 0; i < options.Length; i++)
        {
            options[i].GetComponent<AnswerScript>().isCorrect = false;
            options[i].transform.GetChild(0).GetComponent<Text>().text = QnA[currentQuestion].Answers[i];
            //options[i].GetComponent<Image>().color = options[i].GetComponent<AnswerScript>().startColor;

            if (QnA[currentQuestion].CorrectAnswer == i + 1)
            {
                options[i].GetComponent<AnswerScript>().isCorrect = true;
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
        Quizpanel.SetActive(false);
        GoPanel.SetActive(false);
        gameObject.SetActive(true);
      }
}