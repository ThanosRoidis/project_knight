using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;


public enum VolumeType
{
    MASTER, MUSIC, SFX
}

namespace Shared
{
    public class AudioController : Singleton<AudioController>
    {
        [SerializeField] private AudioMixerGroup musicMixerGroup;
        [SerializeField] private AudioMixerGroup sfxMixerGroup;

        [SerializeField] private int nurof_SFX_Sources = 10;
        [SerializeField] private MusicSet musicSet;
        [SerializeField] private AudioClip gameOverClip;
        [SerializeField] private AudioClip scoreClip;
        [SerializeField] private AudioClip scoreDecreaseClip;
        [SerializeField] private float sfxMinDistance = 2f;
        [SerializeField] private float sfxMaxDistance = 25f;
        [SerializeField] private float SFXVolume = 0.05f;
        [SerializeField] private bool muteEditorMusic;

        [SerializeField] private float stageFadeOutDuration = 0.5f;
        [SerializeField] private float stageFadeInDuration = 1f;

        private enum MusicState
        {
            Stage,
            FadingOutStage,
            Combat,
            Ending
        }

        private List<AudioSource> sources;
        private AudioSource musicSource;
        private MusicState musicState = MusicState.Stage;
        private float baseMusicVolume = 1f;
        private int stageSamples;
        private double endingEndTime;
        private bool inCombat;
        private bool musicPaused;
        private bool stageRequested;


        // Start is called before the first frame update
        protected override void Awake()
        {
            base.Awake();
            sources = new List<AudioSource>();
            for (int i = 0; i < nurof_SFX_Sources; i++) {
                AudioSource source = CreateAudioSourceSFX();
                source.transform.parent = transform;
                sources.Add(source);
            }

            musicSource = transform.Find("MusicSource").GetComponent<AudioSource>();
            musicSource.playOnAwake = false;
            musicSource.loop = true;
            musicSource.clip = musicSet != null ? musicSet.stageMusic : null;
            baseMusicVolume = musicSource.volume;
        }

        public AudioSource CreateAudioSourceSFX()
        {
            GameObject sourceGO = new GameObject();
            AudioSource source = sourceGO.AddComponent<AudioSource>();
            source.volume = SFXVolume;
            source.playOnAwake = false;
            source.outputAudioMixerGroup = sfxMixerGroup;
            source.spatialBlend = 0f;
            return source;
        }

        protected void Start()
        {
            if (BaseGameOptions.Instance != null) {
                SetVolume(VolumeType.MASTER, BaseGameOptions.Instance.masterVolume);
                SetVolume(VolumeType.MUSIC, BaseGameOptions.Instance.musicVolume);
                SetVolume(VolumeType.SFX, BaseGameOptions.Instance.sfxVolume);
            }
        }

        public void ConfigureSFXSource(AudioSource source)
        {
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            source.volume = SFXVolume;
            source.outputAudioMixerGroup = sfxMixerGroup;
        }

        public void PlaySFX(AudioClip clip, bool exclusive = true)
        {
            if (clip == null) return;
            bool isPlaying = false;
            AudioSource availableSource = sources[0];
            foreach (AudioSource source in sources) {
                if (exclusive) {
                    if (source.isPlaying && clip.Equals(source.clip)) {
                        isPlaying = true;
                    }
                }

                if (!source.isPlaying) {
                    availableSource = source;
                }
            }

            if (!isPlaying) {
                availableSource.spatialBlend = 0f;
                availableSource.volume = SFXVolume;
                availableSource.clip = clip;
                availableSource.Play();
            }
        }

        public void PlaySFXAt(AudioClip clip, Vector3 position, float volumeScale = 1f)
        {
            if (clip == null) return;
            AudioSource availableSource = sources[0];
            foreach (AudioSource source in sources) {
                if (!source.isPlaying) {
                    availableSource = source;
                    break;
                }
            }

            availableSource.transform.position = position;
            availableSource.spatialBlend = 1f;
            availableSource.minDistance = sfxMinDistance;
            availableSource.maxDistance = sfxMaxDistance;
            availableSource.volume = SFXVolume * volumeScale;
            availableSource.clip = clip;
            availableSource.Play();
        }


        public void StopSFX(AudioClip clip)
        {
            foreach (AudioSource source in sources) {
                if (source.clip == clip)
                    source.Stop();
            }

        }

        public void StopAllSFX()
        {
            foreach (AudioSource source in sources) {
                source.Stop();
                source.clip = null;
            }
        }


        public void PauseAllSFX()
        {
            foreach (AudioSource source in sources) {
                if (!source.isPlaying) {
                    source.clip = null;
                }
                source.Pause();
            }
        }

        public void ContinueAllSFX()
        {
            foreach (AudioSource source in sources) {
                source.UnPause();
            }
        }

        public void SetMusicSet(MusicSet set)
        {
            StopMusic();
            musicSet = set;
            musicSource.clip = set != null ? set.stageMusic : null;
        }

        public void PlayMusic()
        {
            musicPaused = false;
            stageRequested = true;
            if (muteEditorMusic) {
#if UNITY_EDITOR
                baseMusicVolume = 0;
#endif
            }
            if (musicState == MusicState.Combat || musicState == MusicState.Ending) return;
            PlayStage();
        }

        public void PauseMusic()
        {
            musicPaused = true;
            if (musicState == MusicState.Combat || musicState == MusicState.Ending) {
                musicSource.Stop();
            } else {
                musicSource.Pause();
            }
            musicState = MusicState.Stage;
            musicSource.volume = baseMusicVolume;
        }

        public void StopMusic()
        {
            musicPaused = false;
            stageRequested = false;
            stageSamples = 0;
            musicState = MusicState.Stage;
            musicSource.Stop();
            musicSource.volume = baseMusicVolume;
        }

        public void SetCombat(bool value)
        {
            inCombat = value;
        }

        private bool IsStagePlaying()
        {
            return musicSet != null && musicSource.isPlaying && musicSource.clip == musicSet.stageMusic;
        }

        private bool HasCombatMusic()
        {
            return musicSet != null && (musicSet.combatIntro != null || musicSet.combatLoop != null);
        }

        private void PlayStage()
        {
            AudioClip stage = musicSet != null ? musicSet.stageMusic : null;
            if (stage == null) return;

            if (musicSource.clip != stage) {
                musicSource.Stop();
                musicSource.clip = stage;
                musicSource.timeSamples = Mathf.Clamp(stageSamples, 0, stage.samples - 1);
            }
            musicSource.loop = true;
            musicSource.UnPause();
            if (!musicSource.isPlaying) musicSource.Play();
        }

        // Swaps stage music with combat music (Intro -> Loop -> Ending) on the single music source.
        private void Update()
        {
            if (musicSet == null || musicPaused) return;

            float dt = Time.unscaledDeltaTime;
            double now = AudioSettings.dspTime;

            switch (musicState) {
                case MusicState.Stage:
                    FadeVolume(baseMusicVolume, stageFadeInDuration, dt);
                    if (inCombat && HasCombatMusic()) {
                        if (IsStagePlaying()) {
                            musicState = MusicState.FadingOutStage;
                        } else {
                            StartCombat(now);
                        }
                    }
                    break;

                case MusicState.FadingOutStage:
                    if (!inCombat) {
                        musicState = MusicState.Stage;
                        break;
                    }
                    FadeVolume(0f, stageFadeOutDuration, dt);
                    if (musicSource.volume <= 0f) StartCombat(now);
                    break;

                case MusicState.Combat:
                    if (!inCombat) EndCombat(now);
                    break;

                case MusicState.Ending:
                    if (now >= endingEndTime) {
                        if (inCombat) StartCombat(now);
                        else ResumeStage();
                    }
                    break;
            }
        }

        private void FadeVolume(float target, float duration, float dt)
        {
            float step = duration > 0f ? baseMusicVolume / duration * dt : float.MaxValue;
            musicSource.volume = Mathf.MoveTowards(musicSource.volume, target, step);
        }

        private void StartCombat(double now)
        {
            AudioClip intro = musicSet.combatIntro;
            AudioClip loop = musicSet.combatLoop;

            if (IsStagePlaying()) stageSamples = musicSource.timeSamples;

            musicSource.Stop();
            musicSource.volume = baseMusicVolume;
            musicState = MusicState.Combat;

            if (loop == null) {
                musicSource.loop = false;
                musicSource.clip = intro;
                musicSource.Play();
            } else if (intro == null) {
                musicSource.loop = true;
                musicSource.clip = loop;
                musicSource.Play();
            } else {
                // The intro plays as a one-shot on the same source while the loop is scheduled to start right after it.
                musicSource.loop = true;
                musicSource.clip = loop;
                musicSource.PlayOneShot(intro);
                musicSource.PlayScheduled(now + (double)intro.samples / intro.frequency);
            }
        }

        private void EndCombat(double now)
        {
            musicSource.Stop();
            musicSource.loop = false;
            musicSource.volume = baseMusicVolume;

            AudioClip ending = musicSet.combatEnding;
            if (ending == null) {
                ResumeStage();
                return;
            }

            musicState = MusicState.Ending;
            endingEndTime = now + (double)ending.samples / ending.frequency;
            musicSource.PlayOneShot(ending);
        }

        private void ResumeStage()
        {
            musicState = MusicState.Stage;
            if (!stageRequested) return;
            musicSource.volume = 0f;
            PlayStage();
        }

        public void PlayScoreIncreaseSFX()
        {
            PlaySFX(scoreClip, exclusive: false);
        }
        public void PlayScoreDecreaseSFX()
        {
            PlaySFX(scoreDecreaseClip, exclusive: false);
        }
        public void PlayGameoverClip()
        {
            PlaySFX(gameOverClip);
        }

        private string GetVolumePrefString(VolumeType volType)
        {
            string mixerVolumeString = "Master";
            switch (volType) {
                case VolumeType.MASTER:
                    mixerVolumeString = "Master";
                    break;
                case VolumeType.MUSIC:
                    mixerVolumeString = "Music";
                    break;
                case VolumeType.SFX:
                    mixerVolumeString = "SFX";
                    break;
            }
            return string.Format("{0}{1}", mixerVolumeString, "Volume");

        }

        public void SetVolume(VolumeType volType, float value)
        {
            string volumePrefStr = GetVolumePrefString(volType);
            float vol = Mathf.Log10(value / 100) * 20f + 10;
            musicMixerGroup.audioMixer.SetFloat(volumePrefStr, vol);
        }
    }
}