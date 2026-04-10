using UnityEngine;
using UnityEngine.InputSystem;
public class player : MonoBehaviour
{
    public camera Camera;
    public int speed = 10;
    public float jumpForce = 0.2f;
    private Rigidbody rb;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }
    void Update()
    {
        float y = Camera.transform.eulerAngles.y;
        transform.rotation = Quaternion.Euler(0, y, 0);
        if (Keyboard.current.spaceKey.isPressed)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
        if (Keyboard.current.wKey.isPressed)
        {
            transform.position += transform.forward * speed * Time.deltaTime;
        }
        if (Keyboard.current.sKey.isPressed)
        {
            transform.position -= transform.forward * speed * Time.deltaTime;
        }
        if (Keyboard.current.aKey.isPressed)
        {
            transform.position -= transform.right * speed * Time.deltaTime;
        }
        if (Keyboard.current.dKey.isPressed)
        {
            transform.position += transform.right * speed * Time.deltaTime;
        }
    }
}
