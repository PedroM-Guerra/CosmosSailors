
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Movimentação")]
    public float thrustForce = 5f;
    public float rotationForce = 3f;
    public float maxSpeed = 8f;
    public float maxRotationSpeed = 180f;
    public float brakeForce = 3f;

    private Animator _animator;

    private Vector2 _moveInput;
    private Rigidbody2D _rb;
    private Camera _camera;
    private Collider2D _collider;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _animator = GetComponentInChildren<Animator>();
        _camera = Camera.main;
        _collider = GetComponent<Collider2D>();
    }

    private void Update()
    {
        if (_animator == null)
            return;

        // Propulsão: W
        _animator.SetBool("Propultion", _moveInput.y > 0f);

        // Frenagem: S
        _animator.SetBool("Stop", _moveInput.y < 0f);

        // Virar à esquerda: A
        _animator.SetBool("TurnLeft", _moveInput.x < 0f);

        // Virar à direita: D
        _animator.SetBool("TurnRight", _moveInput.x > 0f);
    }

    private void FixedUpdate()
    {
        // Rotação com inércia: A e D
        _rb.AddTorque(
            -_moveInput.x * rotationForce,
            ForceMode2D.Force
        );

        // Limita a velocidade de rotação
        _rb.angularVelocity = Mathf.Clamp(
            _rb.angularVelocity,
            -maxRotationSpeed,
            maxRotationSpeed
        );

        // Propulsão para a frente: W
        if (_moveInput.y > 0f)
        {
            Vector2 direction = transform.up;

            _rb.AddForce(
                direction * _moveInput.y * thrustForce,
                ForceMode2D.Force
            );
        }

        // Frenagem: S
        // Frenagem com propulsores
        else if (_moveInput.y < 0f)
        {
            Vector2 velocidade = _rb.linearVelocity;

            // Calcula quanto a velocidade pode diminuir neste passo
            float reducaoMaxima =
                (brakeForce / _rb.mass) * Time.fixedDeltaTime;

            if (velocidade.magnitude <= reducaoMaxima)
            {
                // Evita que a frenagem inverta o movimento
                _rb.linearVelocity = Vector2.zero;
            }
            else
            {
                // Aplica força contrária à velocidade atual
                Vector2 direcaoFrenagem = -velocidade.normalized;

                _rb.AddForce(
                    direcaoFrenagem * brakeForce,
                    ForceMode2D.Force
                );
            }
        }

        // Limita a velocidade máxima da nave
        _rb.linearVelocity = Vector2.ClampMagnitude(
            _rb.linearVelocity,
            maxSpeed
        );

        // Impede que a nave saia da tela em qualquer situação,
        // inclusive quando estiver deslizando sem pressionar W.
        PreventPlayerGoingOffScreen();
    }

    private void PreventPlayerGoingOffScreen()
    {
        // Verifica se a câmera principal foi encontrada
        if (_camera == null)
            return;

        // Calcula a distância entre a câmera e o plano da nave
        float distance = Mathf.Abs(
            transform.position.z - _camera.transform.position.z
        );

        // Converte os cantos da tela para coordenadas do mundo
        Vector3 bottomLeft = _camera.ViewportToWorldPoint(
            new Vector3(0f, 0f, distance)
        );

        Vector3 topRight = _camera.ViewportToWorldPoint(
            new Vector3(1f, 1f, distance)
        );

        // Obtém metade do tamanho do Collider2D da nave
        // para evitar que parte dela ultrapasse os limites da tela.
        Vector2 extents = _collider != null
            ? (Vector2)_collider.bounds.extents
            : Vector2.zero;

        // Define os limites considerando o tamanho da nave
        float minX = bottomLeft.x + extents.x;
        float maxX = topRight.x - extents.x;
        float minY = bottomLeft.y + extents.y;
        float maxY = topRight.y - extents.y;

        // Guarda a posição e a velocidade atuais
        Vector2 position = _rb.position;
        Vector2 velocity = _rb.linearVelocity;

        // Limite esquerdo
        if (position.x < minX)
        {
            position.x = minX;

            // Impede que a nave continue saindo pela esquerda
            if (velocity.x < 0f)
                velocity.x = 0f;
        }

        // Impede que a velocidade leve a nave para fora pela esquerda
        if (position.x <= minX && velocity.x < 0f)
            velocity.x = 0f;

        // Limite direito
        if (position.x > maxX)
        {
            position.x = maxX;

            // Impede que a nave continue saindo pela direita
            if (velocity.x > 0f)
                velocity.x = 0f;
        }

        // Impede que a velocidade leve a nave para fora pela direita
        if (position.x >= maxX && velocity.x > 0f)
            velocity.x = 0f;

        // Limite inferior
        if (position.y < minY)
        {
            position.y = minY;

            // Impede que a nave continue saindo pela parte inferior
            if (velocity.y < 0f)
                velocity.y = 0f;
        }

        // Impede que a velocidade leve a nave para fora por baixo
        if (position.y <= minY && velocity.y < 0f)
            velocity.y = 0f;

        // Limite superior
        if (position.y > maxY)
        {
            position.y = maxY;

            // Impede que a nave continue saindo pela parte superior
            if (velocity.y > 0f)
                velocity.y = 0f;
        }

        // Impede que a velocidade leve a nave para fora por cima
        if (position.y >= maxY && velocity.y > 0f)
            velocity.y = 0f;

        // Aplica a posição corrigida, caso a nave tenha ultrapassado
        // algum limite da tela.
        _rb.position = position;

        // Zera somente a componente da velocidade que aponta
        // para fora da tela, preservando o movimento no outro eixo.
        _rb.linearVelocity = velocity;
    }

    private void OnMove(InputValue value)
    {
        _moveInput = value.Get<Vector2>();
    }
}
