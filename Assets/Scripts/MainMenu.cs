using UnityEngine;
using UnityEngine.SceneManagement;
namespace Pong{
public class MainMenu : MonoBehaviour
{
    public void StartGame(){
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void QuitGame(){
        Application.Quit();
    }
}
}
