using UnityEditor;
using UnityEngine;

public class SpawnPointGizmos : MonoBehaviour
{
    [Range(0f, 5f)]
    [SerializeField] int offSetY = 2;
    public bool enableGizmos = true; 

    private void OnDrawGizmos()
    {
        if (enableGizmos)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawSphere(transform.position, 1);

            Gizmos.color = Color.red;
            Gizmos.DrawIcon(new Vector3(transform.position.x, transform.position.y + offSetY, transform.position.z), "SpawnSymbol", true, Color.red);

            Handles.Label(new Vector3(transform.position.x, transform.position.y + offSetY + 1, transform.position.z), gameObject.name);
        }

    }

}
