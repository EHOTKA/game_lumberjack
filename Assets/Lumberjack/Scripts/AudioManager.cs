using UnityEngine;

namespace Lumberjack
{
    /// <summary>
    /// Звуковой сервис: единая точка проигрывания эффектов игры.
    /// Звуки шагов и ударов идут от игрока, события спотов — позиционно.
    /// </summary>
    [DefaultExecutionOrder(-90)]
    public class AudioManager : MonoBehaviour
    {
        [SerializeField] private GameSounds sounds;

        private static AudioManager instance;

        private AudioSource footstep;
        private AudioSource chop;
        private AudioSource oneShot;

        public static AudioManager Get()
        {
            if (instance != null)
            {
                return instance;
            }

            instance = FindFirstObjectByType<AudioManager>();
            return instance;
        }

        private void Awake()
        {
            instance = this;

            footstep = CreateSource("Footstep");
            chop = CreateSource("Chop");
            oneShot = CreateSource("OneShot");
        }

        private void OnDestroy()
        {
            if (instance == this) instance = null;
        }

        private AudioSource CreateSource(string sourceName)
        {
            var go = new GameObject(sourceName);
            go.transform.SetParent(transform, false);
            var src = go.AddComponent<AudioSource>();
            src.playOnAwake = false;
            src.spatialBlend = 0f;
            return src;
        }

        public GameSounds Sounds => sounds;

        /// <summary>Задаёт набор звуков, если он не назначен в инспекторе.</summary>
        public void SetSounds(GameSounds set)
        {
            if (sounds == null) sounds = set;
        }

        /// <summary>Шаг игрока: случайный клип на общей громкости шагов.</summary>
        public void PlayFootstep()
        {
            if (sounds == null) return;
            PlayOn(footstep, GameSounds.Pick(sounds.footsteps), sounds.footstepVolume, 0.94f, 1.06f);
        }

        /// <summary>Удар топором по дереву.</summary>
        public void PlayChop(Vector3 position)
        {
            if (sounds == null) return;
            PlayAt(chop, GameSounds.Pick(sounds.chopHits), position, sounds.chopVolume, 0.92f, 1.08f);
        }

        /// <summary>Сдача груза: брёвен на пилораму или досок на прилавок.</summary>
        public void PlayDeposit(Vector3 position)
        {
            if (sounds == null) return;
            PlayAt(oneShot, GameSounds.Pick(sounds.deposit), position, sounds.depositVolume, 0.96f, 1.04f);
        }

        /// <summary>Получение досок или монет.</summary>
        public void PlayReceive(Vector3 position)
        {
            if (sounds == null) return;
            PlayAt(oneShot, GameSounds.Pick(sounds.receive), position, sounds.receiveVolume, 0.96f, 1.04f);
        }

        /// <summary>Проигрывает клип без позиционирования.</summary>
        private void PlayOn(AudioSource source, AudioClip clip, float volume, float pitchMin, float pitchMax)
        {
            if (source == null || clip == null) return;
            source.pitch = UnityEngine.Random.Range(pitchMin, pitchMax);
            source.PlayOneShot(clip, volume);
        }

        /// <summary>Проигрывает клип в мировой точке.</summary>
        private void PlayAt(AudioSource source, AudioClip clip, Vector3 position, float volume, float pitchMin, float pitchMax)
        {
            if (source == null || clip == null) return;
            source.transform.position = position;
            source.pitch = UnityEngine.Random.Range(pitchMin, pitchMax);
            source.PlayOneShot(clip, volume);
        }
    }
}
