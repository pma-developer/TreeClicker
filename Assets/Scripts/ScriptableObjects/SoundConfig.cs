using System;
using System.Collections.Generic;
using Data;
using UnityEngine;

namespace ScriptableObjects
{
    [CreateAssetMenu(menuName = "Tree Clicker/Sound Config")]
    public sealed class SoundConfig : ScriptableObject
    {
        [Serializable]
        public sealed class Entry
        {
            public SoundType Type;
            [Range(0f, 1f)] public float Volume = 1f;
            public AudioClip[] Clips = Array.Empty<AudioClip>();
        }

        [SerializeField, Range(0f, 1f)] private float _volume = 0.75f;
        [SerializeField] private Entry[] _entries = Array.Empty<Entry>();

        // Unity serializes the editable entries. Keep the lookup on the asset.
        private readonly Dictionary<SoundType, Entry> _sounds = new();

        public float Volume => _volume;
        public IReadOnlyDictionary<SoundType, Entry> Sounds => _sounds;

        private void OnEnable() => RebuildLookup();
        private void OnValidate() => RebuildLookup();

        private void RebuildLookup()
        {
            _sounds.Clear();
            foreach (var entry in _entries)
            {
                if (!_sounds.TryAdd(entry.Type, entry))
                    Debug.LogWarning($"Duplicate sound type {entry.Type}. Using the first entry.", this);
            }
        }
    }
}
