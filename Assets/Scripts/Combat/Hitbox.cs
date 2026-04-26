using UnityEngine;
using ShatteredLight.Utils;

namespace ShatteredLight.Combat
{
    [RequireComponent(typeof(Collider2D))]
    public class Hitbox : MonoBehaviour
    {
        [SerializeField] private float damage = 10f;
        [SerializeField] private float knockbackForce = 5f;
        [SerializeField] private LayerMask targetLayers;
        [SerializeField] private bool destroyOnHit;

        public float Damage { get => damage; set => damage = value; }
        public float KnockbackForce { get => knockbackForce; set => knockbackForce = value; }
        public GameObject Owner { get; set; }

        private Collider2D _collider;

        private void Awake()
        {
            _collider = GetComponent<Collider2D>();
            _collider.isTrigger = true;

            if (Owner == null)
                Owner = transform.root.gameObject;
        }

        public void Activate()
        {
            _collider.enabled = true;
        }

        public void Deactivate()
        {
            _collider.enabled = false;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.gameObject.IsInLayerMask(targetLayers)) return;

            var hurtbox = other.GetComponent<Hurtbox>();
            if (hurtbox != null)
            {
                hurtbox.ReceiveHit(this);
            }

            if (destroyOnHit)
                Destroy(gameObject);
        }
    }
}
