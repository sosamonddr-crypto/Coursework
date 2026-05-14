using UnityEngine;

public enum WeaponType { SMG, AR, Sniper }

[System.Serializable]
public class WeaponStats
{
    public WeaponType type;
    public float bulletMassGrams;
    public float muzzleVelocity;
    public float fireRate;
    public float BulletMassKg => bulletMassGrams / 1000f;
    public float MuzzleEnergyJoules => 0.5f * BulletMassKg * muzzleVelocity * muzzleVelocity;
}

public class GunSystem : MonoBehaviour
{
    [Header("References")]
    public GameObject bulletPrefab;
    public Transform  firePoint;
    public AudioClip  weaponSound;

    [Header("Weapon")]
    public WeaponType currentWeapon = WeaponType.AR;

    [HideInInspector] public bool isActiveWeapon = false;

    private static readonly WeaponStats[] WeaponTable = new WeaponStats[]
    {
        new WeaponStats { type = WeaponType.SMG,    bulletMassGrams = 8f,   muzzleVelocity = 60f,  fireRate = 0.07f },
        new WeaponStats { type = WeaponType.AR,     bulletMassGrams = 4f,   muzzleVelocity = 120f,  fireRate = 0.14f  },
        new WeaponStats { type = WeaponType.Sniper, bulletMassGrams = 10f,  muzzleVelocity = 240f,  fireRate = 1.2f  },
    };

    private WeaponStats activeStats;
    private float       nextFireTime;
    private LineRenderer line;
    private AudioSource  audioSource;

    void Start()
    {
        audioSource             = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;

        SetWeapon(currentWeapon);

        line            = gameObject.AddComponent<LineRenderer>();
        line.material   = new Material(Shader.Find("Sprites/Default"));
        line.startWidth = line.endWidth = 0.05f;
        line.startColor = line.endColor = Color.yellow;
        line.enabled    = false;
    }

    void Update()
    {
        if (!isActiveWeapon)
        {
            line.enabled = false;
            return;
        }

        if (activeStats == null || activeStats.type != currentWeapon)
            SetWeapon(currentWeapon);

        bool onNewMap = transform.position.x < -50f;

        if (onNewMap)
        {
            line.enabled = false;
        }
        else
        {
            line.enabled = true;
            DrawTrajectory();
        }

        if (Input.GetMouseButton(0) && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + activeStats.fireRate;
        }
    }

    public void SetWeapon(WeaponType type)
    {
        currentWeapon = type;
        activeStats   = System.Array.Find(WeaponTable, w => w.type == type);
    }

    void Shoot()
    {
        if (bulletPrefab == null || firePoint == null) return;

        if (weaponSound != null)
            audioSource.PlayOneShot(weaponSound);

        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);

        Rigidbody rb      = bullet.GetComponent<Rigidbody>() ?? bullet.AddComponent<Rigidbody>();
        rb.useGravity     = true;
        rb.mass           = activeStats.BulletMassKg;
        rb.linearVelocity = firePoint.forward * activeStats.muzzleVelocity;

        BulletCollider bc = bullet.AddComponent<BulletCollider>();
        bc.bulletMassKg   = activeStats.BulletMassKg;
        bc.bulletVelocity = activeStats.muzzleVelocity;

        Destroy(bullet, 5f);
    }

    void DrawTrajectory()
    {
        if (firePoint == null || activeStats == null) return;

        Vector3 pos = firePoint.position;
        Vector3 vel = firePoint.forward * activeStats.muzzleVelocity;
        line.positionCount = 30;

        for (int i = 0; i < 30; i++)
        {
            line.SetPosition(i, pos);
            vel += Physics.gravity * 0.05f;
            pos += vel * 0.05f;

            if (Physics.Linecast(line.GetPosition(i), pos, out RaycastHit hit))
            {
                line.positionCount = i + 1;
                line.SetPosition(i, hit.point);
                break;
            }
        }
    }
}