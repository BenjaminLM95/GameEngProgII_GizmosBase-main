using UnityEditor;
using UnityEngine;

public class WaypointGizmos : MonoBehaviour
{
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(transform.position, new Vector3(1f, 1f, 1f));
                
        Handles.Label(new Vector3(transform.position.x, transform.position.y + 1.5f, transform.position.z), gameObject.name); 
    }
}
