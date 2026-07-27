using UnityEngine;
using UnityEngine.InputSystem;
public class FPController : MonoBehaviour
{
    // Adds a heading called "Movement Settings" in the Unity Inspector.
    [Header("Movement Settings")]

    // Controls how quickly the player moves.
    public float moveSpeed = 5f;

    // Controls the downward force applied to the player.
    // The value is negative because gravity pulls the player down.
    public float gravity = -9.81f;


    // Adds a heading called "Look Settings" in the Unity Inspector.
    [Header("Look Settings")]

    // Stores a reference to the player's camera Transform.
    public Transform cameraTransform;

    // Controls how sensitive the camera movement is.
    public float lookSensitivity = 2f;

    // Limits how far the player can look up or down.
    public float verticalLookLimit = 90f;


    // Stores a reference to the CharacterController component.
    private CharacterController controller;

    // Stores the player's movement input.
    // The x value represents left and right movement.
    // The y value represents forward and backward movement.
    private Vector2 moveInput;

    // Stores the player's look input.
    // The x value represents horizontal looking.
    // The y value represents vertical looking.
    private Vector2 lookInput;

    // Stores the player's current vertical movement, including gravity.
    private Vector3 velocity;

    // Stores the camera's current up-and-down rotation.
    private float verticalRotation = 0f;


    // Awake runs once when the GameObject is first loaded.
    private void Awake()
    {
        // Finds the CharacterController component attached to this GameObject
        // and stores it in the controller variable.
        controller = GetComponent<CharacterController>();

        // Locks the mouse cursor to the centre of the game window.
        Cursor.lockState = CursorLockMode.Locked;

        // Hides the mouse cursor while the game is running.
        Cursor.visible = false;
    }


    // Update runs once every frame.
    private void Update()
    {
        // Calls the method responsible for moving the player.
        HandleMovement();

        // Calls the method responsible for rotating the player and camera.
        HandleLook();
    }


    // This method is called by the Input System when movement input changes.
    public void OnMove(InputAction.CallbackContext context)
    {
        // Reads the movement input as a Vector2.
        // For example, WASD or the left analogue stick.
        moveInput = context.ReadValue<Vector2>();
    }


    // This method is called by the Input System when look input changes.
    public void OnLook(InputAction.CallbackContext context)
    {
        // Reads the look input as a Vector2.
        // For example, mouse movement or the right analogue stick.
        lookInput = context.ReadValue<Vector2>();
    }


    // Handles the player's movement and gravity.
    public void HandleMovement()
    {
        // Creates a movement direction using the player's local directions.
        // moveInput.x controls movement to the left and right.
        // moveInput.y controls movement forwards and backwards.
        Vector3 move =
            transform.right * moveInput.x +
            transform.forward * moveInput.y;

        // Moves the CharacterController in the chosen direction.
        // moveSpeed controls the movement speed.
        // Time.deltaTime keeps movement consistent across different frame rates.
        controller.Move(move * moveSpeed * Time.deltaTime);

        // Checks whether the player is standing on the ground
        // and whether their vertical velocity is currently downward.
        if (controller.isGrounded && velocity.y < 0)
        {
            // Applies a small downward force to keep the player
            // connected to the ground.
            velocity.y = -2f;

            // Adds gravity to the player's vertical velocity.
            velocity.y += gravity * Time.deltaTime;

            // Moves the player vertically using the velocity value.
            controller.Move(velocity * Time.deltaTime);
        }
    }


    // Handles the player's camera and body rotation.
    public void HandleLook()
    {
        // Calculates horizontal camera movement using the look input
        // and the selected sensitivity.
        float mouseX = lookInput.x * lookSensitivity;

        // Calculates vertical camera movement using the look input
        // and the selected sensitivity.
        float mouseY = lookInput.y * lookSensitivity;

        // Subtracts the vertical mouse movement from the camera rotation.
        // Subtraction makes moving the mouse upwards look upwards.
        verticalRotation -= mouseY;

        // Limits the vertical camera rotation so that the player
        // cannot rotate the camera completely over their head.
        verticalRotation = Mathf.Clamp(
            verticalRotation,
            -verticalLookLimit,
            verticalLookLimit
        );

        // Rotates only the camera up and down.
        cameraTransform.localRotation =
            Quaternion.Euler(verticalRotation, 0f, 0f);

        // Rotates the entire player GameObject left and right.
        transform.Rotate(Vector3.up * mouseX);
    }
}