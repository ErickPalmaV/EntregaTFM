using TMPro;
using UnityEngine;

namespace _scripts.UI
{
    public class UIDescItem : MonoBehaviour
    {
        [SerializeField]
        private TMP_Text featureName;
        [SerializeField]
        private TMP_Text featureDesc;

        public TMP_Text FeatureName { get => featureName; set => featureName = value; }
        public TMP_Text FeatureDesc { get => featureDesc; set => featureDesc = value; }


    }
}
