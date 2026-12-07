using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BOm : MonoBehaviour
{
    public float radius = 5.0f;

    public float mag = 500.0f;

    public float up = 0.0f;

    public GameObject gre;

    public GameObject exprod;

    


    private void OnCollisionEnter(Collision col)
    {

        ContactPoint contact = col.contacts[0];

        Quaternion rot = Quaternion.FromToRotation(Vector3.up, contact.normal);

        Vector3 pos = contact.point;

        Instantiate (exprod, pos, rot);

        Explode();

        RaycastHit hit;

        if (Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition),out hit))
        {
            Instantiate(exprod, pos, Quaternion.identity);
        }

    }
    void Explode()
    {
        Collider[] hitColliders =
            Physics.OverlapSphere(
                transform.position, radius);
        foreach(Collider hit in hitColliders)
        {
            Rigidbody rb = hit.GetComponent<Rigidbody>();
            if (rb)
            {
                rb.AddExplosionForce(mag, transform.position, radius, up);
            }
        }

        
    }
}
