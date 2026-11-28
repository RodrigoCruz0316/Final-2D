using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private GameObject _kickLeft;
    [SerializeField] private GameObject _kickRight;
    [SerializeField] private GameController _gameController;
    // Add member variables to store references to this GameObject's 
    //      Rigidbody, Animator, and SpriteRenderer.
    [SerializeField] private float _speed;
    [SerializeField] private float _jump;
    
    private Rigidbody2D _rigidbody;
    private Animator _animator;
    private SpriteRenderer _spriteRenderer;
    private bool _facingLeft;
    private bool _isGrounded;

    // ------------------------------------------------------------------------
    // Add a built-in UNITY METHOD that runs EVERY FRAME.
        // Detect input to move player left/right, jump, and kick
        // Change character facing with SpriteRenderer.flipX value
        // Set animation parameters 
       private void Start()
       {
        _rigidbody = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
       }

       private void Update()
       {
        float moveInput = Input.GetAxis("Horizontal");
        _rigidbody.linearVelocity = new Vector2(moveInput * _speed, _rigidbody.linearVelocity.y);

        if (moveInput < 0)
        {
            _facingLeft = true;
            _spriteRenderer.flipX = true;
        }
        else if (moveInput > 0)
        {
            _facingLeft = false;
            _spriteRenderer.flipX = false;
        }
        if ((Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow)) && _isGrounded)
        {
            _rigidbody.AddForce(Vector2.up * _jump, ForceMode2D.Impulse);
            _isGrounded = false;
        }

        if(Input.GetKeyDown(KeyCode.Space))
        {
            Kick();
        }
        _animator.SetBool("isWalking", moveInput != 0);
        _animator.SetBool("isGrounded", _isGrounded);

       }
       
    // ------------------------------------------------------------------------
    private void Kick()
    {
        // Set animation parameter.
       _animator.SetTrigger("kick");
        // Either activate left or right kick based on character facing
        if (_facingLeft)
        {
            _kickLeft.SetActive(true);
        }
        {
            
            _kickRight.SetActive(true);
        }
    }

    // ------------------------------------------------------------------------
    // Use a built-in Unity method to detect COLLISION.
    // Use this to avoid allowing the Player to double jump- they should
    //      collide with an object with the Ground tag before being able to
    //      jump again.
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            _isGrounded = true;
        }
    }
}
