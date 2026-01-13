using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCarController : MonoBehaviour
{
    public static PlayerCarController instance;

    public bool IsCarActive = false;
    public event Action OnCarActive;

    public SteeringWheel wheel;
    public bool steeringWheelactive;
    public float wheelInput;

    [Header("Ustawienia Wygladzania")]
    [SerializeField] float steeringSmoothSpeed = 5f;     // Jak szybko prostuj¹/skrêcaj¹ siê ko³a
    [SerializeField] float accelerationSmoothSpeed = 3f; // Jak szybko auto "wciska" gaz
    [SerializeField] float brakeSmoothSpeed = 10f;       // Hamulec zazwyczaj reaguje szybciej

    public Transform[] cameraPoints;
    public int CurrentCameraPoint;
    public Transform camera;

    // Te zmienne przechowuj¹ surowy sygna³ z klawiatury/pada
    [SerializeField] private Vector2 targetMovementInput;
    private float targetBrakeInput;

    // Te zmienne to wyg³adzone wartoœci, które wysy³amy do auta
    [SerializeField] private Vector2 currentMovementInput;
    private float currentBrakeInput;
    public bool handbrakeInput;

    public Car_Drive_Script drive;
    private InputSystem_Actions inputActions;
    public Car_Audio_System audioSystem;

    public List<AudioSource> audioSources;


    void Awake()
    {
        inputActions = new InputSystem_Actions();
        instance = this;
    }

    private void Start()
    {
        wheel = SteeringWheel.GetInstance();
    }

    void OnEnable()
    {
        inputActions.Player.Enable();

        inputActions.Player.ChangeCam.performed += ChangeCamera;

        drive.enabled = true;

        audioSystem.enabled = true;

        foreach (AudioSource source in audioSources)
        {
            source.enabled = true;
        }

        if (IsCarActive)
        {
            BindDrivingInputs();
        }
        else
        {
            inputActions.Player.HandBrake.performed += init_car;
            inputActions.Player.HandBrake.canceled += ctx => handbrakeInput = false;

        }
    }

    public void init_car(InputAction.CallbackContext ctx)
    {


        IsCarActive = true;
        handbrakeInput = true;
        inputActions.Player.HandBrake.performed -= init_car;

        BindDrivingInputs();

        OnCarActive?.Invoke();
    }


    void Update()
    {
        if (IsCarActive)
        {
            // Przenieœ tutaj tylko wysy³anie inputów, ¿eby reagowa³y jak najszybciej
            SmoothInput();
            if (drive)
            {

                wheelInput = wheel.GetAngle();
                if(steeringWheelactive)
                {
                    currentMovementInput.x = wheelInput;
                }
                drive.SetInputValues(currentMovementInput, currentBrakeInput, handbrakeInput);
            }
        }
    }

    void SmoothInput()
    {
        // Wyg³adzanie skrêtu (x)
        currentMovementInput.x = Mathf.MoveTowards(currentMovementInput.x, targetMovementInput.x, steeringSmoothSpeed * Time.deltaTime);

        // Wyg³adzanie gazu (y)
        currentMovementInput.y = Mathf.MoveTowards(currentMovementInput.y, targetMovementInput.y, accelerationSmoothSpeed * Time.deltaTime);

        // Wyg³adzanie hamulca
        currentBrakeInput = Mathf.MoveTowards(currentBrakeInput, targetBrakeInput, brakeSmoothSpeed * Time.deltaTime);
    }

    void ChangeCamera(InputAction.CallbackContext ctx)
    {
        CurrentCameraPoint++;

        if (CurrentCameraPoint >= cameraPoints.Length) { CurrentCameraPoint = 0; }

        camera.position = cameraPoints[CurrentCameraPoint].position;

        camera.rotation = cameraPoints[CurrentCameraPoint].rotation;
    }

    void BindDrivingInputs()
    {
        inputActions.Player.Drive.performed += ctx => targetMovementInput.y = ctx.ReadValue<float>();
        inputActions.Player.Drive.canceled += ctx => targetMovementInput.y = 0f;

        // STEER - Skrêcanie
        inputActions.Player.Steer.performed += ctx => targetMovementInput.x = ctx.ReadValue<float>();
        inputActions.Player.Steer.canceled += ctx => targetMovementInput.x = 0f;

        // BRAKE - Hamulec
        inputActions.Player.Brake.performed += ctx => targetBrakeInput = ctx.ReadValue<float>();
        inputActions.Player.Brake.canceled += ctx => targetBrakeInput = 0f;

        inputActions.Player.HandBrake.performed += ctx => handbrakeInput = true;
        inputActions.Player.HandBrake.canceled += ctx => handbrakeInput = false;


        inputActions.Player.ShiftUp.performed += ctx =>
        {
            if (drive != null) drive.ShiftUp();
        };

        inputActions.Player.ShiftDown.performed += ctx =>
        {
            if (drive != null) drive.ShiftDown();
        };

    }


    void OnDisable() => inputActions.Player.Disable();

}