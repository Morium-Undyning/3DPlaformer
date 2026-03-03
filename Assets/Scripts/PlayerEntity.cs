using UnityEngine;
using static UnityEngine.InputSystem.LowLevel.InputStateHistory;

public class PlayerEntity : MonoBehaviour
{
    [SerializeField] private int HP;
    public int PublicHP;
    [SerializeField] private int MaxHP = 100;
    public int PublicMaxHP = 100;

    public float[] moving = new float[2];

    public float speed = 5f;
    [SerializeField] private float jumpForce = 8f;
    [SerializeField] private LayerMask groundLayer; 

    private Rigidbody rb;
    private bool isGrounded;
    public bool publicisGrounded;
    private Collider characterCollider;

    [SerializeField] private float mouseSensitivity = 100f;
    [SerializeField] private float movementSpeed = 5f;

    [SerializeField] private Transform cameraTransform;

    private float yRotation = 0f;
    private float xRotation = 0f;
    void Start()
    {
        HP = MaxHP;
        isGrounded =true;
        characterCollider = GetComponent<Collider>();
        rb = GetComponent<Rigidbody>();
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void CheckIfGrounded()
    {

        float distanceToGround = characterCollider.bounds.extents.y;
        Vector3 startPoint = transform.position;
        startPoint.y -= (distanceToGround * 0.9f);

        isGrounded = Physics.CheckSphere(transform.position - new Vector3(0, distanceToGround - 0.1f, 0), 0.1f, groundLayer);
    }

    void UpdateHP()
    {
        PublicHP = HP;
    }

    [SerializeField] private float range = 100f;
    [SerializeField] private Camera fpsCamera;

    void Rotations()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;


        yRotation += mouseX;
        transform.rotation = Quaternion.Euler(0f, yRotation, 0f);


        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);
        //cameraTransform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
    }
    void KeyFU()
    {
        Rotations();
        Moving();
    }

    void Moving() 
    {
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");

        moving[0] = horizontalInput;
        moving[1] = verticalInput;

        Vector3 localMovement = new Vector3(horizontalInput, 0, verticalInput);
        Vector3 globalMovement = transform.TransformDirection(localMovement);
        Vector3 finalVelocity;
        if (HP/MaxHP > 0.3f)
        {
            finalVelocity = new Vector3(globalMovement.x * speed, rb.linearVelocity.y, globalMovement.z * speed);

        }
        else
        {
            finalVelocity = new Vector3(globalMovement.x * speed*0.3f, rb.linearVelocity.y, globalMovement.z * speed);

        }

        rb.linearVelocity = finalVelocity;
    }
    private void Jump()
    {
        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
    }
    void Update()
    {
        UpdateHP();
        CheckIfGrounded();
        publicisGrounded = isGrounded;
        if (Input.GetButtonDown("Jump") && isGrounded&& HP/MaxHP > 0.3f)
        {
            Jump();
        }
    }

    private void FixedUpdate()
    {
        KeyFU();
    }
}
