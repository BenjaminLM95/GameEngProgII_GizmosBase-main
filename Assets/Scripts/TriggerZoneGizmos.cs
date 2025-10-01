using UnityEditor;
using UnityEngine;

public class TriggerZoneGizmos : MonoBehaviour
{
    [Range(0, 10)]
    [SerializeField] int offSetY = 2; 

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, new Vector3(transform.position.x, transform.position.y + 30, transform.position.z));

        Handles.Label(new Vector3(transform.position.x, transform.position.y + offSetY, transform.position.z), "Trigger Zone!!"); 
    }
}
