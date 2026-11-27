using UnityEngine;


public class PlayerMANAGER : MonoBehaviour
{
    [SerializeField] private float moveSpeed;
    [SerializeField] private float jumpForce;
 
   private Renderer _renderer;
   private Rigidbody _rb;
   private bool _isGrounded;
   private bool _isCrouching;
   private Animator _mainAnim;

   private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _renderer = GetComponent<Renderer>();
        _mainAnim = GetComponent<Animator>();

    }

     private void Update()
    {
          Movement();
          Jump();
          Crouch();
          Debug.Log(_rb.linearVelocity.magnitude);

          _mainAnim.SetFloat("speed", _rb.linearVelocity.magnitude);
          _mainAnim.SetBool("isJumping", !_isGrounded);
          _mainAnim.SetBool("isGrounded", _isGrounded);
          _mainAnim.SetBool("isCrouching", _isCrouching);
    }

private void Movement()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move = new  Vector3(x, 0, z) * moveSpeed;
        Vector3 newVelocity = new Vector3(move.x, _rb.linearVelocity.y, move.z);
        _rb.linearVelocity = newVelocity;

    }

private void Crouch()
    {
        if (Input.GetKey(KeyCode.LeftControl))
        {
            _isCrouching = true;

        }
        else
        {
            _isCrouching = false;
        }
    }
private void Jump()
    {
        if (Input.GetKeyDown(KeyCode.Space) && _isGrounded)
        {
            _rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }

    }

private void OnCollisionStay(Collision collision)
    {
        _isGrounded = true;
    }

private void OnCollisionExit(Collision collision)
    {
        _isGrounded = false;
    }
}
