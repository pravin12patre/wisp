using UnityEngine;
using System;

namespace WispGame
{
    /// <summary>Original runtime-generated audio cues and platform haptics. No external audio assets required.</summary>
    public sealed class WispFeedback : MonoBehaviour
    {
        public static WispFeedback Instance { get; private set; }
        AudioSource source;
        AudioClip flap, collect, score, crash, unlock, music;
        float musicClock;
        bool musicOn = true;
        const int Rate = 22050;

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0;
            source.volume = .72f;
            flap = Tone("Wisp_Flap", 420, .055f, .20f, true);
            collect = Chime("Wisp_Star", new[] { 880f, 1320f }, .19f);
            score = Chime("Wisp_Gate_Clear", new[] { 520f, 780f }, .13f);
            crash = Tone("Wisp_Bonk", 115, .22f, .28f, false);
            unlock = Chime("Wisp_Unlock", new[] { 660f, 880f, 1320f }, .32f);
            music = MakeMusic();
            source.clip = music;
            source.loop = true;
            source.volume = .16f;
        }

        AudioClip Tone(string name, float hz, float seconds, float gain, bool soft)
        {
            int n = Mathf.CeilToInt(Rate * seconds);
            var data = new float[n];
            for (int i=0;i<n;i++)
            {
                float t = i/(float)Rate;
                float env = Mathf.Pow(1f-i/(float)n, soft ? 2.2f : .8f);
                float wave = Mathf.Sin(2*Mathf.PI*hz*t);
                if (!soft) wave = Mathf.Sign(wave) * Mathf.Exp(-t*13f);
                data[i] = wave * env * gain;
            }
            var clip = AudioClip.Create(name,n,1,Rate,false);
            clip.SetData(data,0);
            return clip;
        }

        AudioClip Chime(string name, float[] notes, float seconds)
        {
            int n = Mathf.CeilToInt(Rate*seconds);
            var data = new float[n];
            for (int i=0;i<n;i++)
            {
                float t=i/(float)Rate;
                int note=Mathf.Min(notes.Length-1,(int)(t/seconds*notes.Length));
                float local=t-(seconds/notes.Length)*note;
                float env=Mathf.Exp(-local*5f)*Mathf.Clamp01((seconds-t)*16f);
                data[i]=Mathf.Sin(2*Mathf.PI*notes[note]*t)*env*.22f;
            }
            var clip=AudioClip.Create(name,n,1,Rate,false);
            clip.SetData(data,0);
            return clip;
        }

        AudioClip MakeMusic()
        {
            // A short original, gentle pentatonic loop synthesized as a clean ambient bed.
            float seconds=8f;
            int n=Mathf.CeilToInt(Rate*seconds);
            var data=new float[n];
            float[] notes={261.63f,329.63f,392f,493.88f,392f,329.63f,293.66f,392f};
            for(int i=0;i<n;i++)
            {
                float t=i/(float)Rate;
                int step=(int)(t*2f)%notes.Length;
                float beat=t*2f-step;
                float env=Mathf.Sin(Mathf.PI*beat);
                float fundamental=Mathf.Sin(2*Mathf.PI*notes[step]*t);
                float overtone=Mathf.Sin(2*Mathf.PI*notes[step]*2f*t)*.22f;
                data[i]=(fundamental+overtone)*env*.10f;
            }
            var clip=AudioClip.Create("Wisp_Original_Ambient_Loop",n,1,Rate,false);
            clip.SetData(data,0);
            return clip;
        }

        void Update()
        {
            if (musicOn && !source.isPlaying && music) { source.clip=music; source.loop=true; source.volume=.16f; source.Play(); }
        }

        void OneShot(AudioClip clip, float volume=1f)
        {
            if (!clip) return;
            var one=gameObject.AddComponent<AudioSource>();
            one.clip=clip; one.volume=volume; one.spatialBlend=0;
            one.Play();
            Destroy(one,clip.length+.05f);
        }

        public void Star() { OneShot(collect); Vibrate(); }
        public void Gate() { OneShot(score,.7f); }
        public void Hit() { OneShot(crash); Vibrate(); }
        public void Flap() { OneShot(flap,.4f); }
        public void Unlocked() { OneShot(unlock); Vibrate(); }
        public void SetMusic(bool enabled)
        {
            musicOn=enabled;
            if (!enabled) source.Stop();
            else if (!source.isPlaying) { source.clip=music; source.loop=true; source.Play(); }
        }
        public void Vibrate()
        {
#if UNITY_IOS || UNITY_ANDROID
            Handheld.Vibrate();
#endif
        }
    }
}