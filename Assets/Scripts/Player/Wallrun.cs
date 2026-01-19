using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Wallrun : MonoBehaviour
{
    public LayerMask whatIsWall;
    public LayerMask whatIsGround;
    public float wallrunForce;
    public float wallrunJumpSideForce;
    public float wallrunJumpUpForce;

    private float verticalInput;
    public KeyCode jump = KeyCode.Space;

    [Header("Wall Detection")]
    public float wallCheckDistance;
    public float minJumpHeight;
    private RaycastHit leftWallHit, rightWallHit;
    private bool wallLeft, wallRight;

    [Header("Player")]
    public Transform orientation;
    public PlayerCam playerCam;
    private PlayerMovement pm;
    private Rigidbody rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        pm = GetComponent<PlayerMovement>();
    }

    private void Update()
    {
        CheckForWall();
        StateMachine();
    }

    private void FixedUpdate()
    {
        if (pm.wallrunning) WallRunningMovement();
    }

    private void CheckForWall()
    {
        wallRight = Physics.Raycast(transform.position, orientation.right, out rightWallHit, wallCheckDistance, whatIsWall);
        wallLeft = Physics.Raycast(transform.position, -orientation.right, out leftWallHit, wallCheckDistance, whatIsWall);
    }

    private bool AboveGround()
    {
        return !Physics.Raycast(transform.position, Vector3.down, minJumpHeight, whatIsGround);
    }

    private void StateMachine()
    {
        verticalInput = Input.GetAxisRaw("Vertical");

        if ((wallLeft || wallRight) && verticalInput > 0 && AboveGround())
        {
            if (!pm.wallrunning)StartWallRun();

            if (Input.GetKeyDown(jump))WallrunJump();
        }
        else
        {
            if (pm.wallrunning)StopWallRun();
        }
    }

    private void StopWallRun()
    {
        pm.wallrunning = false;

        playerCam.DOFOV(80f);
        playerCam.DOTilt(0f);
    }

    private void StartWallRun()
    {
        pm.wallrunning = true;

        playerCam.DOFOV(90f);

        if (wallLeft) playerCam.DOTilt(-5f);
        if (wallRight) playerCam.DOTilt(5f);
    }

    private void WallRunningMovement()
    {
        rb.useGravity = false;
        rb.velocity = new Vector3(rb.velocity.x, 0f, rb.velocity.z);

        Vector3 wallNormal = wallRight ? rightWallHit.normal : leftWallHit.normal;

        Vector3 wallForward = Vector3.Cross(wallNormal, transform.up);

        if ((orientation.forward - wallForward).magnitude > (orientation.forward - -wallForward).magnitude) wallForward = -wallForward;

        rb.AddForce(wallForward * wallrunForce, ForceMode.Force);
    }
    private void WallrunJump()
    {
        Vector3 wallNormal = wallRight ? rightWallHit.normal : leftWallHit.normal;

        Vector3 wallrunJumping = transform.up * wallrunJumpUpForce + wallNormal * wallrunJumpSideForce;

        rb.velocity = new Vector3(rb.velocity.x, 0f, rb.velocity.z);
        rb.AddForce(wallrunJumping, ForceMode.Impulse);
    }
}