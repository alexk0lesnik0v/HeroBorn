using UnityEngine;

public class PlayerBehavior : MonoBehaviour
{

    // 1
    public float moveSpeed = 10f;
    public float rotateSpeed = 75f;

    public float jumpVelocity = 5f;

    public float distanceToGround = 0.1f;

    public LayerMask groundLayer;

    public GameObject bullet;
    public float bulletSpeed = 100f;

    public enum RotationAxes
    {
        XandY,
        X,
        Y
    }

    public RotationAxes _axes = RotationAxes.XandY;
    public float _rotationSpeedHor = 75f;
    public float _rotationSpeedVer = 75f;

    public float maxVert = 45.0f;
    public float minVert = -45.0f;

    private float _rotationX = 0;

    // 2
    private float vInput;
    private float hInput;


    private Rigidbody _rb;

    private CapsuleCollider _col;

    private GameBehavior _gameManager;

    public delegate void JumpingEvent();

    public event JumpingEvent playerJump;

    private void Start()
    {
        _rb = GetComponent<Rigidbody>();

        if (_rb != null)
           _rb.freezeRotation = true;
       

        _col = GetComponent<CapsuleCollider>();
        _gameManager = GameObject.Find("GameManager").GetComponent<GameBehavior>();

        
    }


    void Update()
    {

        if (IsGrounded() && Input.GetKeyDown(KeyCode.Space))
        {
            _rb.AddForce(Vector3.up * jumpVelocity, ForceMode.Impulse);

            playerJump();
        }


        /*if (Input.GetKeyDown(KeyCode.Space))
        {
            _rb.AddForce(Vector3.up * jumpVelocity, ForceMode.Impulse);
        }
        */
        // 3
        //vInput = Input.GetAxis("Vertical") * moveSpeed;

        float deltaX = Input.GetAxis("Horizontal") * moveSpeed * Time.deltaTime;
        float deltaZ = Input.GetAxis("Vertical") * moveSpeed * Time.deltaTime;
        transform.Translate(deltaX, 0, deltaZ);
        

        // 4 Вместо этого сделаем вращение с помощью мыши
        //hInput = Input.GetAxis("Horizontal") * rotateSpeed;

        if (_axes == RotationAxes.XandY)
        {
            _rotationX -= Input.GetAxis("Mouse Y") * _rotationSpeedVer;
            _rotationX = Mathf.Clamp(_rotationX, minVert, maxVert);

            float delta = Input.GetAxis("Mouse X") * _rotationSpeedHor;
            float _rotationY = transform.localEulerAngles.y + delta;

            transform.localEulerAngles = new Vector3(_rotationX, _rotationY, 0);
        }
        else if(_axes == RotationAxes.X)
        {
            transform.Rotate(0, Input.GetAxis("Mouse X") * _rotationSpeedHor, 0);
        }
        else if( _axes == RotationAxes.Y)
        {
            _rotationX -= Input.GetAxis("Mouse Y") * _rotationSpeedVer;
            _rotationX = Mathf.Clamp(_rotationX, minVert, maxVert);

            float _rotationY = transform.localEulerAngles.y;

            transform.localEulerAngles = new Vector3(_rotationX, _rotationY, 0);
        }


        /*// 5
        this.transform.Translate(Vector3.forward * vInput *  Time.deltaTime);

        // 6
        this.transform.Rotate(Vector3.up * hInput * Time.deltaTime);
        */

        if (Input.GetMouseButtonDown(0))
        {        
            GameObject newBullet = Instantiate(bullet, 
                this.transform.position + new Vector3(1, 0, 0),
                this.transform.rotation) as GameObject;

            Rigidbody bulletRB = newBullet.GetComponent<Rigidbody>();

            bulletRB.linearVelocity = this.transform.forward * bulletSpeed;

          
        }

    }

    private void FixedUpdate()
    {
        /*if (Input.GetKeyDown(KeyCode.Space))
        { 
        _rb.AddForce(Vector3.up * jumpVelocity, ForceMode.Impulse);
        }
        */
        Vector3 rotation = Vector3.up * hInput;

        Quaternion angleRot = Quaternion.Euler(rotation * Time.fixedDeltaTime);

        _rb.MovePosition(this.transform.position + this.transform.forward * vInput * Time.fixedDeltaTime);

        _rb.MoveRotation(_rb.rotation * angleRot);
    }

    private bool IsGrounded()
    {
        Vector3 capsuleBottom = new Vector3(_col.bounds.center.x, _col.bounds.min.y, _col.bounds.center.z);

        bool grounded = Physics.CheckCapsule(_col.bounds.center, capsuleBottom, distanceToGround, groundLayer, QueryTriggerInteraction.Ignore);

        return grounded;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name == "Enemy")
        {
            _gameManager.HP -= 1;
        }
    }
}
