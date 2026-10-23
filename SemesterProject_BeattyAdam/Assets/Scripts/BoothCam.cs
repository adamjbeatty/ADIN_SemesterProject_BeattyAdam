using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class BoothCam : MonoBehaviour
{
    private Camera cam;
    public RenderTexture texture;
    private Texture2D image;
    private CanvasScript canvas;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        //canvas = FindAnyObjectByType<CanvasScript>();
        //cam = GetComponent<Camera>();
    }

    void Start()
    {
        canvas = FindAnyObjectByType<CanvasScript>();
        cam = GetComponent<Camera>();
    }


    public Texture2D Photograph(Transform unit)
    {
        if(canvas == null)
        {
            canvas = FindAnyObjectByType<CanvasScript>();
        }
        if(cam == null)
        {
            cam = GetComponent<Camera>();
        }
        

        Vector3 origin = unit.position;
        Quaternion originRotation = unit.rotation;
        unit.position = new Vector3(0f,20f,0f);

        unit.LookAt(transform);

        cam.Render();


        image = new Texture2D(texture.width, texture.height, TextureFormat.RGBA32, false);
        RenderTexture previousActive = RenderTexture.active;
        RenderTexture.active = texture;
        image.ReadPixels(new Rect(0, 0, texture.width, texture.height), 0, 0);
        image.Apply();
        RenderTexture.active = previousActive;

        //Graphics.CopyTexture(texture,image);


        unit.position = origin;
        unit.rotation = originRotation;

        return image;
    }

}
