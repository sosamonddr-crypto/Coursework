using UnityEngine;
using UnityEngine.UI;

public class MapSelectUI : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject mapSelectPanel;
    public GameObject infoPanel;

    [Header("Map Positions")]
    public Vector3 trainingMapPosition   = new Vector3(0f, 0.1f, 0f);
    public Vector3 shootingRangePosition = new Vector3(-90f, 0.1f, -40f);

    [Header("Player")]
    public string playerName = "PlayerCapsule";

    void Start()
    {
        ShowMapSelect();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible   = true;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
    {
        if (mapSelectPanel != null && mapSelectPanel.activeSelf)
            CloseMenu();
        else
            ShowMapSelect();
    }
    }

    void ShowMapSelect()
    {
        if (mapSelectPanel != null)
        mapSelectPanel.SetActive(true);

    if (infoPanel != null)
        infoPanel.SetActive(false);

    Cursor.lockState = CursorLockMode.None;
    Cursor.visible   = true;

    WireButton("Training Button", SelectTrainingMap);
    WireButton("ShootingRange Button", SelectShootingRange);
    WireButton("Info Button", OpenInfo);
    WireButton("ReturnButton", ReturnToMenu);
    }

    void WireButton(string buttonName, UnityEngine.Events.UnityAction action)
    {
        GameObject go = GameObject.Find(buttonName);
        if (go == null) return;

        Button btn = go.GetComponent<Button>();
        if (btn == null) return;

        btn.onClick.RemoveAllListeners();
        btn.onClick.AddListener(action);
    }

    public void SelectTrainingMap()
    {
        Debug.Log("SelectTrainingMap called");
        TeleportPlayer(trainingMapPosition);
        CloseMenu();
    }

    public void SelectShootingRange()
    {
        Debug.Log("SelectShootingRange called");
        TeleportPlayer(shootingRangePosition);
        CloseMenu();
    }

    public void OpenInfo()
    {
        Debug.Log("OpenInfo called");
        if (infoPanel != null)
            infoPanel.SetActive(true);

        if (mapSelectPanel != null)
            mapSelectPanel.SetActive(false);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible   = true;
    }

    public void CloseInfo()
    {
        if (infoPanel != null)
            infoPanel.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible   = false;
    }

    public void ReturnToMenu()
    {
        Debug.Log("ReturnToMenu called");
        ShowMapSelect();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible   = true;
    }

    void TeleportPlayer(Vector3 position)
    {
        GameObject player = GameObject.Find(playerName);
        if (player == null)
        {
            Debug.LogError($"Could not find player: {playerName}");
            return;
        }

        CharacterController cc = player.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;
        player.transform.position = position;
        if (cc != null) cc.enabled = true;
    }

    void CloseMenu()
    {
        if (mapSelectPanel != null)
            mapSelectPanel.SetActive(false);

        if (infoPanel != null)
            infoPanel.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible   = false;
    }
}