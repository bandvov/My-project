using UnityEngine;

public class FollowCamera : MonoBehaviour
{
    public float distance = 2f;

    void Update()
    {
        Transform cam = Camera.main.transform;

        transform.position =
            cam.position +
            cam.forward * distance;
    }
}