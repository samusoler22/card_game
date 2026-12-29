using System;
using System.Collections.Generic;
using UnityEngine;

namespace CardGame.View
{
    /// <summary>Cada momento del juego que suena. Los archivos se llaman igual, con un número por variante.</summary>
    public enum Cue
    {
        Hover, Click, Error, Card, Buy, Resolve, Turn,
        Ballistic, Energy, Beam, Mortar, Impact, Explosion, Destroyed, Miss, Overload,
        Shield, Boost, Weaken, Repair, Equip, Deploy, Depot, Step, Glide, Troop, Victory, Defeat
    }

    public enum Track { None, Menu, Battle, Final }

    /// <summary>Sonidos y música del juego, con su volumen, editables desde el Inspector.</summary>
    public sealed class SoundSet : ScriptableObject
    {
        [Serializable]
        public sealed class Effect
        {
            public string Name;
            public Cue Cue;
            /// <summary>Se elige una al azar, para que no suene siempre igual.</summary>
            public List<AudioClip> Clips = new List<AudioClip>();
            [Range(0, 1)] public float Volume = 0.6f;
            /// <summary>Tono base, y cuánto puede variar hacia arriba o abajo.</summary>
            [Range(0.3f, 2)] public float Pitch = 1;
            [Range(0, 0.3f)] public float Spread = 0.05f;
            /// <summary>Corta con un fundido a los tantos segundos. 0 lo deja entero.</summary>
            public float Seconds;
        }

        [Serializable]
        public sealed class Music
        {
            public string Name;
            public Track Track;
            public AudioClip Clip;
            [Range(0, 1)] public float Volume = 0.4f;
        }

        public List<Effect> Effects = new List<Effect>();
        public List<Music> Tracks = new List<Music>();

        public Effect Of(Cue cue) => Effects.Find(effect => effect.Cue == cue);
        public Music Of(Track track) => Tracks.Find(music => music.Track == track);
    }
}
