using UnityEngine;

public class ProjectileLauncher : MonoBehaviour
{
    [SerializeField] private Rigidbody projectileRigidBody;
    [SerializeField] private float projectilePower = 3000f;
    [SerializeField] private GameObject muzzle;
    [SerializeField] private float cooldownTime = 0.5f;

    private float cooldown = 0f;

    // Update is called once per frame
    void Update()
    {
        // Reduce cooldown every frame
        cooldown -= Time.deltaTime;

        if (cooldown <= 0f && Input.GetButtonUp("Fire1"))
        {
            cooldown = cooldownTime;

            // Instantiate the projectile
            Rigidbody projectile = Instantiate(
                projectileRigidBody,
                muzzle.transform.position,
                transform.rotation
            );

            // Add force
            Vector3 forward = transform.forward;
            projectile.AddForce(forward * projectilePower);

            // Destroy after 8 seconds
            Destroy(projectile.gameObject, 8f);
        }
    }
}