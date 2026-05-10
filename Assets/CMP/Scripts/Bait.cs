using App;
using UnityEngine;

namespace CMP.Scripts
{
    public class Bait : MonoBehaviour
    {
        public void Collect()
        {
            gameObject.SetActive(false);
            SignalBus.Instance.Fire(new BaitCollectedSignal());
        }
    }
}
