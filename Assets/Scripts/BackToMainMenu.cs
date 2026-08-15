using UnityEngine;
using UnityEngine.SceneManagement;
namespace Pong{
public class BackToMainMenu : MonoBehaviour
{
       public void MainMenu(){
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 1);
    }
}
}