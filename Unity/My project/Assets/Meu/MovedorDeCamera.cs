using UnityEngine;
using UnityEngine.InputSystem;

public class MovedorDeCamera : MonoBehaviour
{
    public Rigidbody CameraRig;
    public GameObject CameraObject;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CameraRig = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        
        if (Keyboard.current[Key.W].isPressed == true || Keyboard.current[Key.A].isPressed == true || Keyboard.current[Key.S].isPressed == true || Keyboard.current[Key.D].isPressed == true)
        {
                CameraRig.linearVelocity = new Vector3(-30, 0, 0);
        }
        else
        {
                CameraRig.linearVelocity = new Vector3(20, 0, 0);
        }
        if (CameraObject.transform.position.x > 18)
        {
            CameraObject.transform.position = new Vector3(18, 0, -10);
        }
        if (CameraObject.transform.position.x < -18)
        {
            CameraObject.transform.position = new Vector3(-18, 0, -10);
        }
    }
}
