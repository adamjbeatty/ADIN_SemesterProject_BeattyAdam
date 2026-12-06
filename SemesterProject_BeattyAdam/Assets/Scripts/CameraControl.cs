using System.Collections;
using UnityEngine;
using System;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using System.Collections.Generic;
using NUnit.Framework.Internal;
using UnityEngine.Rendering.Universal;
using Unity.VisualScripting;
using System.Linq;
using UnityEngine.UIElements;

public class CameraControl : MonoBehaviour
{
    public Transform pivotTarget; //point that the camera rotates around
    public Transform vertPivot;
    public Camera overlayCamera;
    public float rotationSpeed;
    public float scrollSpeed;
    public float moveSpeed;
    private Vector3 truePos;
    private float trueZoom;
    private Quaternion trueRotation;
    public bool freeCam = true;
    public bool controlLock = false;
    [SerializeField] Vector2Int mapEdges;
    CanvasScript canvas;
    Vector3 forward;
    Vector3 right;
    private UnityEngine.Vector3 mousePosition;
    public Unit inspectedUnit = null;



    private List<MeshRenderer> currentlyHidden = new List<MeshRenderer>();
    private List<MeshRenderer> newHidden = new List<MeshRenderer>();
    


    void Awake()
    {
        
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        canvas = CanvasScript.Instance;

        if(transform.GetComponent<Camera>().orthographic)
        {
            transform.GetComponent<Camera>().orthographicSize = 4;
        }
        
        rotationSpeed = 50.0f;
        scrollSpeed = .2f;
        moveSpeed = 5f;

        forward = transform.forward;
        forward.y = 0f;
        forward.Normalize();

        right = transform.right;
        right.y = 0f;
        right.Normalize();
        
        truePos = transform.position;
        trueRotation = transform.rotation;
        trueZoom = transform.GetComponent<Camera>().orthographicSize;
    }

    

    private Ray castRay;
    public Transform target = null;
    public Camera mainCamera;

    public static event Action OnClick;
    public static event Action OnRClick;
    public static event Action OnFlyToEnd;
    
    

    void Update()
    {
        if(freeCam && !controlLock && pivotTarget != null)
        {
            //rotate camera left
            if(UnityEngine.InputSystem.Keyboard.current.eKey.isPressed || UnityEngine.InputSystem.Keyboard.current.rightArrowKey.isPressed)
            {
                pivotTarget.transform.Rotate(-rotationSpeed * Vector3.up * Time.deltaTime);
            }
            //rotate camera right
            else if(UnityEngine.InputSystem.Keyboard.current.qKey.isPressed || UnityEngine.InputSystem.Keyboard.current.leftArrowKey.isPressed) 
            {
                pivotTarget.transform.Rotate(rotationSpeed * Vector3.up * Time.deltaTime);
            }
            if((UnityEngine.InputSystem.Keyboard.current.rKey.isPressed || UnityEngine.InputSystem.Keyboard.current.upArrowKey.isPressed) && (vertPivot.rotation.eulerAngles.x > 335f || vertPivot.rotation.eulerAngles.x < 34f))
            {
                vertPivot.transform.Rotate(rotationSpeed * 0.5f * new Vector3(1f,0f,0f) * Time.deltaTime);
                vertPivot.transform.Rotate(-rotationSpeed * 0.5f * new Vector3(0f,0f,1f) * Time.deltaTime);
            }
            else if((UnityEngine.InputSystem.Keyboard.current.fKey.isPressed || UnityEngine.InputSystem.Keyboard.current.downArrowKey.isPressed) && (vertPivot.rotation.eulerAngles.x > 345f || vertPivot.rotation.eulerAngles.x < 44f))
            {
                vertPivot.transform.Rotate(-rotationSpeed * 0.5f * new Vector3(1f,0f,0f) * Time.deltaTime);
                vertPivot.transform.Rotate(rotationSpeed * 0.5f * new Vector3(0f,0f,1f) * Time.deltaTime);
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
            //Vector3 clampedRot = vertPivot.rotation.eulerAngles;
            clampedPos.x = Mathf.Clamp(pivotTarget.position.x, -0.5f, mapEdges.x);
            clampedPos.z = Mathf.Clamp(pivotTarget.position.z, -0.5f, mapEdges.y);

            //clampedRot.x = Mathf.Clamp(vertPivot.rotation.eulerAngles.x, -15.418f, 34.319f);
            //clampedRot.y = Mathf.Clamp(vertPivot.rotation.eulerAngles.y, -1.649f, -13.302f);
            //clampedRot.z = Mathf.Clamp(vertPivot.rotation.eulerAngles.z, 16.006f, -43.107f);

            //vertPivot.transform.rotation = Quaternion.Euler(clampedRot);
            pivotTarget.position = clampedPos;
            truePos = transform.position;
            trueRotation = transform.rotation;
        

            Vector2 scroll = UnityEngine.InputSystem.Mouse.current.scroll.ReadValue();
            if(scroll.y > 0f)
            {
                transform.GetComponent<Camera>().orthographicSize -= scrollSpeed;
                overlayCamera.orthographicSize -= scrollSpeed;
            }
            else if(scroll.y < 0f)
            {
                transform.GetComponent<Camera>().orthographicSize += scrollSpeed;
                overlayCamera.orthographicSize += scrollSpeed;
            }

            transform.GetComponent<Camera>().orthographicSize = Mathf.Clamp(transform.GetComponent<Camera>().orthographicSize,.5f,8f);
            overlayCamera.orthographicSize = Mathf.Clamp(transform.GetComponent<Camera>().orthographicSize,.5f,8f);
            trueZoom = transform.GetComponent<Camera>().orthographicSize;
        }

        /*
        if(UnityEngine.InputSystem.Keyboard.current.rKey.isPressed)
        {
            string currentScene = SceneManager.GetActiveScene().name;
			SceneManager.LoadScene(currentScene);
        }
        */

        if(UnityEngine.InputSystem.Keyboard.current.escapeKey.isPressed)
        {
            if(!freeCam)
            {
                Reset();
            }
        }

        if(inspectedUnit != null)
        {
            ClearView(inspectedUnit.transform);
        }




        mousePosition = UnityEngine.InputSystem.Mouse.current.position.ReadValue();
        castRay = mainCamera.ScreenPointToRay(mousePosition);

        if(!EventSystem.current.IsPointerOverGameObject())
        {
            RaycastHit collision;
            if(Physics.Raycast(castRay, out collision))
            {

                if(target != null && collision.transform != target)
                {
                    DeHover(target);
                }
                target = collision.transform;

                if(target.transform.CompareTag("Tile"))
                {
                    //detects if hovered tile is diferent than last hovered tile
                    if(target != collision.transform && target != null)
                    {
                        //lowers no longer hovered tiles
                        target.position = new UnityEngine.Vector3(target.position.x, 0f, target.position.z);
                    }

                    //sets target to current tile
                    target = collision.transform;
                    target.position = new UnityEngine.Vector3(target.position.x, .25f, target.position.z);
                }
                else if(target.transform.CompareTag("Unit"))
                {
                    if(target.GetComponentInParent<Unit>().inBattle)
                    {
                        target.GetComponentInParent<Unit>().ShowText();
                        target.GetComponentInParent<Unit>().ShowHealth();
                    }
                }
                else if(target.transform.CompareTag("Enemy"))
                {
                    if(target.GetComponentInParent<Unit>().inBattle)
                    {
                        target.GetComponentInParent<Unit>().ShowHealth();
                        target.GetComponentInParent<Unit>().ShowText();
                    }
                }
            }
            else if(target != null)
            {
                DeHover(target);
                target = null;
            }
        }
        else if(target != null)
        {
            DeHover(target);
            target = null;
        }


        if(Mouse.current.leftButton.wasPressedThisFrame)
        {
            OnClick?.Invoke();
        }
        if(Mouse.current.rightButton.wasPressedThisFrame)
        {
            OnRClick?.Invoke();
        }
        
        //print(target);
    }

    private void DeHover(Transform target)
    {
        if(target.CompareTag("Tile"))
        {
            target.position = new UnityEngine.Vector3(target.position.x, 0f, target.position.z);
        }
        else if(target.CompareTag("Unit"))
        {
            target.GetComponentInParent<Unit>(true).HideText();
            target.GetComponentInParent<Unit>(true).HideHealth();
        }
        else if(target.CompareTag("Enemy"))
        {
            target.GetComponentInParent<Unit>(true).HideText();
            target.GetComponentInParent<Unit>(true).HideHealth();
        }
        target = null;
    }


    public IEnumerator FlyTo(Vector3 pos, Quaternion rotation, float zoom = -1f)
    {
        Vector3 startPos = transform.position;
        Quaternion startRot = transform.rotation;

        float startZoom;
        if(zoom != -1)
        {
            if(transform.GetComponent<Camera>().orthographic)
            {
                startZoom = transform.GetComponent<Camera>().orthographicSize;
            }
            else
            {
                startZoom = transform.GetComponent<Camera>().fieldOfView;
            }
        }
        else
        {
            if(transform.GetComponent<Camera>().orthographic)
            {
                zoom = transform.GetComponent<Camera>().orthographicSize;
            }
            else
            {
                zoom = transform.GetComponent<Camera>().fieldOfView;
            }
            startZoom = zoom;
        }

        float time = 0f;

        while(time < 1)
        {
            time += Time.deltaTime;
            float t = time;

            // Use SmoothStep for an elegant ease-in and ease-out effect
            t = Mathf.SmoothStep(0, 1, t);

            if(transform.GetComponent<Camera>().orthographic)
            {
                transform.GetComponent<Camera>().orthographicSize = Mathf.Lerp(startZoom, zoom, t);
            }
            else
            {
                //transform.GetComponent<Camera>().fieldOfView = Mathf.Lerp(startZoom, zoom, t);
            }

            transform.position = Vector3.Lerp(startPos, pos, t);
            transform.rotation = Quaternion.Slerp(startRot, rotation, t);

            yield return null;
        }

        transform.GetComponent<Camera>().orthographicSize = zoom;
        transform.position = pos;
        transform.rotation = rotation;

        OnFlyToEnd?.Invoke();
    }

    public void FlyTo(Transform obj)
    {
        StartCoroutine(FlyTo(obj.position, obj.rotation));
    }
    

    public IEnumerator CoReset()
    {
        controlLock = true;
        transform.SetParent(pivotTarget,true);

        canvas.CloseAllDisplays(false);

        yield return StartCoroutine(FlyTo(truePos,trueRotation,trueZoom));
        freeCam = true;
        controlLock = false;
    }

    public void Reset()
    {
        if(!controlLock && truePos != transform.position)
        {
            inspectedUnit = null;
            StartCoroutine(CoReset());
        }
    }
    public IEnumerator CoDisplayUnit(Unit unit)
    {
        transform.SetParent(null, true);
        freeCam = false;
        controlLock = true;

        Transform newPoint= null;
        if(transform.GetComponent<Camera>().orthographic)
        {
            newPoint = unit.OrthoDisplayPoint;
        }
        else
        {
            newPoint = unit.PerspDisplayPoint;
        }
        yield return StartCoroutine(FlyTo(newPoint.position, newPoint.rotation, 1.3f));

        if(unit.transform.CompareTag("Unit"))
        {
            if(unit.canEdit)
            {
                InventoryUI.Instance.viewOnly = false;
            }
            else
            {
                InventoryUI.Instance.viewOnly = true;
            }
            InventoryUI.Instance.currentType = InventoryUI.Type.unit;
        }
        else if(unit.transform.CompareTag("Enemy"))
        {
            InventoryUI.Instance.viewOnly = true;
            InventoryUI.Instance.currentType = InventoryUI.Type.enemy;
        }

        canvas.OpenEquipDisplay(unit);
        canvas.OpenInventoryDisplay();
        canvas.OpenStatsDisplay();
        canvas.OpenCurrencyDisplay();
        if(InventoryUI.Instance != null)
        {
            InventoryUI.Instance.PopulateInventory();
            InventoryUI.Instance.UpdateSize();
        }
        controlLock = false;
        inspectedUnit = unit;
    }

    public void DisplayUnit(Unit unit,bool bypass=false)
    {
        if(!controlLock && freeCam)
        {
            truePos = transform.position;
            trueRotation = transform.rotation;
            trueZoom = transform.GetComponent<Camera>().orthographicSize;

            StartCoroutine(CoDisplayUnit(unit));
        }
    }



    public void ClearView(Transform target)
    {
        Vector3 direction = target.position - transform.position;
        float distance = direction.magnitude;

        newHidden.Clear();

        RaycastHit[] hits = Physics.RaycastAll(transform.position, direction.normalized, distance);

         foreach (RaycastHit hit in hits)
        {
            if (hit.collider.TryGetComponent<MeshRenderer>(out MeshRenderer renderer) && !hit.transform == target)
            {
                newHidden.Add(renderer);

                if (renderer.enabled)
                {
                    renderer.enabled = false;
                }
            }
        }

        foreach (MeshRenderer oldRenderer in currentlyHidden)
        {
            if (!newHidden.Contains(oldRenderer) && oldRenderer != null)
            {
                oldRenderer.enabled = true;
            }
        }

        currentlyHidden.Clear();
        currentlyHidden.AddRange(newHidden);
    }
}
