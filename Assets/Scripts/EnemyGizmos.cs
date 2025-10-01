using UnityEngine;

public class EnemyGizmos : MonoBehaviour
{

    private float movementY = 1f;
    private float offSetY;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        offSetY = movementY;
    }

    // Update is called once per frame
    void Update()
    {
        movementY = Mathf.Sin(Time.time) + offSetY; 
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawIcon(new Vector3(transform.position.x, transform.position.y + movementY, transform.position.z), "EnemyFireSkull", true, Color.red); 
    }
}
