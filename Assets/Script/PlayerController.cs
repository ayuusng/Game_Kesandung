using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private Animator animator;

    [Header("Lane Settings")]
    public float laneDistance = 1.5f;
    public float laneChangeSpeed = 10f;
    public int laneCount = 3;

    [Header("Movement Settings")]
    public float forwardSpeed = 10f;

    [Header("Swipe Settings")]
    public float swipeThreshold = 70f;

    private int currentLane = 1;
    private float targetX;

    private bool isRunning = false;
    private float startX;

    private Vector2 startTouchPosition;
    private Vector2 endTouchPosition;

    void Start()
    {
        animator = GetComponent<Animator>();

        startX = transform.position.x;

        currentLane = 1;
        targetX = startX;

        Invoke(nameof(StartRunning), 2f);
    }

    void Update()
    {
        if (!isRunning)
            return;

        MoveForward();
        MoveLane();
        HandleSwipe();
        JumpInput();
    }

    void StartRunning()
    {
        isRunning = true;

        animator.SetBool("IsRunning", true);

        animator.speed = 1.25f;
    }

    void MoveForward()
    {
        transform.Translate(
            Vector3.forward * forwardSpeed * Time.deltaTime,
            Space.World
        );
    }

    void MoveLane()
    {
        if (Keyboard.current != null)
        {
            if (Keyboard.current.leftArrowKey.wasPressedThisFrame)
                MoveLeft();

            if (Keyboard.current.rightArrowKey.wasPressedThisFrame)
                MoveRight();
        }

        targetX = startX + ((currentLane - 1) * laneDistance);

        Vector3 position = transform.position;

        position.x = Mathf.MoveTowards(
            position.x,
            targetX,
            laneChangeSpeed * Time.deltaTime * 10f
        );

        transform.position = position;
    }

    void MoveLeft()
    {
        currentLane = Mathf.Max(0, currentLane - 1);
    }

    void MoveRight()
    {
        currentLane = Mathf.Min(laneCount - 1, currentLane + 1);
    }

    void HandleSwipe()
    {
        if (Touchscreen.current == null)
            return;

        if (Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            startTouchPosition =
                Touchscreen.current.primaryTouch.position.ReadValue();
        }

        if (Touchscreen.current.primaryTouch.press.wasReleasedThisFrame)
        {
            endTouchPosition =
                Touchscreen.current.primaryTouch.position.ReadValue();

            DetectSwipe();
        }
    }

    void DetectSwipe()
    {
        float swipeX = endTouchPosition.x - startTouchPosition.x;

        if (Mathf.Abs(swipeX) < swipeThreshold)
            return;

        if (swipeX > 0)
            MoveRight();
        else
            MoveLeft();
    }

    void JumpInput()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.spaceKey.wasPressedThisFrame ||
            Keyboard.current.pageUpKey.wasPressedThisFrame)
        {
            animator.SetTrigger("Jump");
        }
    }
}