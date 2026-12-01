using UnityEngine;

namespace VirusRescue
{
    public class Damage : MonoBehaviour
    {
        public void Hurt(HP target, float damage)
        {
            target.TakeDamage(damage);
        }
    }
}