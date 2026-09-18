using UnityEngine;


public class LookAtCam : MonoBehaviour
{
    private Transform cam;

    void Start()
    {
        cam = Camera.main.transform;
    }
    void Update()
    {
        transform.rotation = cam.rotation;
    }
}
