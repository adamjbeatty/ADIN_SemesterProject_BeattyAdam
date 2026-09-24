using UnityEngine;

public class ArrowAnimation : MonoBehaviour
{

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(60f * Time.deltaTime * Vector2.up);
    }
}
