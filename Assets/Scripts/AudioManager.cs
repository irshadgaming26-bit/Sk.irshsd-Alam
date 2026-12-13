using UnityEngine;

namespace JaduiMobileLife
{
    /// <summary>
    /// Synthesizes lightweight cartoon sound effects at runtime when custom AudioClips are not assigned,
    /// ensuring crisp audio feedback immediately out of the box without missing asset errors.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Header("Optional Custom Clips (Override Procedural SFX)")]
        public AudioClip buttonClickClip;
        public AudioClip coinPickupClip;
        public AudioClip jumpClip;
        public AudioClip missionCompleteClip;
        public AudioClip vehicleEnterClip;
        public AudioClip bumpClip;
        public AudioClip backgroundMusicClip;

        private AudioSource _sfxSource;
        private AudioSource _musicSource;

        private AudioClip _procClick;
        private AudioClip _procCoin;
        private AudioClip _procJump;
        private AudioClip _procVictory;
        private AudioClip _procEnter;
        private AudioClip _procBump;
        private AudioClip _procMusic;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void EnsureInstance()
        {
            if (Instance == null)
            {
                GameObject go = new GameObject("AudioManager");
                Instance = go.AddComponent<AudioManager>();
                DontDestroyOnLoad(go);
            }
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            _sfxSource = gameObject.AddComponent<AudioSource>();
            _sfxSource.playOnAwake = false;

            _musicSource = gameObject.AddComponent<AudioSource>();
            _musicSource.loop = true;
            _musicSource.playOnAwake = false;

            BuildProceduralClips();

            float musicVol = GameManager.Instance != null ? GameManager.Instance.Data.musicVolume : 0.6f;
            SetMusicVolume(musicVol);
            StartMusic();
        }

        public void SetMusicVolume(float volume)
        {
            if (_musicSource != null)
            {
                _musicSource.volume = Mathf.Clamp01(volume) * 0.35f;
            }
        }

        public void StartMusic()
        {
            AudioClip clip = backgroundMusicClip != null ? backgroundMusicClip : _procMusic;
            if (clip != null && !_musicSource.isPlaying)
            {
                _musicSource.clip = clip;
                _musicSource.Play();
            }
        }

        public void PlayClick() => PlaySfx(buttonClickClip != null ? buttonClickClip : _procClick, 0.55f);
        public void PlayCoin() => PlaySfx(coinPickupClip != null ? coinPickupClip : _procCoin, 0.7f);
        public void PlayJump() => PlaySfx(jumpClip != null ? jumpClip : _procJump, 0.55f);
        public void PlayMissionComplete() => PlaySfx(missionCompleteClip != null ? missionCompleteClip : _procVictory, 0.8f);
        public void PlayVehicleEnter() => PlaySfx(vehicleEnterClip != null ? vehicleEnterClip : _procEnter, 0.65f);
        public void PlayBump() => PlaySfx(bumpClip != null ? bumpClip : _procBump, 0.5f);

        private void PlaySfx(AudioClip clip, float volume)
        {
            if (clip != null && _sfxSource != null)
            {
                _sfxSource.PlayOneShot(clip, volume);
            }
        }

        private void BuildProceduralClips()
        {
            _procClick = CreateToneClip("Click", 0.06f, 680f, 880f, false);
            _procCoin = CreateTwoNoteClip("Coin", 0.22f, 987.77f, 1318.51f);
            _procJump = CreateToneClip("Jump", 0.16f, 260f, 540f, false);
            _procEnter = CreateTwoNoteClip("EnterVehicle", 0.18f, 340f, 510f);
            _procBump = CreateToneClip("Bump", 0.12f, 160f, 70f, true);
            _procVictory = CreateVictoryFanfare();
            _procMusic = CreateCheerfulLoop();
        }

        private AudioClip CreateToneClip(string clipName, float duration, float startFreq, float endFreq, bool noiseMix)
        {
            int sampleRate = 22050;
            int samples = Mathf.Max(1, Mathf.RoundToInt(sampleRate * duration));
            float[] data = new float[samples];
            float phase = 0f;

            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / samples;
                float freq = Mathf.Lerp(startFreq, endFreq, t);
                phase += 2f * Mathf.PI * freq / sampleRate;
                float env = (1f - t) * Mathf.Sin(Mathf.Min(t * 20f, 1f) * Mathf.PI * 0.5f);
                float wave = Mathf.Sin(phase);
                if (noiseMix)
                {
                    wave = wave * 0.6f + (Random.value * 2f - 1f) * 0.4f;
                }
                data[i] = wave * env * 0.5f;
            }

            AudioClip clip = AudioClip.Create(clipName, samples, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip CreateTwoNoteClip(string clipName, float duration, float freqA, float freqB)
        {
            int sampleRate = 22050;
            int samples = Mathf.RoundToInt(sampleRate * duration);
            float[] data = new float[samples];
            int half = samples / 2;
            float phase = 0f;

            for (int i = 0; i < samples; i++)
            {
                float freq = i < half ? freqA : freqB;
                phase += 2f * Mathf.PI * freq / sampleRate;
                float localT = (float)(i % half) / half;
                float env = 1f - localT * 0.85f;
                data[i] = Mathf.Sin(phase) * env * 0.45f;
            }

            AudioClip clip = AudioClip.Create(clipName, samples, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip CreateVictoryFanfare()
        {
            float[] notes = { 523.25f, 659.25f, 783.99f, 1046.50f };
            int sampleRate = 22050;
            float noteDur = 0.14f;
            int perNote = Mathf.RoundToInt(sampleRate * noteDur);
            float[] data = new float[perNote * notes.Length];

            for (int n = 0; n < notes.Length; n++)
            {
                float phase = 0f;
                for (int i = 0; i < perNote; i++)
                {
                    float t = (float)i / perNote;
                    phase += 2f * Mathf.PI * notes[n] / sampleRate;
                    float env = 1f - t * 0.7f;
                    data[n * perNote + i] = (Mathf.Sin(phase) * 0.7f + Mathf.Sin(phase * 2f) * 0.2f) * env * 0.45f;
                }
            }

            AudioClip clip = AudioClip.Create("Victory", data.Length, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip CreateCheerfulLoop()
        {
            // Gentle upbeat 8-bar cartoon pentatonic melody loop
            float[] melody = { 523.25f, 659.25f, 783.99f, 659.25f, 587.33f, 698.46f, 880.00f, 783.99f };
            float[] bass = { 130.81f, 130.81f, 164.81f, 164.81f, 146.83f, 146.83f, 196.00f, 196.00f };
            int sampleRate = 22050;
            float beatDur = 0.35f;
            int samplesPerBeat = Mathf.RoundToInt(sampleRate * beatDur);
            float[] data = new float[samplesPerBeat * melody.Length];

            float phaseM = 0f;
            float phaseB = 0f;
            for (int b = 0; b < melody.Length; b++)
            {
                for (int i = 0; i < samplesPerBeat; i++)
                {
                    float t = (float)i / samplesPerBeat;
                    phaseM += 2f * Mathf.PI * melody[b] / sampleRate;
                    phaseB += 2f * Mathf.PI * bass[b] / sampleRate;
                    float env = Mathf.Sin(t * Mathf.PI);
                    float sample = Mathf.Sin(phaseM) * env * 0.14f + Mathf.Sin(phaseB) * 0.10f;
                    data[b * samplesPerBeat + i] = sample;
                }
            }

            AudioClip clip = AudioClip.Create("CartoonTheme", data.Length, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
