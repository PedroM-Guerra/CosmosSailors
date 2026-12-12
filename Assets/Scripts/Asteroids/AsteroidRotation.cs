using UnityEngine;

public class AsteroidRotation : MonoBehaviour
{
    [Header("Configurações de rotação")]
    [SerializeField] private float minRotationSpeed = 5f;
    [SerializeField] private float maxRotationSpeed = 20f;

    [Header("Configurações de profundidade")]
    [SerializeField] private float minZPositive = 2f;
    [SerializeField] private float maxZPositive = 5f;

    [SerializeField] private float minZNegative = -4f;
    [SerializeField] private float maxZNegative = -2f;

    private Vector3 _rotationAxis;
    private float _rotationSpeed;

    private void Start()
    {
        // Sorteia um eixo de rotação tridimensional
        _rotationAxis = Random.onUnitSphere;

        // Sorteia uma velocidade de rotação
        _rotationSpeed = Random.Range(
            minRotationSpeed,
            maxRotationSpeed
        );

        // Define a profundidade inicial do asteroide
        RandomizeDepth();
    }

    private void Update()
    {
        // Rotaciona continuamente o asteroide
        transform.Rotate(
            _rotationAxis,
            _rotationSpeed * Time.deltaTime,
            Space.Self
        );
    }

    private void RandomizeDepth()
    {
        // Sorteia se o asteroide ficará à frente ou atrás
        bool positiveZ = Random.value >= 0.5f;

        // Sorteia a posição dentro do intervalo escolhido
        float randomZ = positiveZ
            ? Random.Range(minZPositive, maxZPositive)
            : Random.Range(minZNegative, maxZNegative);

        // Preserva as posições X e Y
        Vector3 position = transform.position;
        position.z = randomZ;

        // Aplica a profundidade apenas uma vez
        transform.position = position;
    }
}