using UnityEngine;
using UnityEngine.InputSystem;

public class CameraControl : MonoBehaviour
{
    public Transform pivotTarget; //point that the camera rotates around
    public float rotationSpeed;
    public float scrollSpeed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rotationSpeed = 50.0f;
        scrollSpeed = 1.5f;
    }

    // Update is called once per frame
    void Update()
    {
        //rotate camera left
        if(UnityEngine.InputSystem.Keyboard.current.eKey.isPressed)
        {
            transform.RotateAround(pivotTarget.position, Vector3.up, rotationSpeed * Time.deltaTime * -1);
        }
        //rotate camera right
        else if(UnityEngine.InputSystem.Keyboard.current.qKey.isPressed)
        {
            transform.RotateAround(pivotTarget.position, Vector3.up, rotationSpeed * Time.deltaTime);
        }

        Vector2 scroll = UnityEngine.InputSystem.Mouse.current.scroll.ReadValue();
        if(scroll.y > 0f)
        {
            transform.Translate(Vector3.forward * scrollSpeed);
            Debug.Log(scrollSpeed);
        }
        else if(scroll.y < 0f)
        {
            transform.Translate(Vector3.back * scrollSpeed);
        }
    }
}
