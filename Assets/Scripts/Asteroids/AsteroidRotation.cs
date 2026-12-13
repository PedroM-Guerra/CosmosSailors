using UnityEngine;

public class AsteroidRotation : MonoBehaviour
{
    [Header("Configurações de rotação")]
    [SerializeField] private float minRotationSpeed = 5f;
    [SerializeField] private float maxRotationSpeed = 20f;

    [Header("Configurações de profundidade")]
    [Header("Configurações de profundidade")]
    [SerializeField] private float minZ = 2f;
    [SerializeField] private float maxZ = 5f;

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
        // Preserva as posições X e Y
        Vector3 position = transform.position;

        // Sorteia a profundidade inicial
        position.z = Random.Range(minZ, maxZ);

        // Aplica a posição apenas uma vez
        transform.position = position;
    }
}