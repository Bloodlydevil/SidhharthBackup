using UnityEngine;

public class BalloonIdleFloat : MonoBehaviour
{
    [SerializeField] float amplitude = 15f;   // how far up or down
    [SerializeField] float speed = 2.5f;        // how fast

    Vector3 startPos;

    void Start()
    {
        startPos = transform.localPosition;
    
        speed += Random.Range(-0.5f, 0.5f);
    }

    void Update()
    {
        float y = Mathf.Sin(Time.time * speed) * amplitude;
        transform.localPosition = startPos + new Vector3(0, y, 0);
    }
}
