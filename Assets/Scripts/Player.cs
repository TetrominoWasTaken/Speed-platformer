using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Controller2D))]
public class Player : MonoBehaviour
{
    public float maxJumpHeight = 4;
    public float minJumpHeight = 1;
    public float timeToJumpApex = .4f;
    public float accelerationTimeAirborne = .2f;
    public float accelerationTimeGrounded = .1f;
    public float accelerationBaseGround = .1f;
    public float accelerationRunGround = 1.0f;
    public float moveSpeed = 6;
    public float baseSpeed;
    public float runSpeed;

    public Vector2 wallJumpClimb;
    public Vector2 wallJumpOff;
    public Vector2 wallLeap;

    public float wallslideSpeedMax = 3f;
    public float wallStickTime = 0.25f;
    float timeToWallUnstick;

    Vector2 input;

    float gravity;
    float maxJumpVelocity;
    float minJumpVelocity;
    Vector3 velocity;
    float velocityXSmoothing;

    Controller2D controller;

    [Header("input")]
    public InputActionProperty moveAction;
    public InputActionProperty jumpAction;
    public InputActionProperty runAction;

    void Start()
    {
        controller = GetComponent<Controller2D>();

        gravity = -(2 * maxJumpHeight) / Mathf.Pow(timeToJumpApex, 2);
        maxJumpVelocity = Mathf.Abs(gravity) * timeToJumpApex;
        minJumpVelocity = Mathf.Sqrt(2 * Mathf.Abs(gravity) * minJumpHeight);
    }

    private void Update()
    {
        input = moveAction.action.ReadValue<Vector2>();

        if (runAction.action.IsPressed())
        {
            moveSpeed = runSpeed;
        }
        if (runAction.action.WasReleasedThisFrame())
        {
            moveSpeed = baseSpeed;
        }

        if (velocity.y >= accelerationBaseGround)
        {
            accelerationTimeGrounded = accelerationRunGround;
        } else
        {
            accelerationTimeGrounded = accelerationBaseGround;
        }

        int wallDirX = (controller.collisionInfo.left) ? -1 : 1;

        float targetVelocityX = input.x * moveSpeed;
        velocity.x = Mathf.SmoothDamp(velocity.x, targetVelocityX, ref velocityXSmoothing, (controller.collisionInfo.below) ? accelerationTimeGrounded : accelerationTimeAirborne);

        bool wallSliding = false;

        if ((controller.collisionInfo.left || controller.collisionInfo.right) && !controller.collisionInfo.below && velocity.y < 0)
        {
            wallSliding = true;

            if (velocity.y < wallslideSpeedMax)
            {
                velocity.y = -wallslideSpeedMax;
            }

            if (timeToWallUnstick > 0)
            {
                velocityXSmoothing = 0;
                velocity.x = 0;

                if (input.x != wallDirX && input.x != 0)
                {
                    timeToWallUnstick -= Time.deltaTime;
                }
                else
                {
                    timeToWallUnstick = wallStickTime;
                }
            }
            else {
                timeToWallUnstick = wallStickTime;
            }
        }

        if (jumpAction.action.WasPressedThisFrame())
        {
            if (wallSliding)
            {
                if (wallDirX == input.x)
                {
                    velocity.x = -wallDirX * wallJumpClimb.x;
                    velocity.y = wallJumpClimb.y;
                }
                else if (input.x == 0)
                {
                    velocity.x = -wallDirX * wallJumpOff.x;
                    velocity.y = wallJumpOff.y;
                }
                else
                {
                    velocity.x = -wallDirX * wallLeap.x;
                    velocity.y = wallLeap.y;
                }
            }
            if (controller.collisionInfo.below)
            {
                velocity.y = maxJumpVelocity;
            }
        }
        if (jumpAction.action.WasReleasedThisFrame())
        {
            if (velocity.y > minJumpVelocity)
            {
                velocity.y = minJumpVelocity;
            }
        }

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime, input);

        if (controller.collisionInfo.above || controller.collisionInfo.below)
        {
            velocity.y = 0;
        }
    }
}
