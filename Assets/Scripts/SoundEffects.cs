using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using static PlayerMovement;

public class SoundEffects : MonoBehaviour
{
    public AudioSource walkSound, runSound, jumpSound;
    public PlayerMovement pm;


    void Start()
    {
        
    }


    void Update()
    {
        if (pm.grounded == false)NoSound();

        if (Input.GetKey(KeyCode.Space))
        {
            if (jumpSound.isPlaying == false)
            {
                jumpSound.Play();

            }
        }

        else if (pm.state == MovementState.sprinting && (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.D)))
        {
            if (runSound.isPlaying == false)
            {
                runSound.Play();
                runSound.loop = true;
                walkSound.loop = false;
                walkSound.Stop();
            }
        }
        else if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.D))
        {
            if (walkSound.isPlaying == false)
            {
                walkSound.Play();
                walkSound.loop = true;
                runSound.Stop();
                runSound.loop = false;
            }
        }
        else if (Input.GetKeyUp(KeyCode.A) || Input.GetKeyUp(KeyCode.W) || Input.GetKeyUp(KeyCode.S) || Input.GetKeyUp(KeyCode.D))
        {
            NoSound();
        }

    }
    private void NoSound()
    {
        runSound.loop = false;
        walkSound.loop = false;
        walkSound.Stop();
        runSound.Stop();
    } 
}



