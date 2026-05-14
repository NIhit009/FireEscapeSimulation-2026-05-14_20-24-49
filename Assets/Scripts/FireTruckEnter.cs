using UnityEngine;

public class FireTruckEnter : MonoBehaviour
{
    [SerializeField]
    private Transform ftPos;
    [SerializeField]
    private GameObject ftCamera;
    [SerializeField]
    private FireTruckMovement ft;
    [SerializeField] private GameObject player;
    private bool carEntered;
    [SerializeField]
    private float carOffSet = 5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ftCamera.SetActive(false);
        ft.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        float distance = Vector3.Distance(player.transform.position, ftPos.position);

        if (!carEntered && distance <= carOffSet)
        {
            Debug.Log("Press E to enter car");

            if (Input.GetKeyDown(KeyCode.E))
            {
                player.SetActive(false);
                ftCamera.SetActive(true);
                ft.enabled = true;
                carEntered = true;
                return;
            }
        }

        if (carEntered && Input.GetKeyDown(KeyCode.E))
        {
            Debug.Log("Exiting car...");

            Vector3 exitPos = new Vector3(
                ftPos.position.x + carOffSet,
                ftPos.position.y,
                ftPos.position.z
            );

            player.transform.position = exitPos;
            player.SetActive(true);

            ftCamera.SetActive(false);
            ft.enabled = false;

            carEntered = false;
        }
    }
}
