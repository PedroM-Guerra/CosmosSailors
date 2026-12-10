using UnityEngine;

public class VictoryController : MonoBehaviour
{
    [Header("Interface de vitória")]
    [SerializeField] private GameObject _victoryPanel;

    private void Awake()
    {
        // Esconde o painel de vitória quando o jogo começa.
        if (_victoryPanel != null)
        {
            _victoryPanel.SetActive(false);
        }
    }

    public void ShowVictory()
    {
        // Exibe a tela quando o jogador alcança a pontuação necessária.
        if (_victoryPanel != null)
        {
            _victoryPanel.SetActive(true);
        }

        // Pausa o jogo após a vitória.
        Time.timeScale = 0f;
    }
}
