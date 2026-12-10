
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [Header("Perseguição")]
    [SerializeField] private float _thrustForce = 5f;
    [SerializeField] private float _maxSpeed = 8f;

    [Header("Patrulha")]
    [SerializeField] private float _patrolThrustForce = 2f;
    [SerializeField] private float _patrolMaxSpeed = 3f;
    [SerializeField] private float _patrolDeceleration = 5f;

    [Header("Rotação")]
    [SerializeField] private float _rotationForce = 3f;
    [SerializeField] private float _maxRotationSpeed = 180f;
    [SerializeField] private float _rotationResponsiveness = 4f;
    [SerializeField] private float _thrustAngleTolerance = 20f;

    [Header("Assistência de Voo")]
    [SerializeField] private float _driftBrakeForce = 6f;
    [SerializeField] private float _minSpeedForDriftCorrection = 1f;
    [SerializeField, Range(0f, 1f)]
    private float _velocityAlignmentThreshold = 0.5f;

    [Header("Pausa para mirar no jogador")]
    [SerializeField] private float _aimPauseInterval = 4f;
    [SerializeField] private float _aimPauseDuration = 1f;
    [SerializeField] private float _aimBrakeForce = 10f;

    private float _aimPauseTimer;
    private float _aimPauseRemaining;
    private bool _isAimingPause;

    // Informa se o inimigo está na pausa para mirar no jogador.
    public bool IsAimingPause => _isAimingPause;

    [Header("Limites da tela")]
    [SerializeField, Range(0f, 0.2f)]
    private float _screenBorder = 0.03f;

    [Header("Retorno à tela")]
    [SerializeField] private float _returnBrakeForce = 12f;
    [SerializeField] private float _returnThrustForce = 7f;
    [SerializeField] private float _returnRotationForce = 5f;
    [SerializeField] private float _returnRotationResponsiveness = 7f;

    private bool _isReturningToScreen;

    private Rigidbody2D _rigidbody;
    private PlayerAwarenessController _playerAwarenessController;
    private Animator _animator;
    private float _changeDirectionCooldown;
    private Vector2 _targetDirection;
    private Camera _camera;

    private bool IsChasingPlayer =>
        _playerAwarenessController != null &&
        _playerAwarenessController.AwareOfPlayer;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _playerAwarenessController = GetComponent<PlayerAwarenessController>();
        _animator = GetComponentInChildren<Animator>();
        _targetDirection = transform.up;
        _camera = Camera.main;
    }

    private void FixedUpdate()
    {
        UpdateTargetDirection();
        UpdateAimingPause();
        RotateTowardsTarget();
        ApplyThrust();
        LimitSpeed();
        UpdatePropulsionAnimation();
    }

    private void UpdateTargetDirection()
    {
        HandleRandomDirectionChange();
        HandlePlayerTargeting();
        HandleEnemyOffScreen();

    }

    private void HandleRandomDirectionChange()
    {
        _changeDirectionCooldown -= Time.fixedDeltaTime;

        if (_changeDirectionCooldown <= 0f)
        {
            float angleChange = Random.Range(-90f, 90f);

            Quaternion rotation = Quaternion.AngleAxis(
                angleChange,
                transform.forward
            );

            _targetDirection = rotation * _targetDirection;
            _changeDirectionCooldown = Random.Range(1f, 5f);
        }
    }

    private void HandlePlayerTargeting()
    {
        if (IsChasingPlayer)
        {
            _targetDirection =
                _playerAwarenessController.DirectionToPlayer;
        }
    }

    private void HandleEnemyOffScreen()
    {
        // Verifica se a câmera principal foi encontrada.
        if (_camera == null)
            return;

        // Converte a posição do inimigo para coordenadas da tela.
        // X e Y ficam entre 0 e 1 enquanto estiver dentro da tela.
        Vector3 screenPosition =
            _camera.WorldToViewportPoint(transform.position);

        // Define a distância entre a câmera e o plano do inimigo.
        float distance = Mathf.Abs(
            transform.position.z - _camera.transform.position.z
        );

        // Obtém o centro da tela em coordenadas do mundo.
        Vector3 screenCenter = _camera.ViewportToWorldPoint(
            new Vector3(0.5f, 0.5f, distance)
        );

        // Permite que o inimigo saia um pouco da tela antes de retornar.
        bool outsideScreen =
            screenPosition.x < -_screenBorder ||
            screenPosition.x > 1f + _screenBorder ||
            screenPosition.y < -_screenBorder ||
            screenPosition.y > 1f + _screenBorder;

        // Define uma área segura dentro da tela.
        // O inimigo precisa voltar para essa área para encerrar o retorno.
        bool safelyInsideScreen =
            screenPosition.x > _screenBorder &&
            screenPosition.x < 1f - _screenBorder &&
            screenPosition.y > _screenBorder &&
            screenPosition.y < 1f - _screenBorder;

        // Inicia o retorno quando ultrapassa a margem configurada.
        if (outsideScreen)
        {
            _isReturningToScreen = true;
        }

        // Enquanto estiver retornando, mantém o alvo direcionado ao centro.
        if (_isReturningToScreen)
        {
            // Só encerra o retorno quando estiver novamente dentro da área segura.
            if (safelyInsideScreen)
            {
                _isReturningToScreen = false;
                return;
            }

            // Calcula a direção do inimigo até o centro da tela.
            Vector2 directionToCenter =
                (Vector2)(screenCenter - transform.position);

            if (directionToCenter.sqrMagnitude > 0.0001f)
            {
                _targetDirection = directionToCenter.normalized;
            }
        }
    }

    private void RotateTowardsTarget()
    {
        if (_targetDirection.sqrMagnitude < 0.0001f)
            return;

        float angleToTarget = Vector2.SignedAngle(
            transform.up,
            _targetDirection
        );

        // Usa uma resposta de rotação mais rápida durante o retorno à tela.
        float currentRotationResponsiveness = _isReturningToScreen
            ? _returnRotationResponsiveness
            : _rotationResponsiveness;

        float currentRotationForce = _isReturningToScreen
            ? _returnRotationForce
            : _rotationForce;

        // Define uma velocidade de rotação desejada.
        float targetAngularVelocity = Mathf.Clamp(
            angleToTarget * currentRotationResponsiveness,
            -_maxRotationSpeed,
            _maxRotationSpeed
        );

        // Compara a rotação desejada com a rotação atual.
        float angularVelocityError =
            targetAngularVelocity - _rigidbody.angularVelocity;

        // Converte o erro em uma aplicação limitada de torque.
        float torqueInput = Mathf.Clamp(
            angularVelocityError / _maxRotationSpeed,
            -1f,
            1f
        );

        // Aplica torque para orientar a nave na direção desejada.
        _rigidbody.AddTorque(
            torqueInput * currentRotationForce,
            ForceMode2D.Force
        );

        // Mantém a velocidade de rotação dentro do limite.
        _rigidbody.angularVelocity = Mathf.Clamp(
            _rigidbody.angularVelocity,
            -_maxRotationSpeed,
            _maxRotationSpeed
        );
    }

    private void ApplyThrust()
    {
        // Durante o retorno à tela, prioriza corrigir a trajetória.
        if (_isReturningToScreen)
        {
            Vector2 returnDirection = _targetDirection.normalized;
            Vector2 returnVelocity = _rigidbody.linearVelocity;
            float returnSpeed = returnVelocity.magnitude;

            // Freia movimentos laterais ou que estejam afastando o inimigo do centro.
            if (returnSpeed > _minSpeedForDriftCorrection)
            {
                float returnAlignment = Vector2.Dot(
                    returnVelocity.normalized,
                    returnDirection
                );

                if (returnAlignment < 0.75f)
                {
                    _rigidbody.AddForce(
                        -returnVelocity.normalized * _returnBrakeForce,
                        ForceMode2D.Force
                    );
                }
            }

            // Aplica propulsão mais forte quando estiver apontado para o centro.
            float returnAngle = Vector2.Angle(
                transform.up,
                returnDirection
            );

            if (returnAngle <= _thrustAngleTolerance)
            {
                _rigidbody.AddForce(
                    (Vector2)transform.up * _returnThrustForce,
                    ForceMode2D.Force
                );
            }

            // Não executa a propulsão normal enquanto estiver retornando.
            return;
        }

        // Durante a pausa, o inimigo freia até ficar praticamente parado.
        if (_isAimingPause)
        {
            Vector2 pauseVelocity = _rigidbody.linearVelocity;

            if (pauseVelocity.magnitude <= 0.25f)
            {
                _rigidbody.linearVelocity = Vector2.zero;
            }
            else
            {
                // Aplica uma força contrária ao movimento atual.
                _rigidbody.AddForce(
                    -pauseVelocity.normalized * _aimBrakeForce,
                    ForceMode2D.Force
                );
            }

            // Não aplica a propulsão normal durante a pausa.
            return;
        }


        if (_targetDirection.sqrMagnitude < 0.0001f)
            return;

        Vector2 targetDirection = _targetDirection.normalized;
        Vector2 velocity = _rigidbody.linearVelocity;
        float speed = velocity.magnitude;

        if (speed > _minSpeedForDriftCorrection)
        {
            float alignment = Vector2.Dot(
                velocity.normalized,
                targetDirection
            );

            if (alignment < _velocityAlignmentThreshold)
            {
                _rigidbody.AddForce(
                    -velocity.normalized * _driftBrakeForce,
                    ForceMode2D.Force
                );

                return;
            }
        }

        float angleToTarget = Vector2.Angle(
            transform.up,
            targetDirection
        );

        if (angleToTarget <= _thrustAngleTolerance)
        {
            // Usa uma força diferente conforme o modo.
            float currentThrustForce = IsChasingPlayer
                ? _thrustForce
                : _patrolThrustForce;

            _rigidbody.AddForce(
                (Vector2)transform.up * currentThrustForce,
                ForceMode2D.Force
            );
        }
    }

    private void LimitSpeed()
    {
        Vector2 velocity = _rigidbody.linearVelocity;
        float speed = velocity.magnitude;

        if (IsChasingPlayer)
        {
            // Na perseguição, permite uma velocidade maior.
            _rigidbody.linearVelocity = Vector2.ClampMagnitude(
                velocity,
                _maxSpeed
            );
        }
        else if (speed > _patrolMaxSpeed)
        {
            // Na patrulha, reduz a velocidade gradualmente.
            float reducedSpeed = Mathf.MoveTowards(
                speed,
                _patrolMaxSpeed,
                _patrolDeceleration * Time.fixedDeltaTime
            );

            _rigidbody.linearVelocity =
                velocity.normalized * reducedSpeed;
        }
    }

    private void UpdatePropulsionAnimation()
    {
        if (_animator != null)
        {
            _animator.SetBool(
                "Propultion",
                !_isAimingPause &&
                _targetDirection.sqrMagnitude >= 0.0001f
            );
        }
    }

    private void UpdateAimingPause()
    {
        // A pausa periódica acontece somente durante a perseguição.
        if (!IsChasingPlayer)
        {
            _aimPauseTimer = 0f;
            _aimPauseRemaining = 0f;
            _isAimingPause = false;
            return;
        }

        // Durante a pausa, aguarda o tempo mínimo e a desaceleração.
        if (_isAimingPause)
        {
            _aimPauseRemaining -= Time.fixedDeltaTime;

            // Só retoma a perseguição quando estiver praticamente parado.
            if (_aimPauseRemaining <= 0f &&
                _rigidbody.linearVelocity.magnitude <= 0.25f)
            {
                _rigidbody.linearVelocity = Vector2.zero;
                _isAimingPause = false;
            }

            return;
        }

        // Conta o tempo enquanto persegue o jogador normalmente.
        _aimPauseTimer += Time.fixedDeltaTime;

        if (_aimPauseTimer >= _aimPauseInterval)
        {
            // Inicia uma pausa para mirar no jogador.
            _isAimingPause = true;
            _aimPauseRemaining = _aimPauseDuration;
            _aimPauseTimer = 0f;
        }
    }

    public void StopMovement()
    {
        // Interrompe o movimento do inimigo imediatamente.
        _rigidbody.linearVelocity = Vector2.zero;

        // Interrompe também a rotação acumulada.
        _rigidbody.angularVelocity = 0f;

        // Desativa a lógica de movimentação.
        enabled = false;
    }
}
