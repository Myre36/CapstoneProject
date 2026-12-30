using UnityEngine;
using Unity.Cinemachine;
using UnityEngine.InputSystem;

public class CameraScript : MonoBehaviour
{
    //A refrence to the orientation which is used to tell the player what forward is
    public Transform orientation;
    //A refrence to the player
    public Transform player;
    //A refrence to the player mesh
    public Transform playerBody;

    //A refrence to the player's rigidbody
    public Rigidbody rb;

    public CinemachineCamera cinCam;
    public CinemachineOrbitalFollow orbitFollow;
    public CinemachineRotationComposer rotComposer;

    //The value for the speed that the player rotates
    public float rotationSpeed;

    //Input values
    public InputActionReference moveAction;
    public InputActionReference aimAction;

    //The look at point of the aiming camera
    public Transform aimingLookAt;
    //The look at point of the normal camera
    public Transform normalLookAt;

    private Vector2 moveInput;

    //The current style the camera should be in. Depends on if you're aiming or walking around
    public CameraStyle currentStyle;
    public enum CameraStyle
    {
        Walking,
        Aiming
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        SetWalkingCamera();
    }

    private void OnEnable()
    {
        moveAction.action.Enable();
        aimAction.action.Enable();
    }

    private void OnDisable()
    {
        moveAction.action.Disable();
        aimAction.action.Disable();
    }

    // Update is called once per frame
    void Update()
    {
        moveInput = moveAction.action.ReadValue<Vector2>();

        // Check aiming state
        bool isAiming = aimAction.action.IsPressed();

        //The camera works diffrently depending if you are aiming or not.
        //While aiming, the player will rotate with the camera and the camera is closer to the player
        if (isAiming)
        {
            if (currentStyle != CameraStyle.Aiming)
            {
                SetAimingCamera();
            }
        }
        else
        {
            if (currentStyle != CameraStyle.Walking)
            {
                SetWalkingCamera();
            }
        }

        //Calculates the camera's forward
        Vector3 lookDirection = player.position - new Vector3(transform.position.x, player.position.y, transform.position.z);
        //Sets the orientation's forward to be the same as the camera's
        orientation.forward = lookDirection.normalized;

        if (currentStyle == CameraStyle.Walking)
        {
            //Finds the input direction
            Vector3 inputDirection = orientation.forward * moveInput.y + orientation.right * moveInput.x;

            //When the player is pressing an input key
            if (inputDirection != Vector3.zero)
            {
                if (moveInput.y >= 0)
                {
                    //Smoothly rotates the player body in the direction of the input
                    playerBody.forward = Vector3.Slerp(playerBody.forward, inputDirection.normalized, Time.deltaTime * rotationSpeed);
                }
                else
                {
                    //Calculates the camera's forward
                    Vector3 aimingLookDirection = aimingLookAt.position - new Vector3(transform.position.x, aimingLookAt.position.y, transform.position.z);
                    //Sets the orientation's forward to be the same as the camera's
                    orientation.forward = aimingLookDirection.normalized;

                    playerBody.forward = Vector3.Slerp(playerBody.forward, aimingLookDirection.normalized, Time.deltaTime * rotationSpeed);
                }
            }
        }
        else if (currentStyle == CameraStyle.Aiming)
        {
            //Calculates the camera's forward
            Vector3 aimingLookDirection = aimingLookAt.position - new Vector3(transform.position.x, aimingLookAt.position.y, transform.position.z);
            //Sets the orientation's forward to be the same as the camera's
            orientation.forward = aimingLookDirection.normalized;

            playerBody.forward = aimingLookDirection.normalized;
        }
    }

    private void SetAimingCamera()
    {
        currentStyle = CameraStyle.Aiming;

        cinCam.Lens.FieldOfView = 45;
        cinCam.LookAt = aimingLookAt;

        //orbitFollow.Orbits.Top.Height = 5;
        //orbitFollow.Orbits.Top.Radius = 3;

        //orbitFollow.Orbits.Center.Height = 3;
        //orbitFollow.Orbits.Center.Radius = 5;

        //orbitFollow.Orbits.Bottom.Height = -2;
        //orbitFollow.Orbits.Bottom.Radius = 3;

        rotComposer.Composition.ScreenPosition.y = -0.45f;
    }

    private void SetWalkingCamera()
    {
        currentStyle = CameraStyle.Walking;

        cinCam.Lens.FieldOfView = 50;
        cinCam.LookAt = normalLookAt;
        //cinCam.LookAt = player;

        //orbitFollow.Orbits.Top.Height = 6;
        //orbitFollow.Orbits.Top.Radius = 3;

        //orbitFollow.Orbits.Center.Height = 2;
        //orbitFollow.Orbits.Center.Radius = 4;

        //orbitFollow.Orbits.Bottom.Height = 0;
        //orbitFollow.Orbits.Bottom.Radius = 3;

        rotComposer.Composition.ScreenPosition.y = 0;
    }
}
