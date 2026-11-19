using Unity.Mathematics;
using UnityEngine;

public class LightSway : MonoBehaviour
{
    public float wave = 0;
    private float timer = 0;
    private Quaternion initRotation;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        initRotation = transform.rotation;
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        wave = Mathf.Sin(timer * 0.75f);
        Vector3 sway = new Vector3(0f,20f,0f) * wave;

        transform.localRotation = initRotation * Quaternion.Euler(sway);
    }
}
