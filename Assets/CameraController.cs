using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform target;
    public float yOffset = 1.5f;
    public float smoothSpeed = 6f;

    float highestY;

    void Start()
    {
        if (target == null)
        {
            GameObject p = GameObject.Find("player");
            if (p != null) target = p.transform;
        }

        highestY = transform.position.y;
        if (target != null)
            highestY = Mathf.Max(highestY, target.position.y + yOffset);
    }

    void LateUpdate()
    {
        if (target == null) return;

        float desiredY = target.position.y + yOffset;
        if (desiredY > highestY)
            highestY = desiredY;

        float nextY = Mathf.Lerp(transform.position.y, highestY, Time.deltaTime * smoothSpeed);
        transform.position = new Vector3(transform.position.x, nextY, transform.position.z);
    }
}