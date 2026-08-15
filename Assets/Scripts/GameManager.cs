using UnityEngine;
using TMPro;
namespace Pong{
public class GameManager : MonoBehaviour
{
    [Header("Ball")]
    [SerializeField]public GameObject ball;

    [Header("Player1")]
    [SerializeField]public GameObject Player1Paddle;
    [SerializeField]public GameObject Player1Goal;

    [Header("Player2")]
    [SerializeField]public GameObject Player2Paddle;
    [SerializeField]public GameObject Player2Goal;

    [Header("Score UI")]
    [SerializeField]public TextMeshProUGUI Player1Text;
    [SerializeField]public TextMeshProUGUI Player2Text;

    [Header("Win")]
    [SerializeField]public int winScore = 10;
    [SerializeField]public GameObject menuPanel;
    [SerializeField]public TextMeshProUGUI Player1Won;
    [SerializeField]public TextMeshProUGUI Player2Won;

    private int Player1Score;
    private int Player2Score;
    private bool gameEnded = false;

    public void Start(){
        menuPanel.SetActive(false);
        Player1Won.gameObject.SetActive(false);
        Player2Won.gameObject.SetActive(false);
        Time.timeScale = 1f;
    }

    public void Player1Scored(){
        if(gameEnded) 
        return;

        Player1Score++;
        Player1Text.text = Player1Score.ToString();
        CheckWin();

        if(!gameEnded){

            ResetPosition();
            ball.GetComponent<Ball>().Launch();
        }
    }

    public void Player2Scored(){
        if(gameEnded) 
        return;

        Player2Score++;
        Player2Text.text = Player2Score.ToString();
        CheckWin();

        if(!gameEnded){

            ResetPosition();
            ball.GetComponent<Ball>().Launch();
        }
    }

    public void ResetPosition(){
        ball.GetComponent<Ball>().Reset();
        Player1Paddle.GetComponent<Paddle>().Reset();
        Player2Paddle.GetComponent<Paddle>().Reset();
    }

    private void CheckWin(){
        if(Player1Score >= winScore || Player2Score >= winScore){
            EndGame();
        }

    }

    private void EndGame(){
        gameEnded = true;
        menuPanel.SetActive(true);
        Time.timeScale = 0f;

        if(Player1Score >= winScore){
            Player1Won.gameObject.SetActive(true);
        }
        else if(Player2Score >= winScore){
            Player2Won.gameObject.SetActive(true);
        }
    }

    public void RestartGame(){
        Player1Score = 0;
        Player2Score = 0;
        Player1Text.text = Player1Score.ToString();
        Player2Text.text = Player2Score.ToString();
        gameEnded = false;

        Player1Won.gameObject.SetActive(false);
        Player2Won.gameObject.SetActive(false);
        menuPanel.SetActive(false);
        Time.timeScale = 1f;

        ResetPosition();
    }

}
}