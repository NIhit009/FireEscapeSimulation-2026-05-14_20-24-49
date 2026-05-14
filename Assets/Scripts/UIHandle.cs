using StarterAssets;
using UnityEngine;

public class UIHandle : MonoBehaviour
{
    [SerializeField]private GameObject canvas;
    [SerializeField] private GameObject startText;
    [SerializeField] private GameObject nextText;

    public void Awake()
    {
       canvas.SetActive(true);
    }
    public void changeText()
    {
        Debug.Log("Hello, World");
        startText.SetActive(false);
        nextText.SetActive(true);
    }
}
