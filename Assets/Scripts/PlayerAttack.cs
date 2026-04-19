using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    public float offset;
    public GameObject projectile;
    public Transform shotPoint;
    void Update()
    {
        if(Input.GetMouseButtonDown(0))
        {
            Instantiate(projectile, shotPoint);
        }
    }

}