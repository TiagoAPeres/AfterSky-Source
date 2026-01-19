using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class PlayerCam : MonoBehaviour
{
    public float sens;
    public Slider slider;
    public Transform orientation, camHolder;

    float xRotation, yRotation;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        //Cursor.visible = false;
        sens = PlayerPrefs.GetFloat("mouse sensitivity", 100);
        slider.value = sens/50;
    }

    private void Update()
    {
        PlayerPrefs.SetFloat("mouse sensitivity", sens);
        float mouseX = Input.GetAxisRaw("Mouse X") * Time.deltaTime * sens;
        float mouseY = Input.GetAxisRaw("Mouse Y") * Time.deltaTime * sens;

        yRotation += mouseX;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        camHolder.rotation = Quaternion.Euler(xRotation, yRotation, 0);
        orientation.rotation = Quaternion.Euler(0, yRotation, 0);

    }



    public void SensSlider(float newSens)
    {
        sens = newSens * 50;
    }

    public void DOFOV(float maxFOV)
    {
        GetComponent<Camera>().DOFieldOfView(maxFOV, 0.25f);
    }

    public void DOTilt(float wallrunTilt)
    {
        transform.DOLocalRotate(new Vector3(0, 0, wallrunTilt), 0.25f);
    }
}