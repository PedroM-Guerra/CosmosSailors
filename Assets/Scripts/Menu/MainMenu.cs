using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Header("Configurações")]
    [SerializeField] private string _gameSceneName = "SampleScene";

    public void PlayGame()
    {
        // Garante que o jogo não inicie pausado
        Time.timeScale = 1f;

        // Carrega a cena principal do jogo
        SceneManager.LoadScene(_gameSceneName);
    }

    public void QuitGame()
    {
        // Encerra o jogo no Editor ou na Build
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}