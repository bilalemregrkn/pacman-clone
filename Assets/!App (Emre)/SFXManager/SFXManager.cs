using System.Collections.Generic;
using UnityEngine;

namespace App
{
    public class SFXManager : MonoBehaviour
    {
        [SerializeField] private AudioSource _source;
        [SerializeField] private SFXSettings _settings;

        private readonly Dictionary<string, AudioClip> _clips = new();

        private void Awake()
        {
            ServiceLocator.Register<SFXManager>(this);

            if (_settings != null)
                foreach (var entry in _settings.Entries)
                    _clips[entry.Key] = entry.Clip;
        }

        public void Play(string key)
        {
            if (_clips.TryGetValue(key, out var clip))
                _source.PlayOneShot(clip);
            else
                Debug.LogWarning($"[SFXManager] Clip not found for key: '{key}'");
        }
    }
}
