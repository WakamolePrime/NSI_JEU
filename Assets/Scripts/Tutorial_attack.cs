using UnityEngine;

public class Tutorial_attack : MonoBehaviour
{
    public GameObject textUI;
    public GameObject firstZombie;
    public int test;

    void Start()
    {
        textUI.SetActive(false);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Player") &&  firstZombie )
        {
            textUI.SetActive(true);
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
