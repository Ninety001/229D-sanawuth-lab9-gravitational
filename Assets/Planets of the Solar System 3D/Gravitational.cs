using UnityEngine;
using System.Collections.Generic;
public class Gravitational : MonoBehaviour
{
    public static List<Gravitational> otherGameObject;
    private Rigidbody rb;
    const float G = 0.006674f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (otherGameObject == null) { otherGameObject = new List<Gravitational>(); }
        otherGameObject.Add(this);
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        foreach (Gravitational obj in otherGameObject)
        {
            if (obj != this) { AttractionForce(obj); }
        }
        
    }

    void AttractionForce(Gravitational other)
    {
        Rigidbody otherRb = other.rb;
        Vector3 dir = rb.position - otherRb.position;
        float dist = dir.magnitude;
        if (dist == 0f) { return; }
        float forceMagnitude = G * ((rb.mass * otherRb.mass) / Mathf.Pow(dist, 2));
        Vector3 gravitationalForce = forceMagnitude * dir.normalized;
        otherRb.AddForce(gravitationalForce);
    }
}
