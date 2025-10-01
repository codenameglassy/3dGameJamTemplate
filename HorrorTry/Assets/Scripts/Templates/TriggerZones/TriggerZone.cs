using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TriggerZone : MonoBehaviour
{
    [Tooltip("Only trigger once per object.")]
    public bool triggerOnce = true;

    private bool hasTriggered = false;
    private void Awake()
    {
        // Ensure the collider is a trigger
        Collider col = GetComponent<Collider>();
        if (!col.isTrigger)
        {
            col.isTrigger = true;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (triggerOnce && hasTriggered) return;

        // Only respond to player (or objects with tag "Player")
        if (other.CompareTag("Player"))
        {
            //do stuff
            OnTriggered();

            hasTriggered = true;
        }
    }

    public virtual void OnTriggered()
    {

    }
}
