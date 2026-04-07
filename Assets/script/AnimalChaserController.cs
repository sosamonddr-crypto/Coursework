using ithappy.Animals_FREE;
using UnityEngine;
public class AnimalChaseController : MonoBehaviour
{
private CreatureMover m_Mover;
private Vector2 m_Axis;
private Vector3 m_Target;
private bool m_IsRun = false;
private bool m_IsJump = false;
// Simple timer.
private bool timeOn = false;
private float countDown = 0;
// The start position.
private Vector3 home = new Vector3();
// The player.
private GameObject player;
private CreatureMover creatureMover;
private CharacterController cc;
private void Awake()
{
m_Mover = GetComponent<CreatureMover>();
cc = GetComponent<CharacterController>();
creatureMover = GetComponent<CreatureMover>();
}
// Start is called once before the first
// execution of Update after the MonoBehaviour is created
void Start()
{
home = transform.position;
home.y = home.y + 1;
player = GameObject.FindWithTag("Player");
// Set an initial wait time between 1 and 6 seconds.
timeOn = true;
countDown = Random.Range(1.0f, 6.0f);
}
// Update is called once per frame
void Update()
{
// Simple countdown timer to pause the animal.
if (timeOn)
{
countDown = countDown - Time.deltaTime;
if (countDown <= 0)
{
// End timer.
timeOn = false;
cc.enabled = false;
transform.position = home;
cc.enabled = true;
}
else
{
return;
}
}
AnimalWalk();
}
private void AnimalWalk()
{
// Determine the direction to the current target waypoint.
Vector3 direction = player.transform.position - transform.position;
direction.y = 0;
// Calculates the length of the relative position vector
float distance = direction.magnitude;
// Calculate the normalised direction to the target from a game object.
Vector3 normDirection = direction / distance;
// Set the movement direction.
m_Axis.x = normDirection.x;
m_Axis.y = normDirection.z;
// Set target to zero. Asset needs this.
m_Target = Vector3.zero;
// Move instruction to the asset.
if (m_Mover != null)
{
m_Mover.SetInput(in m_Axis, in m_Target, in m_IsRun, m_IsJump);
}
}
private void OnTriggerEnter(Collider other)
{
if (other.gameObject.tag.Equals("Projectile"))
{
// Destory the projectile.
Destroy(other.gameObject);
// Hide the animal.
cc.enabled = false;
transform.position = new Vector3(0, -1000, 0);
cc.enabled = true;
// Set a wait time between 1 and 6 seconds.
timeOn = true;
countDown = Random.Range(2.0f, 8.0f);
}
}
}