using UnityEngine;
using System.Collections;
public class FPSCameraController : MonoBehaviour
{
    [Header("카메라 설정")]
    [Tooltip("Player의 자식 Camera 오브젝트")]
    public Transform _cameraTransform;
    [Header("마우스 감도")]
    public float _sensitivityX = 2f;
    public float _sensitivityY = 2f;
    [Header("수직 회전 제한")]
    public float _minVerticalAngle = -80f;
    public float _maxVerticalAngle = 80f;
    [Header("부드러움 (0 = 즉각 반응)")]
    [Range(0f, 1f)] public float _smoothing = 0f;
    [Header("이동 설정")]
    public float _moveSpeed = 5f;
    private float _pitchAngle = 0f;
    private float _yawAngle = 0f;
    private float _targetPitch = 0f;
    private float _targetYaw = 0f;
    private float _speedBoostUntil;
    private CharacterController _controller;

    private void Awake()
    {
        _controller = GetComponent<CharacterController>();
    }

    public void Apply_Speed_Boost(float duration)
    {
        _speedBoostUntil = Time.time + duration;
    }

    
    IEnumerator Start()
    {
        if(_cameraTransform != null)
        {
            Vector3 euler = _cameraTransform.localEulerAngles;
            _yawAngle = euler.y;
            _pitchAngle = euler.x > 180f ? euler.x - 360f : euler.x;
            _targetYaw = _yawAngle;
            _targetPitch = _pitchAngle;
        }
        yield return null;
        yield return null;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
    {
        HandleMouseLock();
        HandleMovement();
    }
    void HandleMouseLock()
    {
        if (Cursor.lockState != CursorLockMode.Locked) return;
        float mouseX = Input.GetAxisRaw("Mouse X") * _sensitivityX;
        float mouseY = Input.GetAxisRaw("Mouse Y") * _sensitivityY;

        _targetYaw += mouseX;
        _targetPitch -= mouseY;

        _targetPitch = Mathf.Clamp( _targetPitch, _minVerticalAngle, _maxVerticalAngle );
        if(_smoothing > 0f)
        {
            float t = 1f - Mathf.Pow(_smoothing, Time.deltaTime * 60f);
            _yawAngle = Mathf.Lerp(_yawAngle, _targetYaw, t);
            _pitchAngle = Mathf.Lerp(_pitchAngle, _targetPitch, t);
        }
        else
        {
            _yawAngle = _targetYaw;
            _pitchAngle = _targetPitch;
        }

        if (_cameraTransform != null)
            _cameraTransform.localRotation = Quaternion.Euler(_pitchAngle, _yawAngle, 0f);
    }
    private void HandleMovement()
    {
        if (_cameraTransform == null || Cursor.lockState != CursorLockMode.Locked)
            return;

        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        Vector3 forward = Vector3.ProjectOnPlane(_cameraTransform.forward, Vector3.up).normalized;
        Vector3 right = Vector3.ProjectOnPlane(_cameraTransform.right, Vector3.up).normalized;
        Vector3 moveDir = (forward * v + right * h).normalized;

        float speed = _moveSpeed;
        if (Time.time < _speedBoostUntil)
            speed *= 1.5f;

        _controller.Move(moveDir * speed * Time.deltaTime);
    }

}
