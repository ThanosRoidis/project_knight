using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;


public enum VolumeType
{
    MASTER, MUSIC, SFX
}

namespace Shared
{
    /// <summary>Central playback and mixer routing for music and 2D or spatial sound effects.</summary>
    public class AudioController : Singleton<AudioController>
    {
        [SerializeField] private AudioMixerGroup musicMixerGroup;
        [SerializeField] private AudioMixerGroup sfxMixerGroup;

        [SerializeField, Min(0), Tooltip("Initial SFX pool size; additional sources are created when needed.")]
        private int nurof_SFX_Sources = 10;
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

        public sealed class SFXHandle
        {
            internal AudioSource Source;
        }

        private List<AudioSource> sources;
        private readonly HashSet<AudioSource> pausedSources = new HashSet<AudioSource>();
        private readonly Dictionary<AudioSource, SFXHandle> loopHandles = new Dictionary<AudioSource, SFXHandle>();
        private readonly Dictionary<AudioSource, Transform> followingSources = new Dictionary<AudioSource, Transform>();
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
            musicSource.outputAudioMixerGroup = musicMixerGroup;
            musicSource.playOnAwake = false;
            musicSource.loop = true;
            musicSource.clip = musicSet != null ? musicSet.stageMusic : null;
            baseMusicVolume = musicSource.volume;
        }

        /// <summary>Creates a configured source; use the playback methods for managed pause, stop and pooling.</summary>
        public AudioSource CreateAudioSourceSFX()
        {
            GameObject sourceGO = new GameObject();
            AudioSource source = sourceGO.AddComponent<AudioSource>();
            InitializeAudioSourceSFX(source);
            return source;
        }

        public void InitializeAudioSourceSFX(AudioSource source)
        {
            source.volume = SFXVolume;
            source.playOnAwake = false;
            source.outputAudioMixerGroup = sfxMixerGroup;
            source.spatialBlend = 0f;
        }

        protected void Start()
        {
            if (BaseGameOptions.Instance != null) {
                SetVolume(VolumeType.MASTER, BaseGameOptions.Instance.masterVolume);
                SetVolume(VolumeType.MUSIC, BaseGameOptions.Instance.musicVolume);
                SetVolume(VolumeType.SFX, BaseGameOptions.Instance.sfxVolume);
            }
        }

        /// <summary>Use for one-shot sounds without a world position, such as UI feedback.</summary>
        /// <param name="clip">Sound to play; a null clip is ignored.</param>
        /// <param name="exclusive">If true, suppress playback while the same clip is playing or paused.</param>
        public void PlaySFX2D(AudioClip clip, bool exclusive = true)
        {
            if (clip == null) return;
            if (exclusive) {
                foreach (AudioSource source in sources) {
                    if ((source.isPlaying || pausedSources.Contains(source)) && source.clip == clip) return;
                }
            }

            PlaySFXInternal(clip, false, Vector3.zero, null, 1f, 1f, false);
        }

        /// <summary>Use for spatial one-shot sounds that stay at a world position, such as an impact.</summary>
        /// <param name="clip">Sound to play; a null clip is ignored.</param>
        /// <param name="position">Fixed world-space playback position.</param>
        /// <param name="volumeScale">Multiplier applied to the configured SFX volume.</param>
        /// <param name="pitch">Playback pitch; 1 is the original pitch.</param>
        public void PlaySFXAt(AudioClip clip, Vector3 position, float volumeScale = 1f, float pitch = 1f)
        {
            if (clip == null) return;
            PlaySFXInternal(clip, true, position, null, volumeScale, pitch, false);
        }

        /// <summary>Use for spatial one-shot sounds that should move with an emitter, such as a weapon swing.</summary>
        /// <param name="clip">Sound to play; a null clip is ignored.</param>
        /// <param name="emitter">Transform to follow; if destroyed, playback stays at its last position.</param>
        /// <param name="volumeScale">Multiplier applied to the configured SFX volume.</param>
        /// <param name="pitch">Playback pitch; 1 is the original pitch.</param>
        public void PlaySFXFollowing(AudioClip clip, Transform emitter, float volumeScale = 1f, float pitch = 1f)
        {
            if (clip == null) return;
            if (emitter == null) {
                Debug.LogWarning("AudioController: cannot play a following sound without an emitter.", this);
                return;
            }
            PlaySFXInternal(clip, true, emitter.position, emitter, volumeScale, pitch, false);
        }

        /// <summary>Use for non-positional sounds that should repeat until stopped, such as a UI progress sound.</summary>
        /// <param name="clip">Sound to loop; a null clip is ignored.</param>
        /// <returns>A handle to pass to <see cref="StopLoopingSFX"/>, or null if the clip is null.</returns>
        public SFXHandle PlayLoopingSFX(AudioClip clip)
        {
            if (clip == null) return null;
            AudioSource source = PlaySFXInternal(clip, false, Vector3.zero, null, 1f, 1f, true);
            SFXHandle handle = new SFXHandle { Source = source };
            loopHandles[source] = handle;
            return handle;
        }

        public void StopLoopingSFX(SFXHandle handle)
        {
            if (handle == null || handle.Source == null) return;
            AudioSource source = handle.Source;
            if (loopHandles.TryGetValue(source, out SFXHandle current) && current == handle) {
                StopSource(source);
            }
        }

        /// <summary>Shared pool playback implementation; callers should use the public methods for the desired sound behavior.</summary>
        private AudioSource PlaySFXInternal(AudioClip clip, bool spatial, Vector3 position, Transform follow, float volumeScale, float pitch, bool loop)
        {
            AudioSource availableSource = null;
            foreach (AudioSource source in sources) {
                if (!source.isPlaying && !pausedSources.Contains(source)) {
                    availableSource = source;
                    break;
                }
            }
            if (availableSource == null) {
                availableSource = CreateAudioSourceSFX();
                availableSource.transform.SetParent(transform);
                sources.Add(availableSource);
            }

            ClearSourceTracking(availableSource);
            InitializeAudioSourceSFX(availableSource);
            availableSource.transform.position = position;
            availableSource.spatialBlend = spatial ? 1f : 0f;
            availableSource.minDistance = sfxMinDistance;
            availableSource.maxDistance = sfxMaxDistance;
            availableSource.volume = SFXVolume * volumeScale;
            availableSource.pitch = pitch;
            availableSource.loop = loop;
            availableSource.clip = clip;
            if (follow != null) followingSources[availableSource] = follow;
            availableSource.Play();
            return availableSource;
        }

        private void LateUpdate()
        {
            foreach (KeyValuePair<AudioSource, Transform> entry in followingSources) {
                if (entry.Value != null) entry.Key.transform.position = entry.Value.position;
            }
        }

        private void ClearSourceTracking(AudioSource source)
        {
            pausedSources.Remove(source);
            followingSources.Remove(source);
            if (loopHandles.TryGetValue(source, out SFXHandle handle)) {
                handle.Source = null;
                loopHandles.Remove(source);
            }
        }

        private void StopSource(AudioSource source)
        {
            source.Stop();
            source.clip = null;
            ClearSourceTracking(source);
        }

        public void StopSFX(AudioClip clip)
        {
            foreach (AudioSource source in sources) {
                if (source.clip == clip) StopSource(source);
            }
        }

        public void StopAllSFX()
        {
            foreach (AudioSource source in sources) {
                StopSource(source);
            }
        }

        public void PauseAllSFX()
        {
            foreach (AudioSource source in sources) {
                if (source.isPlaying) {
                    source.Pause();
                    pausedSources.Add(source);
                }
            }
        }

        public void ContinueAllSFX()
        {
            foreach (AudioSource source in pausedSources) {
                source.UnPause();
            }
            pausedSources.Clear();
        }

        /// <summary>Plays a looping clip through the music source, replacing the current music.</summary>
        public void PlayMusicClip(AudioClip clip)
        {
            if (clip == null) {
                Debug.LogWarning("AudioController: cannot play a music clip that is not assigned.", this);
                return;
            }
            StopMusic();
#if UNITY_EDITOR
            if (muteEditorMusic) {
                baseMusicVolume = 0f;
                musicSource.volume = 0f;
            }
#endif
            musicSource.clip = clip;
            musicSource.loop = true;
            musicSource.Play();
        }

        /// <summary>Stops the music only if the specified clip is still selected.</summary>
        public void StopMusicClip(AudioClip clip)
        {
            if (clip != null && musicSource.clip == clip) StopMusic();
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