using System;
using System.Collections.Generic;
using UnityEngine;

public class RagdollMe : MonoBehaviour
{
    private Joint[] joints;
    private Dictionary<Joint, float> previousForce;

    public float totalScore = 0;
    private void Awake()
    {
        joints = GetComponentsInChildren<Joint>();
        previousForce = new Dictionary<Joint, float>();
        foreach (var joint in joints)
        {
            previousForce.Add(joint, joint.currentForce.magnitude);
        }
        
        SetChildColliders(false);
        SetChildRigidBodies(false, Vector3.zero);
    }

    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            var force = GetComponent<Rigidbody>().linearVelocity;
            SetChildColliders(true);
            SetChildRigidBodies(true, force);
        }
    }

    public void FixedUpdate()
    {
        foreach (var joint in joints)
        {
            float lastForce = previousForce[joint];
            float difference = Mathf.Abs(lastForce - joint.currentForce.magnitude);
            previousForce[joint] = joint.currentForce.magnitude;
            if (difference > 1000)
            {
                totalScore += difference;
            }
        }
    }

    void SetChildRigidBodies(bool enabled, Vector3 force)
    {
        var currentRB = GetComponent<Rigidbody>();
        currentRB.isKinematic = enabled;

        foreach (var rb in GetComponentsInChildren<Rigidbody>())
        {
            if (rb != currentRB)
            {
                rb.isKinematic = !enabled;
                rb.linearVelocity = force;
            }
        }

        
    }
    
    void SetChildColliders(bool enabled)
    {
        var currentCol = GetComponent<Collider>();
        currentCol.enabled = !enabled;
        foreach (var col in GetComponentsInChildren<Collider>())
        {
            if (col != currentCol)
            {
                col.enabled = enabled;
            }
        }
    }
}
