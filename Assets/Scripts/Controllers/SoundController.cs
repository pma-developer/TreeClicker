using System.Collections.Generic;
using Data;
using ScriptableObjects;
using UnityEngine;
using Utils;

namespace Controllers
{
    public sealed class SoundController : IDisposable
    {
        private readonly AudioSource _source;
        private readonly SoundConfig _config;
        private readonly Dictionary<SoundType, int> _nextClip = new();

        public SoundController(AudioSource source, SoundConfig config)
        {
            _source = source;
            _config = config;
        }

        public void Play(SoundType type)
        {
            if (!_config.Sounds.TryGetValue(type, out var sound) || sound.Clips.Length == 0)
                return;

            _nextClip.TryGetValue(type, out int index);
            index %= sound.Clips.Length;
            _nextClip[type] = index + 1;
            var clip = sound.Clips[index];
            if (clip != null)
                _source.PlayOneShot(clip, _config.Volume * sound.Volume);
        }

        public void StopAll() => _source.Stop();

        public void Dispose()
        {
            if (_source != null)
                StopAll();
        }
    }
}
