// Step through and leave your problems behind. Your problems will follow you anyway.
using UnityEngine;
namespace Straymode
{
    // Class is in session.
    class Portal : MonoBehaviour
    {
        public Transform endpoint;

        // Something touched me. Ew.
        void OnTriggerEnter(Collider other)
        {
            if (other.gameObject.CompareTag("Player"))
            {
                NewMovement player = NewMovement.Instance;

                player.transform.position = endpoint.position;
                //in future find a way to carry velocity accurately
                player.Launch(endpoint.forward, (player.rb.velocity.magnitude / 1000) * 1.1f, true);
                //in future find a way to do the same camera rotation shenanigans as portal
                player.cc.transform.localRotation = Quaternion.Euler(endpoint.eulerAngles.x, 0, 0); 
                player.transform.rotation = Quaternion.Euler(0, endpoint.eulerAngles.y, 0);
            }
            if (other.gameObject.TryGetComponent<Portal>(out Portal portal))
            {
                Destroy(this.gameObject);
            }
        }
    }
}
