using System.Collections.Generic;
using UnityEngine;

namespace App
{
    public class SFXManager : MonoBehaviour, ISFXManager
    {
        [SerializeField] private AudioSource _source;
        [SerializeField] private AudioSource _loopSource;
        [SerializeField] private SFXSettings _settings;

        private readonly Dictionary<string, AudioClip> _clips = new();

        private void Awake()
        {
            if (_loopSource == null)
                _loopSource = gameObject.AddComponent<AudioSource>();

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

        public void PlayLoop(string key)
        {
            if (!_clips.TryGetValue(key, out var clip))
            {
                Debug.LogWarning($"[SFXManager] Clip not found for key: '{key}'");
                return;
            }

            if (_loopSource.clip == clip && _loopSource.isPlaying) return;

            _loopSource.clip = clip;
            _loopSource.loop = true;
            _loopSource.Play();
        }

        public void StopLoop()
        {
            _loopSource.Stop();
            _loopSource.clip = null;
        }
    }
}
