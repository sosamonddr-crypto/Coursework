using UnityEngine;

public class BulletCollider : MonoBehaviour
{
    [HideInInspector] public float bulletMassKg;
    [HideInInspector] public float bulletVelocity;

    private const float MomentumTransferRatio = 100f;

    void OnCollisionEnter(Collision col)
    {
        Debug.Log($"Bullet hit: {col.gameObject.name}");
        // Handle teleport button
        TeleportButton teleport = col.gameObject.GetComponent<TeleportButton>();
        if (teleport != null)
        {
            teleport.OnShot();
            Destroy(gameObject);
            return;
        }

        // Handle reset/shootable button
        ShootableButton button = col.gameObject.GetComponent<ShootableButton>();
        if (button != null)
        {
            button.OnShot();
            Destroy(gameObject);
            return;
        }

        // Handle scoring targets
        ScoreTarget target = col.gameObject.GetComponent<ScoreTarget>();
        if (target != null)
        {
            target.OnHit();
            Destroy(gameObject);
            return;
        }

        // Handle physics force on everything else
        Rigidbody targetRb = col.gameObject.GetComponent<Rigidbody>();
        if (targetRb != null)
        {
            Vector3 contactPoint = col.contacts[0].point;
            Rigidbody selfRb = GetComponent<Rigidbody>();
            Vector3 direction = selfRb != null
                ? selfRb.linearVelocity.normalized
                : transform.forward;

            float momentum = bulletMassKg * bulletVelocity;
            float impulse  = momentum * MomentumTransferRatio;
            targetRb.AddForceAtPosition(direction * impulse, contactPoint, ForceMode.Impulse);
        }

        Destroy(gameObject);
    }
}