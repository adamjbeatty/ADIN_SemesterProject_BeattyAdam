using UnityEngine;

public class DestroyTracer : MonoBehaviour
{
    private void OnDestroy()
    {
        // Prints the full call stack to the Console when destroyed
        print($"{gameObject.name} was destroyed! Stack trace:\n{System.Environment.StackTrace}");
    }
}
