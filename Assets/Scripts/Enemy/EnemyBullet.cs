
using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    [Header("Dano")]
    [SerializeField] private float _damage = 15f;

    private Camera _camera;

    private void Awake()
    {
        _camera = Camera.main;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Não destrói o projétil nem causa dano ao tocar em um inimigo.
        // Essa verificação vem primeiro porque os inimigos também
        // possuem HealthController.
        if (collision.GetComponentInParent<EnemyMovement>() != null)
            return;

        // Verifica se o projétil atingiu o jogador,
        // inclusive quando o Collider2D está em um objeto filho.
        HealthController healthController =
            collision.GetComponentInParent<HealthController>();

        if (healthController != null)
        {
            // Aplica dano à vida do jogador.
            healthController.TakeDamage(_damage);

            // Destrói o projétil depois de atingir o jogador.
            Destroy(gameObject);

            return;
        }

        // Remove o projétil ao atingir outro objeto.
        Destroy(gameObject);
    }

    private void Update()
    {
        // Destrói o projétil quando ele sai da tela.
        if (_camera == null)
            return;

        Vector3 screenPosition =
            _camera.WorldToViewportPoint(transform.position);

        if (screenPosition.x < 0f ||
            screenPosition.x > 1f ||
            screenPosition.y < 0f ||
            screenPosition.y > 1f)
        {
            Destroy(gameObject);
        }
    }
}
