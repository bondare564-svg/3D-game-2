using UnityEngine;

namespace ParkourGame
{
    public class Checkpoint : MonoBehaviour
    {
        public static Transform CurrentCheckpoint;

        void OnTriggerEnter(Collider other)
        {
            if (other.GetComponentInParent<ParkourController>() != null)
            {
                CurrentCheckpoint = transform;
                GetComponent<Renderer>()?.material.SetColor("_EmissionColor", Color.green);
            }
        }
    }
}
