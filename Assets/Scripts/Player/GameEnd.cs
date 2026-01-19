using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameEnd : MonoBehaviour
{
    public GameObject part1, part2;

    public Sprite []spriteArray;
    public Image imageRenderer;

    private bool part1Check, part2Check;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            part1.SetActive(true);
            part2.SetActive(true);
            imageRenderer.sprite = spriteArray[2];
        }
            
    }

    private void OnCollisionEnter(Collision collision)
    {
        Rigidbody rb = collision.collider.GetComponent<Rigidbody>();

        if (collision.collider.tag == "GravPart1")
        {
            part1Check = true;
            Destroy(collision.gameObject);
            imageRenderer.sprite = spriteArray[1];
            if (part2Check)
                imageRenderer.sprite = spriteArray[2];
        }
        if (collision.collider.tag == "GravPart2")
        {
            part2Check = true;
            Destroy(collision.gameObject);
            imageRenderer.sprite = spriteArray[1];
            if (part1Check)
                imageRenderer.sprite = spriteArray[2];
        }
 
        if (collision.collider.tag == "GravityMachine")
        {
            if(part1Check == true)
                part1.SetActive(true);
            if (part2Check == true)
                part2.SetActive(true);
            
            if (part1.activeSelf && part2.activeSelf)
            {
                SceneManager.LoadScene("Game Over");
                Cursor.lockState = CursorLockMode.Confined;
                Cursor.visible = true;
            }
            //Debug.Log(collision.collider.name);
        }
    }
}