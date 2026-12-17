using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour
{
    //criando dois métodos públicos para serem chamados pelos botões do menu
    public void RestartGame()
    {
        //carregando a fase atual do jogo
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void BackToMenu()
    {
        //carregando a cena do menu principal
        SceneManager.LoadScene("Menu");
    }
}
