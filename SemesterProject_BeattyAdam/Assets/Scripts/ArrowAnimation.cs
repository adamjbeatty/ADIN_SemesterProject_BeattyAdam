using UnityEngine;

public class ArrowAnimation : MonoBehaviour
{

    MeshRenderer renderer;

    void Start()
    {
        renderer = transform.GetComponent<MeshRenderer>();
        renderer.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        if(renderer.enabled)
        {
            transform.Rotate(60f * Time.deltaTime * Vector2.up);
        }
    }

    public void Activate()
    {
        renderer.enabled = true;
    }
    public void Deactivate()
    {
        renderer.enabled = false;
    }
}
