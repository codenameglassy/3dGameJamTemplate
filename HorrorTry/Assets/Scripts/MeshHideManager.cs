using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MeshHideManager : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private LayerMask wallMask;
    [SerializeField] private float bubbleRadius;

    private HashSet<MeshHide> activeWalls = new HashSet<MeshHide>();

    void Update()
    {
        // Get walls near player (optional bubble)
        Collider[] nearbyWalls = Physics.OverlapSphere(player.position, bubbleRadius, wallMask);

        HashSet<MeshHide> currentlyBlocking = new HashSet<MeshHide>();

        foreach (Collider col in nearbyWalls)
        {
            MeshHide wall = col.GetComponent<MeshHide>();
            if (wall == null) continue;

            Vector3 toPlayer = player.position - col.transform.position;
            Vector3 toCamera = Camera.main.transform.position - col.transform.position;

            if (Vector3.Dot(toPlayer.normalized, toCamera.normalized) < 0f)
            {
                currentlyBlocking.Add(wall);
                if (!activeWalls.Contains(wall))
                {
                    wall.ShowTransparent();
                    activeWalls.Add(wall);
                }
            }
        }

        // Re-enable walls no longer blocking
        List<MeshHide> toRemove = new List<MeshHide>();
        foreach (MeshHide wall in activeWalls)
        {
            if (!currentlyBlocking.Contains(wall))
            {
                wall.ShowOpaque();
                toRemove.Add(wall);
            }
        }
        foreach (MeshHide wall in toRemove)
            activeWalls.Remove(wall);
    }
}
