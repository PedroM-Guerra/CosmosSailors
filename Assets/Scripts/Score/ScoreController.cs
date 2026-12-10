
using UnityEngine;
using UnityEngine.Events;

public class ScoreController : MonoBehaviour
{
    public int Score { get; private set; }

    public UnityEvent OnScoreChanged;
    public UnityEvent OnVictory;

    [Header("Condição de vitória")]
    [SerializeField] private int _winningScore = 200;

    // Impede que o evento de vitória seja executado mais de uma vez.
    private bool _victoryTriggered;

    public void AddScore(int amount)
    {
        // Não permite continuar aumentando a pontuação após a vitória.
        if (_victoryTriggered)
        {
            return;
        }

        // Adiciona os pontos recebidos.
        Score += amount;

        // Atualiza a interface da pontuação.
        OnScoreChanged?.Invoke();

        // Verifica se o jogador atingiu a pontuação necessária.
        if (Score >= _winningScore)
        {
            // Registra que a vitória já foi alcançada.
            _victoryTriggered = true;

            // Notifica a interface para exibir a tela de vitória.
            OnVictory?.Invoke();
        }
    }
}
