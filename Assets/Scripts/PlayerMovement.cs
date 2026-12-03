using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;

    [Header("Mouse Inertia")]
    public float accelerationTime = 0.15f;
    public float decelerationTime = 0.25f;

    private Rigidbody2D rb;
    private Vector2 movement;
    private Vector2 currentVelocity;
    private Vector2 smoothVelocity;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        int controlMode = PlayerPrefs.GetInt("ControlMode", 0);
        if(Time.timeScale == 0f)
        {
            movement = Vector2.zero;
            currentVelocity = Vector2.zero;
            rb.linearVelocity = Vector2.zero;
            SetCursorVisible(true);
            return;
        }

        if (controlMode == 0) {
            SetCursorVisible(true);
            movement.x = Input.GetAxisRaw("Horizontal");
            movement.y = Input.GetAxisRaw("Vertical");
            movement = movement.normalized;
        }
        else
        {
            SetCursorVisible(false);
            float sensitivity = PlayerPrefs.GetFloat("MouseSensitivity", 5f);
            float mouseX = Input.GetAxisRaw("Mouse X");
            float mouseY = Input.GetAxisRaw("Mouse Y");
            movement = new Vector2(mouseX, mouseY) * sensitivity;
        }
    }

    private void FixedUpdate()
    {
        int controlMode = PlayerPrefs.GetInt("ControlMode", 0);
        if(Time.timeScale == 0f)
        {
            return;
        }

        if(controlMode == 0)
        {
            currentVelocity = movement * moveSpeed;
            rb.linearVelocity = currentVelocity;
        }
        else
        {
            float sensitivity = PlayerPrefs.GetFloat("MouseSensitivity", 5f);
            float sensitivityMultiplier = sensitivity / 5f;
            Vector2 targetVelocity = movement * moveSpeed * sensitivityMultiplier;
            targetVelocity = Vector2.ClampMagnitude(targetVelocity, moveSpeed * sensitivityMultiplier);
            float smoothTime = movement == Vector2.zero ? decelerationTime : accelerationTime;
            currentVelocity = Vector2.SmoothDamp(currentVelocity, targetVelocity, ref smoothVelocity, smoothTime);
            rb.linearVelocity = currentVelocity;
        }
    }

    private void SetCursorVisible(bool visible)
    {
        Cursor.visible = visible;
        if(visible)
        {
            Cursor.lockState = CursorLockMode.None;
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
        }
    }

    private void OnDisable()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }
}