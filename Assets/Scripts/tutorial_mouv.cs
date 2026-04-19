
using UnityEngine;
using TMPro;

public class tutorial_mouv : MonoBehaviour
{
    public GameObject textUI;
    public bool disaparte = true;
    private bool alreadyActive = false;

    void Start()
    {
        textUI.SetActive(false);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Player") &&  !alreadyActive )
        {
            textUI.SetActive(true);
            if (disaparte) alreadyActive = true;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if(other.CompareTag("Player"))
        {
            textUI.SetActive(false);
        }
    }
}