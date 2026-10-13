using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CameraControl : MonoBehaviour
{
    public Transform pivotTarget; //point that the camera rotates around
    public float rotationSpeed;
    public float scrollSpeed;
    public float moveSpeed;
    private Vector3 truePos;
    private float trueZoom;
    private Quaternion trueRotation;
    private bool freeCam = true;
    [SerializeField] Vector2Int mapEdges;
    CanvasScript canvas;
    Vector3 forward;
    Vector3 right;


    void Awake()
    {
        canvas = FindAnyObjectByType<CanvasScript>();
    }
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
        if(freeCam)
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
            truePos = transform.position;
            trueRotation = transform.rotation;
        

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
            trueZoom = transform.GetComponent<Camera>().orthographicSize;
        }


        if(UnityEngine.InputSystem.Keyboard.current.rKey.isPressed)
        {
            string currentScene = SceneManager.GetActiveScene().name;
			SceneManager.LoadScene(currentScene);
        }

        if(UnityEngine.InputSystem.Keyboard.current.escapeKey.isPressed)
        {
            if(!freeCam)
            {
                Reset();
            }
        }
    }


    public IEnumerator FlyTo(Vector3 pos, Quaternion rotation, float zoom)
    {
        Vector3 startPos = transform.position;
        Quaternion startRot = transform.rotation;
        float startZoom = transform.GetComponent<Camera>().orthographicSize;
        float time = 0f;

        while(time < 1)
        {
            time += Time.deltaTime;
            float t = time;

            // Use SmoothStep for an elegant ease-in and ease-out effect
            t = Mathf.SmoothStep(0, 1, t);

            transform.GetComponent<Camera>().orthographicSize = Mathf.Lerp(startZoom, zoom, t);
            transform.position = Vector3.Lerp(startPos, pos, t);
            transform.rotation = Quaternion.Slerp(startRot, rotation, t);

            yield return null;
        }

        transform.GetComponent<Camera>().orthographicSize = zoom;
        transform.position = pos;
        transform.rotation = rotation;
    }
    

    public IEnumerator CoReset()
    {
        transform.SetParent(pivotTarget,true);

        canvas.HideUnitDisplay();

        yield return StartCoroutine(FlyTo(truePos,trueRotation,trueZoom));
        freeCam = true;
    }

    public void Reset()
    {
        StartCoroutine(CoReset());
    }
    public IEnumerator CoDisplayUnit(Unit unit)
    {
        transform.SetParent(null, true);
        freeCam = false;

        Transform newPoint = unit.DisplayPoint;
        yield return StartCoroutine(FlyTo(newPoint.position, newPoint.rotation, 1.3f));

        if(unit.transform.CompareTag("Unit"))
        {
            canvas.ShowUnitDisplay();
        }
    }

    public void DisplayUnit(Unit unit)
    {
        StartCoroutine(CoDisplayUnit(unit));
    }
}
