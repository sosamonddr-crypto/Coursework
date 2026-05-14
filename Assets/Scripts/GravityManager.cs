using UnityEngine;
using UnityEngine.UI;

public class GravityManager : MonoBehaviour
{
    [Header("Gravity")]
    public float[] gravityValues = new float[] { -9.81f, -4f, -20f };
    private int gravityIndex = 0;

    [Header("UI")]
    public Text gravityText;

    void Start()
    {
        Physics.gravity = new Vector3(0f, gravityValues[gravityIndex], 0f);
        UpdateGravityUI();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.G))
        {
            gravityIndex = (gravityIndex + 1) % gravityValues.Length;
            Physics.gravity = new Vector3(0f, gravityValues[gravityIndex], 0f);
            UpdateGravityUI();
        }
    }

    void UpdateGravityUI()
    {
        if (gravityText != null)
            gravityText.text = $"Gravity: {-Physics.gravity.y:F2} m/s²";
    }
}