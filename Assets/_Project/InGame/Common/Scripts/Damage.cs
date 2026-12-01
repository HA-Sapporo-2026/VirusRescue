using UnityEngine;

namespace VirusRescue
{
    public class Damage : MonoBehaviour
    {
        public void Hurt(Health target, float damage)
        {
            target.TakeDamage(damage);
        }
    }
}