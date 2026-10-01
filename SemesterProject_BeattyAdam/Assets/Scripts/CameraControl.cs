using UnityEngine;
using UnityEngine.SceneManagement;

public class CameraControl : MonoBehaviour
{
    public Transform pivotTarget; //point that the camera rotates around
    public float rotationSpeed;
    public float scrollSpeed;
    public float moveSpeed;
    [SerializeField] Vector2Int mapEdges;
    Vector3 forward;
    Vector3 right;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rotationSpeed = 50.0f;
        scrollSpeed = .2f;
        moveSpeed = 5f;

        forward = transform.forward;
        forward.y = 0f;
        forward.Normalize();

        right = transform.right;
        right.y = 0f;
        right.Normalize();
    }

    // Update is called once per frame
    void Update()
    {
        //rotate camera left
        if(UnityEngine.InputSystem.Keyboard.current.eKey.isPressed)
        {
            //transform.RotateAround(pivotTarget.position, Vector3.up, rotationSpeed * Time.deltaTime * -1);
            pivotTarget.transform.Rotate(-rotationSpeed * Vector3.up * Time.deltaTime);
        }
        //rotate camera right
        else if(UnityEngine.InputSystem.Keyboard.current.qKey.isPressed)
        {
            //transform.RotateAround(pivotTarget.position, Vector3.up, rotationSpeed * Time.deltaTime);
            pivotTarget.transform.Rotate(rotationSpeed * Vector3.up * Time.deltaTime);
        }

        if(UnityEngine.InputSystem.Keyboard.current.wKey.isPressed)
        {
            pivotTarget.transform.Translate((moveSpeed * Time.deltaTime) * forward);
        }
        if(UnityEngine.InputSystem.Keyboard.current.aKey.isPressed)
        {
            pivotTarget.transform.Translate((moveSpeed * Time.deltaTime) * -right);
        }
        if(UnityEngine.InputSystem.Keyboard.current.sKey.isPressed)
        {
            pivotTarget.transform.Translate((moveSpeed * Time.deltaTime) * -forward);
        }
        if(UnityEngine.InputSystem.Keyboard.current.dKey.isPressed)
        {
            pivotTarget.transform.Translate((moveSpeed * Time.deltaTime) * right);
        }

        Vector3 clampedPos = pivotTarget.position;
        clampedPos.x = Mathf.Clamp(pivotTarget.position.x, -0.5f, mapEdges.x);
        clampedPos.z = Mathf.Clamp(pivotTarget.position.z, -0.5f, mapEdges.y);
        pivotTarget.position = clampedPos;

        Vector2 scroll = UnityEngine.InputSystem.Mouse.current.scroll.ReadValue();
        if(scroll.y > 0f)
        {
            transform.GetComponent<Camera>().orthographicSize -= scrollSpeed;
        }
        else if(scroll.y < 0f)
        {
            transform.GetComponent<Camera>().orthographicSize += scrollSpeed;
        }

        transform.GetComponent<Camera>().orthographicSize = Mathf.Clamp(transform.GetComponent<Camera>().orthographicSize,.5f,8f);


        if(UnityEngine.InputSystem.Keyboard.current.rKey.isPressed)
        {
            string currentScene = SceneManager.GetActiveScene().name;
			SceneManager.LoadScene(currentScene);
        }
    }
}
