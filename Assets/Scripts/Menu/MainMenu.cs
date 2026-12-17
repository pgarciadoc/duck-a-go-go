using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    //criando dois métodos públicos para serem chamados pelos botões do menu
    public void PlayGame()
    {
        //carregando a primeira cena/fase do jogo
        SceneManager.LoadScene("Level01");
    }
    
    public void ExitGame()
    {
        //saindo do jogo
        Application.Quit();
    }
}
