using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeathFall : MonoBehaviour
{
    public GameObject playerObject;
    public Rigidbody rb;
    public LayerMask whatIsDeath;

    public GameObject[]enemies;
    public Vector3 teleportPos;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            transform.position = new Vector3(35.26f, 32.02f, 134.98f);
        }
            
    }
    private void OnCollisionEnter(Collision collision)
    {
        //Debug.Log(collision.gameObject.layer);
        //teleportPos = new Vector3(-0.24f, 28.5f,61.34f);
        if (collision.gameObject.layer == 12)
        {
            Debug.Log("dead");
            gameObject.transform.position = teleportPos;

            foreach (GameObject enemy in enemies)
            {
                enemy.SetActive(true);
            }

        }
        if (collision.gameObject.layer == 7)
        {
            teleportPos =  new Vector3(collision.gameObject.transform.position.x + 0.5f, collision.gameObject.transform.position.y + 1.5f, 
                collision.gameObject.transform.position.z + 0.5f);
            collision.gameObject.GetComponent<Renderer>().material.SetColor("_Color", Color.green);
        }
    }
}
