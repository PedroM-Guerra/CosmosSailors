
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShoot : MonoBehaviour
{
    [Header("Configuração dos projéteis")]
    [SerializeField] private GameObject _bulletPrefab;
    [SerializeField] private float _bulletSpeed = 10f;
    [SerializeField] private float _timeBetweenShots = 0.25f;

    [Header("Pontos de disparo")]
    [SerializeField] private Transform _leftBulletOffset;
    [SerializeField] private Transform _rightBulletOffset;

    private bool _fireContinously;
    private bool _fireSingle;
    private float _lastFireTime;

    // Referência ao Animator da nave.
    private Animator _animator;

    // Referências aos parâmetros da animação.
    private static readonly int ShootTrigger =
        Animator.StringToHash("Shoot");

    private static readonly int IsShootingBool =
        Animator.StringToHash("IsShooting");

    private void Awake()
    {
        // Busca o Animator da nave, inclusive em objetos filhos.
        _animator = GetComponentInChildren<Animator>();
    }

    private void Update()
    {
        // Verifica se a animação de tiro terminou.
        UpdateShootAnimation();

        if (_fireContinously || _fireSingle)
        {
            float timeSinceLastFire = Time.time - _lastFireTime;

            if (timeSinceLastFire >= _timeBetweenShots)
            {
                FireBullet();

                _lastFireTime = Time.time;
                _fireSingle = false;
            }
        }
    }

    private void FireBullet()
    {
        // Dispara pelo canhão esquerdo
        ShootFrom(_leftBulletOffset);

        // Dispara pelo canhão direito
        ShootFrom(_rightBulletOffset);

        // Inicia a animação somente se ela ainda não estiver ativa.
        // Assim, o disparo contínuo não reinicia o clipe a cada tiro.
        if (_animator != null &&
            !_animator.GetBool(IsShootingBool))
        {
            _animator.SetBool(IsShootingBool, true);

            // Ativa o Trigger para iniciar a animação de disparo.
            _animator.ResetTrigger(ShootTrigger);
            _animator.SetTrigger(ShootTrigger);
        }
    }

    private void ShootFrom(Transform bulletOffset)
    {
        if (bulletOffset == null || _bulletPrefab == null)
            return;

        GameObject bullet = Instantiate(
            _bulletPrefab,
            bulletOffset.position,
            bulletOffset.rotation
        );

        Rigidbody2D bulletRigidbody =
            bullet.GetComponent<Rigidbody2D>();

        if (bulletRigidbody != null)
        {
            bulletRigidbody.linearVelocity =
                bulletOffset.up * _bulletSpeed;
        }
        else
        {
            Debug.LogWarning(
                "O prefab do projétil não possui Rigidbody2D."
            );
        }
    }

    private void UpdateShootAnimation()
    {
        if (_animator == null)
            return;

        // Só precisamos verificar o fim enquanto IsShooting estiver ativo.
        if (!_animator.GetBool(IsShootingBool))
            return;

        // Obtém informações do estado atual da camada principal.
        AnimatorStateInfo stateInfo =
            _animator.GetCurrentAnimatorStateInfo(0);

        // Verifica se o estado PlayerShootAnimation terminou.
        if (stateInfo.IsName("PlayerShootAnimation") &&
            stateInfo.normalizedTime >= 1f)
        {
            // Libera as transições de movimento novamente.
            _animator.SetBool(IsShootingBool, false);
        }
    }

    private void OnFire(InputValue inputValue)
    {
        _fireContinously = inputValue.isPressed;

        if (inputValue.isPressed)
        {
            _fireSingle = true;
        }
    }
}
