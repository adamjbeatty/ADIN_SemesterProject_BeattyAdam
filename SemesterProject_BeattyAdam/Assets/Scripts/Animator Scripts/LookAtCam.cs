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
        if(cam == null)
        {
            cam = Camera.main.transform;
        }
        transform.rotation = cam.rotation;
    }
}
