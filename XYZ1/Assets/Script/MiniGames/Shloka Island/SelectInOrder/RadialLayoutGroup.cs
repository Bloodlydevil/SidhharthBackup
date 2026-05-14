using UnityEngine;

[ExecuteInEditMode]
public class RadialLayoutGroup : MonoBehaviour
{
    [Header("Layout Settings")]
    public float radius = 100f;
    [Range(0f, 360f)]
    public float startAngle = 90f; // 90 is the top (North)

    [Header("Orientation")]
    public bool rotateToFaceCenter = false;

    void Update()
    {
        ArrangeChildren();
    }

    public void ArrangeChildren()
    {
        int childCount = transform.childCount;
        if (childCount == 0) return;

        // Calculate the angle between each child
        float angleStep = 360f / childCount;

        for (int i = 0; i < childCount; i++)
        {
            Transform child = transform.GetChild(i);
            if (child == null || !child.gameObject.activeSelf) continue;

            // Calculate current angle (in radians)
            float currentAngle = (startAngle + (i * angleStep)) * Mathf.Deg2Rad;

            // Calculate position using Polar to Cartesian coordinates
            // x = r * cos(theta), y = r * sin(theta)
            float x = Mathf.Cos(currentAngle) * radius;
            float y = Mathf.Sin(currentAngle) * radius;

            child.localPosition = new Vector3(x, y, 0);

            // Optional: Rotate the child to look at the center or face outward
            if (rotateToFaceCenter)
            {
                float rotationAngle = (startAngle + (i * angleStep));
                child.localRotation = Quaternion.Euler(0, 0, rotationAngle - 90f);
            }
        }
    }
}