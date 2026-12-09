using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Switch;

public class PlayerController : MonoBehaviour
{
    public Rigidbody2D playerRB;

    public float maxSpeed;

    public float accelerationTime;
    public float decelerationTime;
    private float acceleration;

    private float deceleration;

    public LayerMask groundLayer;
    public Transform check;


    public float terminalSpeed;

    public float coyoteTime = 0.3f;

    private float timer = 0f;

    public float groundCheckDistance;

    public float dashSpeed;
    public float dashDuration;
    private bool isDashing = false;
    private bool dashTriggered = false;
    private float timeDashing = 0f;

    //w1
    private float Timer = 0f;
    private int lastPressDirection = 0;

    public UnityEvent<VisualState> onVisualStateChange;




    Vector3 currentVelocity;

    public enum FacingDirection
    {
        left, right
    }

    public enum VisualState
    {
        idle, walk, jump
    }
    private VisualState currentVisualState = VisualState.idle;

    FacingDirection nowfd = FacingDirection.right;

    public float apexHeight;
    public float apexTime;

    int jumpCount = 0;
    public float secondJumpHeight;



    float gravity;
    float initialJumpVelocity;
    bool wasJumpTriggered = false;


    // Start is called before the first frame update
    void Start()
    {
        //move
        acceleration = maxSpeed / accelerationTime;
        deceleration = maxSpeed / decelerationTime;
        //jump
        gravity = -2 * apexHeight /(Mathf .Pow (apexTime,2));
        initialJumpVelocity = 2 * apexHeight / apexTime;
    }


    void FixedUpdate()
    {
        //The input from the player needs to be determined and then passed in the to the MovementUpdate which should
        //manage the actual movement of the character.
        Vector2 playerInput = new Vector2();
        if (Keyboard.current.rightArrowKey.isPressed)
        {
            playerInput.x += 1f;
        }
        if (Keyboard.current.leftArrowKey.isPressed)
        {
            playerInput.x -= 1f;
        }

        if (Keyboard.current.upArrowKey.wasPressedThisFrame)
        {

        }
        MovementUpdate(playerInput);
    }


    // Update is called once per frame
    void Update()
    {

        //palayer on ground
        if (IsGrounded() &&!wasJumpTriggered)
        {
            jumpCount = 0;
            timer = coyoteTime;
        }
        else{
            //in sky
            timer -= Time.deltaTime;
            if (timer <= 0f && jumpCount == 0)
            {
                jumpCount = 1;
            }
        }

        if (Keyboard.current.upArrowKey.wasPressedThisFrame && !wasJumpTriggered)
        {
            if (jumpCount < 2)
            {
                jumpCount += 1;
                wasJumpTriggered = true;
                timer = 0f;
            }
        }


        if (lastPressDirection != 0)
        {
            Timer += Time.deltaTime;
            if (Timer > 0.3f)
            {
                lastPressDirection = 0;
                Timer = 0f;
            }
        }
        //left dash
        if (!isDashing && Keyboard.current.leftArrowKey.wasPressedThisFrame)
        {
            if (lastPressDirection == -1)
            {
                nowfd = FacingDirection.left;
                dashTriggered = true;
                isDashing = true;
                timeDashing = 0f;
                lastPressDirection = 0;
                Timer = 0f;
            }
            else
            {
                lastPressDirection = -1;
                Timer = 0f;
            }
        }
        //right dash
        if (!isDashing && Keyboard.current.rightArrowKey.wasPressedThisFrame)
        {
            if (lastPressDirection == 1)
            {
                nowfd = FacingDirection.right;
                dashTriggered = true;
                isDashing = true;
                timeDashing = 0f;
                lastPressDirection = 0;
                Timer = 0f;
            }
            else
            {
                lastPressDirection = 1;
                Timer = 0f;
            }
        }

        StateUpdate();
    }





    private void StateUpdate()
    {
        bool isWalking = IsWalking();
        bool isGrounded = IsGrounded();

        switch (currentVisualState)
        {
            case VisualState.idle:
                //Do stuff because the character is idle

                if (isWalking) //
                {
                    currentVisualState = VisualState.walk;
                    onVisualStateChange.Invoke(currentVisualState);
                }
                if (!isGrounded)
                {
                    currentVisualState = VisualState.jump;
                    onVisualStateChange.Invoke(currentVisualState);
                }
                break;
            case VisualState.walk:
                if (!isWalking) //
                {
                    currentVisualState = VisualState.idle;
                    onVisualStateChange.Invoke(currentVisualState);
                }
                if (!isGrounded)
                {
                    currentVisualState = VisualState.jump;
                    onVisualStateChange.Invoke(currentVisualState);
                }
                break;
            case VisualState.jump:

                if (isGrounded)
                {
                    if (isWalking) //
                    {
                        currentVisualState = VisualState.walk;
                        onVisualStateChange.Invoke(currentVisualState);
                    }
                    else
                    {
                        currentVisualState = VisualState.idle;
                        onVisualStateChange.Invoke(currentVisualState);
                    }
                }

                break;
        }
    }

    private void MovementUpdate(Vector2 playerInput)
    {
        Vector2 currentVelocity = playerRB.linearVelocity;

        currentVelocity.y += gravity * Time.fixedDeltaTime;

        if (wasJumpTriggered)
        {
            if (jumpCount == 1)
            {
                currentVelocity.y = initialJumpVelocity;
            }
            else
            {
                currentVelocity.y = Mathf.Sqrt(-2f * gravity * secondJumpHeight);
            }
            timer = 0f;
            wasJumpTriggered = false;
        }


        if (currentVelocity.y < -terminalSpeed)
        {
            currentVelocity.y = -terminalSpeed;
        }

        //If is dashing
        if (isDashing)
        {
            //after dashing
            if (timeDashing >= dashDuration)
            {
                isDashing = false;
                timeDashing = 0f;
                dashTriggered = false;
                currentVelocity = WalkUpdate(playerInput, currentVelocity);
            }else{
                //dashing
                if (nowfd == FacingDirection.left)
                {
                    currentVelocity.x = -dashSpeed;
                }
                else
                {
                    currentVelocity.x = dashSpeed;
                }
                timeDashing += Time.deltaTime;
            }
        }
        else
        //not dashing
        {
            currentVelocity = WalkUpdate(playerInput, currentVelocity);
        }

        playerRB.linearVelocity = currentVelocity;
    }

    private Vector2 WalkUpdate(Vector2 playerInput, Vector2 currentVelocity)
    {
        

            if (playerInput.x != 0)
        {
            currentVelocity.x += playerInput.x * acceleration * Time.deltaTime;
        }
        else
        {
            //Player is not pressing keys, so we are decelerating
            float changeInXVelocity = Mathf.Sign(currentVelocity.x) * deceleration * Time.deltaTime;

            //If the change would make the velocity switch directions, then stop
            if (Mathf.Abs(changeInXVelocity) > Mathf.Abs(currentVelocity.x))
            {
                currentVelocity.x = 0f;
            }
            //Else, decelerate as normal
            else
            {
                currentVelocity.x -= changeInXVelocity;
            }
        }

        if (Mathf.Abs(currentVelocity.x) > maxSpeed)
        {
            currentVelocity.x = maxSpeed * Mathf.Sign(currentVelocity.x);

            //Mathf.Clamp(-maxSpeed, maxSpeed, );
        }

        return currentVelocity;
    }



    public bool IsWalking()
    {

        return playerRB.linearVelocity.x > 0.01f || playerRB.linearVelocity.x < -0.01f;
    }
    public bool IsGrounded()
    {
        RaycastHit2D c = Physics2D.Raycast(check.position, Vector2.down, 0.3f, groundLayer);
        if (c.collider != null)
        {
            return true;
        }

        return false;
    }

    IEnumerator CoyoteTimeUpdate()
    {
        yield return null;
    }

    public FacingDirection GetFacingDirection()
    {

        if (playerRB.linearVelocity.x > 0)
        {
            nowfd = FacingDirection.right;
        }
        else if (playerRB.linearVelocity.x < 0)
        {
            nowfd = FacingDirection.left;
        }

        return nowfd;
    }
}

