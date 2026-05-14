using UnityEngine;

public class TeleportButton : MonoBehaviour
{
    [Header("Teleport Settings")]
    public Vector3 targetPosition;
    public string playerName = "PlayerCapsule";

    public void OnShot()
    {
        GameObject player = GameObject.Find(playerName);

        if (player == null)
        {
            Debug.LogError($"TeleportButton: Could not find '{playerName}'");
            return;
        }

        CharacterController cc = player.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        player.transform.position = targetPosition;

        if (cc != null) cc.enabled = true;

        Debug.Log($"Teleported {playerName} to {targetPosition}");
    }
}