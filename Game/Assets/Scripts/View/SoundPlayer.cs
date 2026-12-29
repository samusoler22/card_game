using System.Collections.Generic;
using UnityEngine;

namespace CardGame.View
{
    /// <summary>Pide sonidos desde cualquier parte de la vista. Sin reproductor en la escena no hace nada.</summary>
    public static class Sound
    {
        /// <summary>Las pruebas lo activan para no sonar en los parlantes de quien las corre.</summary>
        public static bool Muted;
        internal static SoundPlayer Player;

        public static void Play(Cue cue, float delay = 0) { if (Player != null) Player.Play(cue, delay); }
        public static void Music(Track track) { if (Player != null) Player.Music(track); }
        public static Track Playing => Player != null ? Player.Current : Track.None;
    }

    /// <summary>Reproduce efectos con pequeñas variaciones y cambia de música con un fundido.</summary>
    public sealed class SoundPlayer : MonoBehaviour
    {
        private const int Voices = 20;
        private const float Fade = 1.2f, Repeat = 0.04f;

        private sealed class Voice
        {
            public AudioSource Source;
            public float Volume, End;
        }

        public Track Current { get; private set; }

        private SoundSet _set;
        private readonly List<Voice> _voices = new List<Voice>();
        private readonly Dictionary<Cue, float> _last = new Dictionary<Cue, float>();
        private readonly Dictionary<Cue, int> _variant = new Dictionary<Cue, int>();
        private AudioSource _music, _leaving;
        private float _musicVolume, _click = -1;

        public static SoundPlayer Create(SoundSet set, Transform parent)
        {
            var player = new GameObject("Sonido").AddComponent<SoundPlayer>();
            player.transform.SetParent(parent);
            player._set = set;
            for (int i = 0; i < Voices; i++) player._voices.Add(new Voice { Source = player.Source() });
            player._music = player.Source();
            player._leaving = player.Source();
            player._music.loop = player._leaving.loop = true;
            player._music.priority = player._leaving.priority = 0;
            return Sound.Player = player;
        }

        private AudioSource Source()
        {
            var source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0;
            return source;
        }

        public void Play(Cue cue, float delay)
        {
            var effect = _set == null ? null : _set.Of(cue);
            if (effect == null || effect.Clips.Count == 0) return;
            float now = Time.unscaledTime;
            // Al redibujar la pantalla, lo que queda bajo el mouse vuelve a avisar que entró: eso no debe sonar.
            if (cue == Cue.Hover && now - _click < 0.25f) return;
            if (cue < Cue.Ballistic && cue != Cue.Hover) _click = now;
            // Muchos golpes en el mismo instante suman volumen y saturan: alcanza con uno.
            if (_last.TryGetValue(cue, out float last) && now + delay - last < Repeat) return;
            _last[cue] = now + delay;

            // La voz libre, o la que está más cerca de terminar.
            var voice = _voices[0];
            foreach (var other in _voices) if (other.End < voice.End) voice = other;
            int count = effect.Clips.Count;
            _variant.TryGetValue(cue, out int before);
            int variant = count == 1 ? 0 : (before + Random.Range(1, count)) % count;
            _variant[cue] = variant;
            var clip = effect.Clips[variant];
            var source = voice.Source;
            source.Stop();
            source.clip = clip;
            source.pitch = effect.Pitch * (1 + Random.Range(-effect.Spread, effect.Spread));
            float length = clip.length / source.pitch;
            voice.Volume = effect.Volume;
            voice.End = now + delay + (effect.Seconds > 0 ? Mathf.Min(effect.Seconds, length) : length);
            source.volume = Sound.Muted ? 0 : voice.Volume * Preferences.EffectsVolume;
            source.PlayDelayed(delay);
        }

        public void Music(Track track)
        {
            if (track == Current) return;
            Current = track;
            (_music, _leaving) = (_leaving, _music);
            var music = _set == null ? null : _set.Of(track);
            _music.Stop();
            _music.clip = music?.Clip;
            _music.volume = 0;
            _musicVolume = music?.Volume ?? 0;
            if (_music.clip != null) _music.Play();
        }

        private void Update()
        {
            float now = Time.unscaledTime, step = Time.unscaledDeltaTime / Fade;
            AudioListener.volume = Sound.Muted ? 0 : Preferences.MasterVolume;
            _music.volume = Mathf.MoveTowards(_music.volume, _musicVolume * Preferences.MusicVolume, step);
            _leaving.volume = Mathf.MoveTowards(_leaving.volume, 0, step);
            if (_leaving.volume <= 0 && _leaving.isPlaying) _leaving.Stop();
            foreach (var voice in _voices)
            {
                if (!voice.Source.isPlaying) continue;
                // Fundido corto al final, para que un sonido cortado no haga un chasquido.
                voice.Source.volume = voice.Volume * Preferences.EffectsVolume * Mathf.Clamp01((voice.End - now) / 0.08f);
                if (now >= voice.End) voice.Source.Stop();
            }
        }

        private void OnDestroy()
        {
            if (Sound.Player == this) Sound.Player = null;
        }
    }
}
