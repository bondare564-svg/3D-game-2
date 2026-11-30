using UnityEngine;

namespace ParkourGame
{
    public class KillZone : MonoBehaviour
    {
        void OnTriggerEnter(Collider other)
        {
            ParkourController controller = other.GetComponentInParent<ParkourController>();
            if (controller != null)
                controller.Respawn();
        }
    }
}
