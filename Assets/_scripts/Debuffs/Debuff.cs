using System.Collections;
using UnityEngine;

namespace _scripts.Debuffs
{
    public abstract class Debuff : MonoBehaviour
    {
        protected SO_DebuffData debuffType;

        public void Init(SO_DebuffData debuffType)
        {
            this.debuffType = debuffType;
        }

        protected IEnumerator RemoveAfterDelay()
        {
            yield return new WaitForSeconds(debuffType.debuffDuration);
            Destroy(this); // Removes just this script component
        }
    }
}