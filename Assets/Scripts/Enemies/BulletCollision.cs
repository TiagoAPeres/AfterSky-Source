using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletCollision : MonoBehaviour
{

    public float pushForce;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter(Collision collision)
    {
        Rigidbody rb = collision.collider.GetComponent<Rigidbody>();

        if (rb != null)
        {
            Vector3 direction = collision.transform.position - transform.position;
            direction.y = 0f;
           /* if ((direction.normalized.x < 0) && (direction.normalized.z < 0))
            {
                direction *= -1;
            }
            else if (direction.normalized.x < 0)
            {
                direction.x *= -1;
            }
            else if (direction.normalized.z < 0)
            { 
                direction.z *= -1;
                
            }*/

            rb.AddForce(direction.normalized * pushForce, ForceMode.Impulse);
            Debug.Log(direction.normalized);
        }

        Debug.Log(collision.collider.name);
        Destroy(gameObject);
    }

}
