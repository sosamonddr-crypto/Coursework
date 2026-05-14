using UnityEngine;

public class ScoreTarget : MonoBehaviour
{
    [Header("Points")]
    public int pointsOnHit = 10;

    private Vector3 startPosition;
    private Quaternion startRotation;
    private bool alreadyHit = false; // prevents double scoring

    void Start()
    {
        startPosition = transform.position;
        startRotation = transform.rotation;
    }

    public void OnHit()
    {
        if (alreadyHit) return; // ignore second hit
        alreadyHit = true;

        if (ScoreManager.Instance != null)
            ScoreManager.Instance.AddScore(pointsOnHit);

        gameObject.SetActive(false);
    }

    public void Respawn()
    {
        alreadyHit = false; // reset for next round
        gameObject.SetActive(true);

        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        transform.position = startPosition;
        transform.rotation = startRotation;
    }
}