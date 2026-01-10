using System.Collections;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class NewBehaviourScript : MonoBehaviour


{
    [SerializeField] private float sunRotspeed = 2f;
    void Start()
    {
        
    }

  
    void Update()
    {
        transform.Rotate(Vector3.right, sunRotspeed * Time.deltaTime);
    }
}
