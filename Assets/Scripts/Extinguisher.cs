using UnityEngine;

public class Extinguisher : MonoBehaviour
{
    [SerializeField] private GameObject waterCamera;

    [SerializeField] private float extinguishRate = 0.5f;

    // Update is called once per frame
    void Update()
    {
        if (Physics.Raycast(waterCamera.transform.position, waterCamera.transform.forward, out RaycastHit hit, 100f) && hit.collider.TryGetComponent(out Fire fire))
        {
            Debug.Log("Hello");
            fire.TryExtinguish(extinguishRate * Time.deltaTime);
        }
    }
}
