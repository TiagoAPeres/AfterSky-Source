using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Climbing : MonoBehaviour
{
    public Transform orientation;
    public Rigidbody rb;
    public PlayerMovement pm;
    public LedgeGrabbing lg;
    public LayerMask whatIsWall;

    [Header ("Animation")]
    public Animator animator;
    private int animClimb;

    [Header("Climb")]
    public float climbSpeed;
    public float maxClimbTime;
    public float climbJumpUpForce;
    public float climbJumpBackForce;
    private float climbTimer;
    public Slider slider;
    private bool climbing;
    public KeyCode jumpKey = KeyCode.Space;
    public int climbJumps;
    private int climbJumpsLeft;

    [Header("Wall Detection")]
    public float detectionLength;
    public float sphereCastRadius; 
    public float maxWallLookAngle; 
    public float minWallNormalAngleChange;
    private float wallLookAngle;
    private RaycastHit frontWallHit;
    private bool wallFront;
    private Transform lastWall;
    private Vector3 lastWallNormal;

    [Header("Vault")]
    public float vaultDetectionLength; 
    public float vaultClimbSpeed; 
    public float vaultJumpForwardForce; 
    public float vaultJumpUpForce; 
    public float vaultCooldown;
    public bool topReached;

    bool midCheck, feetCheck;

    [Header("Exit")]
    public bool exitingWall;
    public float exitWallTime;
    private float exitWallTimer;

    private void Start(){
        lg= GetComponent<LedgeGrabbing>();
        animClimb = Animator.StringToHash("isClimbing");

    }

    private void Update()
    {
        WallCheck();
        StateMachine();

        if (climbing && !exitingWall) ClimbingMovement();

        slider.value = 0.7f - climbTimer;
        animator.SetBool(animClimb, climbing);

    }

    private void StateMachine()
    {
        if(lg.holding){
            if (climbing) StopClimbing();
        }
        else if (wallFront && Input.GetKey(KeyCode.W) && wallLookAngle < maxWallLookAngle && !exitingWall)
        {
            if (!climbing && climbTimer > 0) StartClimbing();
            if (climbTimer > 0) climbTimer -= Time.deltaTime;
            if (climbTimer < 0) StopClimbing();
        }
        else if (topReached && Input.GetKey(KeyCode.W))
        {
            if (!climbing && climbTimer > 0) StartClimbing();
        }
        else if (exitingWall)
        {
            if (climbing) StopClimbing();

            if (exitWallTimer > 0) exitWallTimer -= Time.deltaTime;
            if (exitWallTimer < 0) exitingWall = false;
        }
        else
        {
            if (climbing) StopClimbing();
        }

        if (wallFront && Input.GetKeyDown(jumpKey) && climbJumpsLeft > 0) ClimbJump();
    }

    private void WallCheck()
    {
        wallFront = Physics.SphereCast(transform.position, sphereCastRadius, orientation.forward, out frontWallHit, detectionLength, whatIsWall);
        wallLookAngle = Vector3.Angle(orientation.forward, -frontWallHit.normal);

        bool newWall = frontWallHit.transform != lastWall || Mathf.Abs(Vector3.Angle(lastWallNormal, frontWallHit.normal)) > minWallNormalAngleChange;

        if ((wallFront && newWall) || pm.grounded)
        {
            climbTimer = maxClimbTime;
            climbJumpsLeft = climbJumps;
        }

        Top();
    }

    private void Top()
    {
        midCheck = Physics.Raycast(transform.position, orientation.forward, vaultDetectionLength, whatIsWall);
        feetCheck = Physics.Raycast(transform.position + new Vector3(0, -0.95f, 0), orientation.forward, vaultDetectionLength, whatIsWall);

        topReached = feetCheck && !midCheck;
    }

    private void StartClimbing()
    {
        climbing = true;
        pm.climbing = true;

        lastWall = frontWallHit.transform;
        lastWallNormal = frontWallHit.normal;

    }

    private void ClimbingMovement()
    {
        rb.velocity = new Vector3(rb.velocity.x, climbSpeed, rb.velocity.z);

        if (topReached)
        {
            rb.velocity = new Vector3(rb.velocity.x, climbSpeed, rb.velocity.z);

            Vector3 forceToAdd = orientation.forward * vaultJumpForwardForce + orientation.up * vaultJumpUpForce;

            rb.AddForce(forceToAdd, ForceMode.Impulse);
        }

    }

    private void StopClimbing()
    {
        climbing = false;
        pm.climbing = false;

    }

    private void ClimbJump()
    {
        if(lg.holding || lg.exitingLedge) return;

        exitingWall = true;
        exitWallTimer = exitWallTime;

        Vector3 forceToApply = transform.up * climbJumpUpForce + frontWallHit.normal * climbJumpBackForce;

        rb.velocity = new Vector3(rb.velocity.x, 0f, rb.velocity.z);
        rb.AddForce(forceToApply, ForceMode.Impulse);

        climbJumpsLeft--;
    }
}
