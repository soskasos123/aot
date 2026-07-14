using UnityEngine;

public class ODMController : MonoBehaviour
{
    public float moveSpeed = 20f;
    public float rotationSpeed = 5f;
    public float hookDistance = 50f;
    public float swingForce = 100f;
    
    private Rigidbody rb;
    private bool isSwinging = false;
    private Vector3 hookPoint;
    private LineRenderer lineRenderer;
    private float horizontalInput;
    private float verticalInput;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        lineRenderer = GetComponent<LineRenderer>();
    }

    void Update()
    {
        horizontalInput = Input.GetAxis("Horizontal");
        verticalInput = Input.GetAxis("Vertical");
        
        if (Input.GetMouseButtonDown(0))
        {
            HandleHook();
        }
        
        if (Input.GetMouseButtonUp(0))
        {
            isSwinging = false;
        }
    }

    void FixedUpdate()
    {
        if (isSwinging)
        {
            ApplySwingForce();
            DrawWire();
        }
        else
        {
            MovePlayer();
        }
    }

    void HandleHook()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        
        if (Physics.Raycast(ray, out RaycastHit hit, hookDistance))
        {
            hookPoint = hit.point;
            isSwinging = true;
        }
    }

    void ApplySwingForce()
    {
        Vector3 direction = (hookPoint - transform.position).normalized;
        rb.velocity = direction * moveSpeed;
        
        Vector3 toHook = (hookPoint - transform.position).normalized;
        rb.AddForce(toHook * swingForce, ForceMode.Acceleration);
    }

    void MovePlayer()
    {
        Vector3 movement = new Vector3(horizontalInput, 0, verticalInput) * moveSpeed * Time.fixedDeltaTime;
        rb.velocity = movement;
    }

    void DrawWire()
    {
        lineRenderer.SetPosition(0, transform.position);
        lineRenderer.SetPosition(1, hookPoint);
    }
}
