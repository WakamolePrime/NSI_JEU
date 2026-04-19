using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject Zombie;  
    public float t = 20f;      

    void Start()
    {
        InvokeRepeating("Spawn", 0f, t);
    }

    void Spawn()
    {
        Instantiate(Zombie, transform.position, Quaternion.identity);
    }
}
