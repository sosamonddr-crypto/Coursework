using UnityEngine;

public class BoxResetManager : MonoBehaviour
{
    [System.Serializable]
    public class BoxData
    {
        public Rigidbody rb;
        [HideInInspector] public Vector3 startPosition;
        [HideInInspector] public Quaternion startRotation;
    }

    private BoxData[] boxes;

    void Start()
    {
        Rigidbody[] rbs = GetComponentsInChildren<Rigidbody>();
        boxes = new BoxData[rbs.Length];

        for (int i = 0; i < rbs.Length; i++)
        {
            boxes[i] = new BoxData
            {
                rb            = rbs[i],
                startPosition = rbs[i].transform.position,
                startRotation = rbs[i].transform.rotation
            };
        }

        Debug.Log($"BoxResetManager found {boxes.Length} boxes");
    }

    public void ResetBoxes()
    {
        Debug.Log("ResetBoxes called");
        foreach (BoxData box in boxes)
        {
            if (box.rb != null)
            {
                box.rb.linearVelocity   = Vector3.zero;
                box.rb.angularVelocity  = Vector3.zero;
                box.rb.transform.position = box.startPosition;
                box.rb.transform.rotation = box.startRotation;
            }
        }
    }
}