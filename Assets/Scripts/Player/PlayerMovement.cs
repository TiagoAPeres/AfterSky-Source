using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using TMPro;

public class PlayerMovement : MonoBehaviour
{
    public Climbing ClimbingScript;
    
    public Camera playerCam;
    [Header("Animation")]
    public Animator animator;
    private int xVelAnim;
    private int yVelAnim;
    private Vector3 moveDir;

    [Header("Movement")]
    private float moveSpeed;
    public float walkSpeed, sprintSpeed, climbSpeed, wallrunSpeed;
    public float groundDrag;
    public bool climbing, wallrunning;

    [Header("Jumping")]
    public float jumpForce;
    public float jumpCooldown;
    public float airMultiplier;
    bool readyToJump;

    [Header("Crouching")]
    public float crouchSpeed;
    public float crouchYScale;
    private float startYScale;

    [Header("Keybinds")]
    public KeyCode jumpKey = KeyCode.Space;
    public KeyCode sprintKey = KeyCode.LeftShift;
    public KeyCode crouchKey = KeyCode.LeftControl;

    [Header("Ground Check")]
    public float playerHeight;
    public LayerMask whatIsGround;
    public bool grounded;

    [Header("Slope Handling")]
    public float maxSlopeAngle;
    private RaycastHit slopeHit;
    private bool exitingSlope;

    [Header("Ledge Climbing")]
    public bool freeze;
    public bool unlimited;
    public bool restricted;

    [Header("Grappling")]
    public bool activeGrapple;
    private Vector3 velocitytoSet;
    private bool enableMovementOnNextTouch;

    public Transform orientation;

    float horizontalInput;
    float verticalInput;

    Vector3 moveDirection;

    Rigidbody rb;
    
    [HideInInspector] TextMeshProUGUI speedText;

    public MovementState state;

    public enum MovementState
    {
        freeze,
        restricted,
        unlimited,
        walking,
        sprinting,
        wallrunning,
        climbing,
        crouching,
        air
    }

    
    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;

        readyToJump = true;

        startYScale = transform.localScale.y;

        speedText = GameObject.FindObjectOfType<TextMeshProUGUI>();

        xVelAnim = Animator.StringToHash("xVelocity");
        yVelAnim = Animator.StringToHash("yVelocity");
    }

    private void Update()
    {
        grounded = Physics.Raycast(transform.position, Vector3.down, playerHeight * 0.5f + 0.2f, whatIsGround);

        MyInput();
        SpeedControl();
        StateHandler();

        if (grounded && !activeGrapple)
            rb.drag = groundDrag;
        else
            rb.drag = 0;

        moveDir = rb.velocity;
        moveDir = transform.InverseTransformDirection(moveDir);
        animator.SetFloat(xVelAnim, moveDir.x);
        animator.SetFloat(yVelAnim, moveDir.z);
    
    }

    private void FixedUpdate()
    {
        if (state != MovementState.restricted) MovePlayer();
    }
    private void StateHandler()
    {
        if(wallrunning)
        {
            state = MovementState.wallrunning;
            moveSpeed =wallrunSpeed;
        }
        if (restricted)
        {
            state = MovementState.restricted;
        }
        if (freeze)
        {
            state = MovementState.freeze;
            rb.velocity=Vector3.zero;
        }
        else if(unlimited)
        {
            state = MovementState.unlimited;
            moveSpeed = 3f;
            return;
        }
        else if(climbing){
            state= MovementState.climbing;
            moveSpeed = climbSpeed;
        }
        else if (Input.GetKey(crouchKey))
        {
            state = MovementState.crouching;
            moveSpeed = crouchSpeed;
        }
        else if(grounded && Input.GetKey(sprintKey))
        {
            state = MovementState.sprinting;
            moveSpeed = sprintSpeed;
        }
        else if (grounded)
        {
            state = MovementState.walking;
            moveSpeed = walkSpeed;
        }
        else
        {
            state = MovementState.air;
            moveSpeed = walkSpeed;
        }
    }

    private void MyInput()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");

        if(Input.GetKey(jumpKey) && readyToJump && grounded)
        {
            readyToJump = false;

            Jump();

            Invoke(nameof(ResetJump), jumpCooldown);
        }

        if (Input.GetKeyDown(crouchKey))
        {
            transform.localScale = new Vector3(transform.localScale.x, crouchYScale, transform.localScale.z);
            rb.AddForce(Vector3.down * 5f, ForceMode.Impulse);
        }

        if (Input.GetKeyUp(crouchKey))
        {
            transform.localScale = new Vector3(transform.localScale.x, startYScale, transform.localScale.z);
        }
    }

    private void MovePlayer()
    {
        if (restricted) return;
        if (activeGrapple) return;
        if(ClimbingScript.exitingWall) return;
        moveDirection = orientation.forward * verticalInput + orientation.right * horizontalInput;

        if (OnSlope() && !exitingSlope)
        {
            rb.AddForce(GetSlopeMoveDirection(moveDirection) * moveSpeed * 20f, ForceMode.Force);

            if (rb.velocity.y > 0) rb.AddForce(Vector3.down * 80f, ForceMode.Force);
      
        }
        else if(grounded)
        {
            rb.AddForce(moveDirection.normalized * moveSpeed * 10f, ForceMode.Force);
        }
        else if(!grounded)
        {
            rb.AddForce(moveDirection.normalized * moveSpeed * 10f * airMultiplier, ForceMode.Force);
        }

        rb.useGravity = !OnSlope();
    }

    private void SpeedControl()
    {

        if (activeGrapple) return;

        if (OnSlope() && !exitingSlope)
        {
            if (rb.velocity.magnitude > moveSpeed)
            {
                rb.velocity = rb.velocity.normalized * moveSpeed;

            }
        }
        else
        {
            Vector3 flatVel = new Vector3(rb.velocity.x, 0f, rb.velocity.z);
            if(flatVel.magnitude > moveSpeed)
            {
                Vector3 limitedVel = flatVel.normalized * moveSpeed;
                rb.velocity = new Vector3(limitedVel.x, rb.velocity.y, limitedVel.z);
                //animator.SetFloat(xVelAnim, rb.velocity.x);
                //animator.SetFloat(yVelAnim, rb.velocity.y);
            }
        }

    }

    private void Jump()
    {
        rb.velocity = new Vector3(rb.velocity.x, 0f, rb.velocity.z);

        rb.AddForce(transform.up * jumpForce, ForceMode.Impulse);

        exitingSlope = true;
    }
    private void ResetJump()
    {
        readyToJump = true;

        exitingSlope = false;
    }

    public void JumpToPosition(Vector3 TargetPosition,float trajectoryHeight)
    {

        activeGrapple = true;

        velocitytoSet = CalculateJumpVelocity(transform.position, TargetPosition, trajectoryHeight);
        Invoke(nameof(SetVelocity), 0.1f);
        Invoke(nameof(ResetRestrictions), 3f);
    }

    public bool OnSlope()
    {
        if(Physics.Raycast(transform.position, Vector3.down, out slopeHit, playerHeight * 0.5f + 0.3f))
        {
            float angle = Vector3.Angle(Vector3.up, slopeHit.normal);
            return angle < maxSlopeAngle && angle != 0;
        }

        return false;
    }

    
    private void SetVelocity()
    {
        enableMovementOnNextTouch = true;
        rb.velocity = velocitytoSet;
    }

    public void ResetRestrictions()
    {
        activeGrapple = false;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (enableMovementOnNextTouch)
        {
            enableMovementOnNextTouch = false;
            ResetRestrictions();

            GetComponent<Grappling>().StopGrapple();
        }
    }

    public Vector3 GetSlopeMoveDirection(Vector3 direction)
    {
        return Vector3.ProjectOnPlane(direction, slopeHit.normal).normalized;
    }

    public Vector3 CalculateJumpVelocity(Vector3 StartPoint, Vector3 endPoint, float trajectoryHeight)
    {
        float gravity = Physics.gravity.y;
        float displacmentY = endPoint.y - StartPoint.y;
        Vector3 displacementXY = new Vector3(endPoint.x - StartPoint.x, 0f, endPoint.z - StartPoint.z);

        Vector3 velocityY = Vector3.up * Mathf.Sqrt(-2 * gravity * trajectoryHeight);
        Vector3 VelocityXZ = displacementXY / (Mathf.Sqrt(-2 * trajectoryHeight / gravity) + Mathf.Sqrt(2 * (displacmentY - trajectoryHeight) / gravity));

        return velocityY + VelocityXZ;
    }


}