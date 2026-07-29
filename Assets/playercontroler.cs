using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class playercontroler : MonoBehaviour
{
    public float moveSpeed = 7f;
    public float sprintSpeed = 14f;
    public float rotationSpeed = 6f;
    public float jumpHeight = 2f;
    public float gravity = -5f;

    private CharacterController controller;
    private float verticalVelocity;
    public InputActionReference jumpAction;
    public InputActionReference moveAction;
    public InputActionReference sprintAction;

    private Transform cameraTransform;

    void Start()
    {
        controller = GetComponent<CharacterController>();  

        cameraTransform = GameObject.FindWithTag("MainCamera").transform;      
    }

    // Update is called once per frame
    void Update()
    {
        Move();
        ApplyGravity();
    }

    void Move()
    {
        Vector2 moveinput = moveAction.action.ReadValue<Vector2>();

        Vector3 input = new Vector3(moveinput.x, 0, moveinput.y);

        if(input.magnitude > 1f)
        {
            input.Normalize();
        }

        Vector3 cameraForward = cameraTransform.forward;
        Vector3 cameraRight = cameraTransform.right;

        cameraForward.y = 0;
        cameraRight.y = 0;

        cameraForward.Normalize();
        cameraRight.Normalize();
        
        Vector3 moveDirection = cameraForward * input.z +
            cameraRight * input.x;

        if (moveDirection.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }

        float speed; 
        if (sprintAction.action.IsInProgress())
        {
            speed = sprintSpeed;
        }
        else
        {
            speed = moveSpeed;
        }

        Vector3 movement = moveDirection * moveSpeed;

        movement.y = verticalVelocity;

        controller.Move(movement * Time.deltaTime);
    }

    void ApplyGravity()
    {
        if(controller.isGrounded && verticalVelocity < 0)
        {
            verticalVelocity = -2f;
        }

        verticalVelocity += gravity * Time.deltaTime;
    }

    void OnEnable()
    {
        jumpAction.action.started += Jump;
    }

    void OnDisable()
    {
        jumpAction.action.started -= Jump;
    }

    void Jump(InputAction.CallbackContext obj)
    {
        if (controller.isGrounded)
        {
            verticalVelocity = Mathf.Sqrt(jumpHeight * -5f  * gravity);
        }
    }

    public void Bounce (float b)
    {
        verticalVelocity = b;
    }

    public void DebugMessage(string message)
    {
        Debug.Log(message);
    }
}
