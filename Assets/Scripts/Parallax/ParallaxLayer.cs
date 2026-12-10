using UnityEngine;

public class ParallaxLayer : MonoBehaviour
{
    public Transform cameraTransform;
    public float parallaxMultiplier = 0.5f;
    private Vector3 previousCameraPosition;

    void Start()
    {
        previousCameraPosition = cameraTransform.position;
    }

    
    void LateUpdate()
    {
        Vector3 deltamovement = cameraTransform.position - previousCameraPosition;
        transform.position += new Vector3 (deltamovement.x*parallaxMultiplier,deltamovement.y*parallaxMultiplier,0);
        previousCameraPosition=cameraTransform.position;
    }
}
