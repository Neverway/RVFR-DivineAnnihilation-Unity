using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UnparentOnAwake : MonoBehaviour
{
    public bool enableUnparent;
    private void Awake()
    {
        //Debug.Log($"I have an unparent script!", gameObject);
        if (!enableUnparent) return;
            
        transform.SetParent(null);
        Destroy(this);
    }
}
