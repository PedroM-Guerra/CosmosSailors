using UnityEngine;
using UnityEngine.Playables;

public class IntroCutsceneController : MonoBehaviour
{
    [Header("Cutscene")]
    [SerializeField] private PlayableDirector _director;

    [Header("Componentes de gameplay")]
    [SerializeField] private MonoBehaviour[] _gameplayScripts;

    [Header("Interface")]
    [SerializeField] private GameObject _hud;

    private void Awake()
    {
        // Desativa os scripts de gameplay durante a cutscene
        SetGameplayEnabled(false);
    }

    private void Start()
    {
        // Registra o evento de encerramento da cutscene
        _director.stopped += OnCutsceneFinished;

        // Inicia a reprodução da Timeline
        _director.Play();
    }

    private void OnCutsceneFinished(PlayableDirector director)
    {
        // Libera o jogador e os sistemas de gameplay
        SetGameplayEnabled(true);
    }

    private void SetGameplayEnabled(bool isEnabled)
    {
        // Ativa ou desativa os scripts configurados
        foreach (MonoBehaviour script in _gameplayScripts)
        {
            if (script != null)
                script.enabled = isEnabled;
        }

        // Controla a visibilidade do HUD
        if (_hud != null)
            _hud.SetActive(isEnabled);
    }

    private void OnDestroy()
    {
        // Remove a inscrição no evento
        if (_director != null)
            _director.stopped -= OnCutsceneFinished;
    }
}