
using UnityEngine;

public class GameOverController : MonoBehaviour
{
    [Header("Interface de Game Over")]
    [SerializeField] private GameObject _gameOverPanel;

    private void Awake()
    {
        // Esconde a tela de Game Over quando o jogo começa.
        if (_gameOverPanel != null)
        {
            _gameOverPanel.SetActive(false);
        }
    }

    public void ShowGameOver()
    {
        // Exibe a tela quando o jogador morrer.
        if (_gameOverPanel != null)
        {
            _gameOverPanel.SetActive(true);
        }

        // Pausa o jogo após a morte do jogador.
        Time.timeScale = 0f;
    }
}
