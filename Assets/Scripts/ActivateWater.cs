using UnityEngine;

public class ActivateWater : MonoBehaviour
{
    [SerializeField] private GameObject waterCamera;
    [SerializeField] private GameObject waterLeak;

    [SerializeField] private CameraMovement camMove;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        waterCamera.SetActive(false);
        waterLeak.SetActive(false);
        camMove.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {

            waterCamera.SetActive(true);
            waterLeak.SetActive(true);
            camMove.enabled = true;
        }
    }
}
