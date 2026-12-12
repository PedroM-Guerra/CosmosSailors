using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Configurações de spawn")]
    [SerializeField] private GameObject _enemyPrefab;

    [SerializeField] private float _minimumSpawnTime;
    [SerializeField] private float _maximumSpawnTime;

    [Header("Área de spawn")]
    [SerializeField] private float _spawnRadius = 20f;

    private float _timeUntilSpawn;

    private void Awake()
    {
        SetTimeUntilSpawn();
    }

    private void Update()
    {
        // Atualiza o tempo restante até o próximo spawn
        _timeUntilSpawn -= Time.deltaTime;

        if (_timeUntilSpawn <= 0)
        {
            SpawnEnemy();
            SetTimeUntilSpawn();
        }
    }

    private void SpawnEnemy()
    {
        // Sorteia uma posição dentro da área circular
        Vector2 randomOffset = Random.insideUnitCircle * _spawnRadius;

        // Calcula a posição de spawn, preservando o eixo Z
        Vector3 spawnPosition = transform.position + new Vector3(
            randomOffset.x,
            randomOffset.y,
            0f
        );

        // Instancia o inimigo na posição sorteada
        Instantiate(
            _enemyPrefab,
            spawnPosition,
            Quaternion.identity
        );
    }

    private void SetTimeUntilSpawn()
    {
        // Sorteia o intervalo até o próximo spawn
        _timeUntilSpawn = Random.Range(
            _minimumSpawnTime,
            _maximumSpawnTime
        );
    }

    private void OnDrawGizmosSelected()
    {
        // Exibe a área de spawn na janela Scene
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, _spawnRadius);
    }
}