using Unity.VisualScripting;
using UnityEngine;

public class EnterCar : MonoBehaviour
{
    [SerializeField]
    private Transform CarPos;
    [SerializeField]
    private GameObject CarCamera;
    [SerializeField]
    private CarMovement car;
    [SerializeField]
    private float carOffSet = 5f;

    [SerializeField] private GameObject player;

    private bool carEntered;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CarCamera.SetActive(false);
        car.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        float distance = Vector3.Distance(player.transform.position, CarPos.position);

        if (!carEntered && distance <= carOffSet)
        {
            Debug.Log("Press E to enter car");

            if (Input.GetKeyDown(KeyCode.E))
            {
                player.SetActive(false);
                CarCamera.SetActive(true);
                car.enabled = true;
                carEntered = true;
                return;
            }
        }

        if (carEntered && Input.GetKeyDown(KeyCode.E))
        {
            Debug.Log("Exiting car...");

            Vector3 exitPos = new Vector3(
                CarPos.position.x + carOffSet,
                CarPos.position.y,
                CarPos.position.z
            );

            player.transform.position = exitPos;
            player.SetActive(true);

            CarCamera.SetActive(false);
            car.enabled = false;

            carEntered = false;
        }
    }
}
