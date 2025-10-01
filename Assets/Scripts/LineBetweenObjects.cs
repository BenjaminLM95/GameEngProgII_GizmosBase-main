using UnityEngine;

public class LineBetweenObjects : MonoBehaviour
{    
    public Transform pointB;

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.black;
        Gizmos.DrawLine(transform.position, pointB.position); 
    }
}
