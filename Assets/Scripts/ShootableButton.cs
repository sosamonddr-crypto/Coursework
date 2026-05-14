using UnityEngine;
using UnityEngine.Events;

public class ShootableButton : MonoBehaviour
{
    public UnityEvent onShot; // Assign functions in Inspector
    public float pressDepth = 0.2f;
    public float pressSpeed = 5f;
    
    private Vector3 _originalPos;
    private Vector3 _pressedPos;
    private bool _isPressed = false;

    void Start()
    {
        _originalPos = transform.localPosition;
        _pressedPos = _originalPos + transform.forward * pressDepth;
    }

    // Call this from your weapon's raycast script
    public void OnShot()
    {
        if (!_isPressed)
        {
            _isPressed = true;
            onShot.Invoke();
            Invoke(nameof(ResetButton), 0.5f); // Auto-reset after 0.5s
        }
    }

    void Update()
    {
        Vector3 target = _isPressed ? _pressedPos : _originalPos;
        transform.localPosition = Vector3.Lerp(transform.localPosition, target, Time.deltaTime * pressSpeed);
    }

    void ResetButton() => _isPressed = false;
}