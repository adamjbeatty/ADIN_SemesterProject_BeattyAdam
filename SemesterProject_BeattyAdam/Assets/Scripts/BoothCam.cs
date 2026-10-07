using UnityEngine;
using UnityEngine.UI;

public class BoothCam : MonoBehaviour
{
    private Camera cam;
    public RenderTexture texture;
    private CanvasScript canvas;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        canvas = FindAnyObjectByType<CanvasScript>();
        cam = GetComponent<Camera>();
    }

    

    public Texture2D Photograph(Transform unit)
    {
        print("Photo");
        Vector3 origin = unit.position;
        Quaternion originRotation = unit.rotation;
        unit.position = new Vector3(0f,20f,0f);

        unit.LookAt(transform);


        cam.Render();


        Texture2D image = new Texture2D(texture.width, texture.height, TextureFormat.RGBA32, false);
        Graphics.CopyTexture(texture,image);


        unit.position = origin;
        unit.rotation = originRotation;

        return image;
    }

}
