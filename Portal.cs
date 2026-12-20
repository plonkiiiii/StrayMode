using UnityEngine;
namespace Straymode
{
    class Portal : MonoBehaviour
    {
        public Transform endpoint;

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
