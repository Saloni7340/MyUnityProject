using UnityEngine;
namespace Pong{
public class GoalManager : MonoBehaviour
{
    public bool isPlayer1Goal;
    public GameManager gameManager;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Player")){
            if(isPlayer1Goal){
                Debug.Log("Player2 Scored!");
                gameManager.Player2Scored();
            }
            else{
                Debug.Log("Player1 Scored!");
                gameManager.Player1Scored();
            }
        }
    }
}
}