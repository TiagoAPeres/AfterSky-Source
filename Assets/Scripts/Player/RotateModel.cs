using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotateModel : MonoBehaviour
{
    public Camera camera;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        RotateCharacter();
        //Debug.Log(transform.forward);
    }

    public void RotateCharacter()
    {
        var cameraForward = camera.transform.forward;
        transform.forward = new Vector3(cameraForward.x,0,cameraForward.z);
    }
}
