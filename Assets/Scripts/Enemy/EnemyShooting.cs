
using UnityEngine;

public class EnemyShooting : MonoBehaviour
{
    [Header("Configuração dos projéteis")]
    [SerializeField] private GameObject _bulletPrefab;
    [SerializeField] private float _bulletSpeed = 8f;

    [Header("Ponto de disparo")]
    [SerializeField] private Transform _bulletOffset;

    private PlayerAwarenessController _playerAwarenessController;
    private EnemyMovement _enemyMovement;
    private Animator _animator;

    // Referência ao Trigger da animação de tiro.
    private static readonly int ShootTrigger =
        Animator.StringToHash("Shoot");

    // Controla se o inimigo já disparou durante a pausa atual.
    private bool _hasFiredDuringPause;

    private void Awake()
    {
        _playerAwarenessController =
            GetComponent<PlayerAwarenessController>();

        _enemyMovement = GetComponent<EnemyMovement>();

        // Busca o Animator do inimigo, inclusive em objetos filhos.
        _animator = GetComponentInChildren<Animator>();
    }

    private void Update()
    {
        // Verifica se os componentes necessários existem.
        if (_playerAwarenessController == null ||
            _enemyMovement == null)
        {
            return;
        }

        // Quando a pausa termina, permite um novo disparo
        // durante a próxima pausa.
        if (!_enemyMovement.IsAimingPause)
        {
            _hasFiredDuringPause = false;
            return;
        }

        // Só dispara se ainda estiver detectando o jogador.
        if (!_playerAwarenessController.AwareOfPlayer)
            return;

        // Impede disparos repetidos durante a mesma pausa.
        if (_hasFiredDuringPause)
            return;

        // Dispara uma única vez durante esta pausa.
        FireBullet();

        _hasFiredDuringPause = true;
    }

    private void FireBullet()
    {
        // Verifica se o prefab e o ponto de disparo foram configurados.
        if (_bulletPrefab == null || _bulletOffset == null)
            return;

        // Obtém a direção atual do jogador.
        Vector2 direction =
            _playerAwarenessController.DirectionToPlayer.normalized;

        if (direction.sqrMagnitude < 0.0001f)
            return;

        // Orienta o projétil para apontar na direção do jogador.
        float angle = Mathf.Atan2(direction.y, direction.x)
            * Mathf.Rad2Deg - 90f;

        Quaternion rotation = Quaternion.Euler(0f, 0f, angle);

        // Cria o projétil na saída da arma do inimigo.
        GameObject bullet = Instantiate(
            _bulletPrefab,
            _bulletOffset.position,
            rotation
        );

        // Define a velocidade inicial do projétil.
        Rigidbody2D bulletRigidbody =
            bullet.GetComponent<Rigidbody2D>();

        if (bulletRigidbody != null)
        {
            bulletRigidbody.linearVelocity =
                direction * _bulletSpeed;
        }
        else
        {
            Debug.LogWarning(
                "O prefab do projétil inimigo não possui Rigidbody2D."
            );
        }

        // Ativa a animação de tiro quando o projétil é criado.
        if (_animator != null)
        {
            // Limpa uma eventual ativação anterior do Trigger.
            _animator.ResetTrigger(ShootTrigger);

            // Inicia a animação de tiro do inimigo.
            _animator.SetTrigger(ShootTrigger);
        }
    }
}
