using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float startSpeed = 11f;
    [SerializeField] private float maxSpeed = 26f;
    [SerializeField] private float speedIncreaseRate = 0.25f;
    [SerializeField] private float laneDistance = 2.5f;
    [SerializeField] private float laneChangeSpeed = 13f;

    [Header("Jump & Slide")]
    [SerializeField] private float jumpForce = 12.5f;
    [SerializeField] private float gravity = -34f;
    [SerializeField] private float slideDuration = 0.72f;
    [SerializeField] private Transform visualRoot;
    [SerializeField] private PlayerAnimator playerAnimator;

    [Header("Touch Input")]
    [SerializeField] private float minSwipeDistance = 50f;

    private CharacterController controller;
    private int currentLane = 1; // 0 = Left, 1 = Center, 2 = Right
    private float currentSpeed;
    private float verticalVelocity;

    private bool isSliding;
    private float slideTimer;
    private float defaultHeight;
    private Vector3 defaultCenter;
    private Vector3 defaultVisualScale = Vector3.one;
    private Vector3 defaultVisualPos = Vector3.zero;

    private bool isSwiping;
    private Vector2 swipeStartPos;

    public float CurrentSpeed => currentSpeed;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        defaultHeight = controller.height;
        defaultCenter = controller.center;

        if (visualRoot != null)
        {
            defaultVisualScale = visualRoot.localScale;
            defaultVisualPos = visualRoot.localPosition;
        }

        currentSpeed = startSpeed;
        minSwipeDistance = PlayerPrefs.GetFloat("Metro_SwipeSensitivity", 50f);
    }

    public void SetSwipeSensitivity(float minDistance)
    {
        minSwipeDistance = Mathf.Clamp(minDistance, 25f, 95f);
    }

    private void Update()
    {
        bool isPlaying = GameManager.Instance != null && GameManager.Instance.IsPlaying && !GameManager.Instance.IsPaused;

        if (playerAnimator != null)
        {
            float speedRatio = Mathf.InverseLerp(startSpeed, maxSpeed, currentSpeed);
            bool hasShield = GameManager.Instance != null && GameManager.Instance.IsShieldActive;
            playerAnimator.UpdateAnimation(isPlaying, controller.isGrounded, isSliding, speedRatio, hasShield);
        }

        if (!isPlaying)
            return;

        HandleProgressiveSpeed();
        HandleKeyboardInput();
        HandleTouchInput();
        HandleSlideTimer();
        MovePlayer();
    }

    private void HandleProgressiveSpeed()
    {
        if (currentSpeed < maxSpeed)
        {
            currentSpeed = Mathf.Min(maxSpeed, currentSpeed + speedIncreaseRate * Time.deltaTime);
        }
    }

    private void HandleKeyboardInput()
    {
        Keyboard kb = Keyboard.current;
        if (kb == null) return;

        if (kb.aKey.wasPressedThisFrame || kb.leftArrowKey.wasPressedThisFrame)
            ChangeLane(-1);
        else if (kb.dKey.wasPressedThisFrame || kb.rightArrowKey.wasPressedThisFrame)
            ChangeLane(1);

        if (kb.wKey.wasPressedThisFrame || kb.upArrowKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame)
            TryJump();

        if (kb.sKey.wasPressedThisFrame || kb.downArrowKey.wasPressedThisFrame)
            TrySlide();
    }

    private void HandleTouchInput()
    {
        Touchscreen ts = Touchscreen.current;
        if (ts != null)
        {
            var touch = ts.primaryTouch;
            if (touch.press.wasPressedThisFrame)
            {
                isSwiping = true;
                swipeStartPos = touch.position.ReadValue();
            }
            else if (touch.press.isPressed && isSwiping)
            {
                Vector2 delta = touch.position.ReadValue() - swipeStartPos;
                if (delta.magnitude >= minSwipeDistance)
                {
                    ProcessSwipe(delta);
                    isSwiping = false;
                }
            }
            else if (touch.press.wasReleasedThisFrame)
            {
                isSwiping = false;
            }
        }
    }

    private void ProcessSwipe(Vector2 delta)
    {
        if (Mathf.Abs(delta.x) > Mathf.Abs(delta.y))
        {
            if (delta.x > 0) ChangeLane(1);
            else ChangeLane(-1);
        }
        else
        {
            if (delta.y > 0) TryJump();
            else TrySlide();
        }
    }

    private void ChangeLane(int direction)
    {
        currentLane = Mathf.Clamp(currentLane + direction, 0, 2);
    }

    private void TryJump()
    {
        if (!controller.isGrounded) return;

        if (isSliding)
            StopSlide();

        verticalVelocity = jumpForce;
        AudioManager.Instance?.PlayJump();
    }

    private void TrySlide()
    {
        if (!controller.isGrounded)
        {
            verticalVelocity = -22f;
        }

        if (!isSliding)
        {
            StartSlide();
            AudioManager.Instance?.PlaySlide();
        }
        else
        {
            slideTimer = slideDuration;
        }
    }

    private void StartSlide()
    {
        isSliding = true;
        slideTimer = slideDuration;

        controller.height = defaultHeight * 0.45f;
        controller.center = new Vector3(defaultCenter.x, controller.height * 0.5f, defaultCenter.z);

        if (visualRoot != null)
        {
            visualRoot.localScale = new Vector3(defaultVisualScale.x, defaultVisualScale.y * 0.5f, defaultVisualScale.z);
            visualRoot.localPosition = new Vector3(defaultVisualPos.x, defaultVisualPos.y * 0.5f, defaultVisualPos.z);
        }
    }

    private void StopSlide()
    {
        isSliding = false;
        controller.height = defaultHeight;
        controller.center = defaultCenter;

        if (visualRoot != null)
        {
            visualRoot.localScale = defaultVisualScale;
            visualRoot.localPosition = defaultVisualPos;
        }
    }

    private void HandleSlideTimer()
    {
        if (!isSliding) return;

        slideTimer -= Time.deltaTime;
        if (slideTimer <= 0f)
        {
            StopSlide();
        }
    }

    private void MovePlayer()
    {
        if (controller.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }
        else
        {
            verticalVelocity += gravity * Time.deltaTime;
        }

        float targetX = (currentLane - 1) * laneDistance;
        float deltaX = targetX - transform.position.x;
        float moveX = deltaX * laneChangeSpeed;

        Vector3 move = new Vector3(moveX, verticalVelocity, currentSpeed) * Time.deltaTime;
        controller.Move(move);
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.gameObject.CompareTag("Obstacle"))
        {
            HandleObstacleHit(hit.gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Coin"))
        {
            GameManager.Instance?.AddCoin();
            AudioManager.Instance?.PlayCoin();
            other.gameObject.SetActive(false);
        }
        else if (other.CompareTag("Obstacle"))
        {
            HandleObstacleHit(other.gameObject);
        }
        else
        {
            PowerUp pu = other.GetComponent<PowerUp>();
            if (pu != null)
            {
                GameManager.Instance?.ActivatePowerUp(pu.Type);
                AudioManager.Instance?.PlayPowerUp();
                other.gameObject.SetActive(false);
            }
        }
    }

    private void HandleObstacleHit(GameObject obstacle)
    {
        if (GameManager.Instance == null || !GameManager.Instance.IsPlaying)
            return;

        if (GameManager.Instance.TryConsumeShield())
        {
            AudioManager.Instance?.PlayCrash();
            obstacle.SetActive(false);
            return;
        }

        AudioManager.Instance?.PlayCrash();
        GameManager.Instance.TriggerGameOver();
    }
}
