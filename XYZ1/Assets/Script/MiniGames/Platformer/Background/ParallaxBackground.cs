using UnityEngine;

public class ParallaxLayer : MonoBehaviour
{
    [SerializeField] float parallaxFactor = 0.5f;

    Transform cam;
    float startX;

    void Start()
    {
        cam = Camera.main.transform;
        startX = transform.position.x;
    }

    void LateUpdate()
    {
        if (cam == null)
        {
            if (Camera.main != null)
                cam = Camera.main.transform;
            else
                return; 
        }

        float x = startX + cam.position.x * parallaxFactor;
        transform.position = new Vector3(x, transform.position.y, transform.position.z);
    }
}