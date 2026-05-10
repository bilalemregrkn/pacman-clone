using System.Collections.Generic;
using UnityEngine;

namespace App
{
    [CreateAssetMenu(fileName = "SFXSettings", menuName = "App/SFX Settings")]
    public class SFXSettings : ScriptableObject
    {
        public List<SFXEntry> Entries;
    }
}
