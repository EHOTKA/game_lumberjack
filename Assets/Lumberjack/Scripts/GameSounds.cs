using UnityEngine;

namespace Lumberjack
{
    /// <summary>
    /// Звуки игры. Клипы задаются в инспекторе; если слот не заполнен,
    /// звук просто не проигрывается.
    /// </summary>
    [CreateAssetMenu(fileName = "GameSounds", menuName = "Lumberjack/Game Sounds")]
    public class GameSounds : ScriptableObject
    {
        [Header("Шаги")]
        [Tooltip("Звуки шагов. Проигрываются по очереди со случайным выбором")]
        public AudioClip[] footsteps = new AudioClip[0];
        [Range(0f, 1f)] public float footstepVolume = 0.35f;

        [Header("Удар по дереву")]
        public AudioClip[] chopHits = new AudioClip[0];
        [Range(0f, 1f)] public float chopVolume = 0.8f;

        [Header("Сдача")]
        [Tooltip("Звук при сдаче груза: брёвен на пилораму или досок на прилавок")]
        public AudioClip[] deposit = new AudioClip[0];
        [Range(0f, 1f)] public float depositVolume = 0.7f;

        [Header("Получение")]
        [Tooltip("Звук при подборе досок или монет")]
        public AudioClip[] receive = new AudioClip[0];
        [Range(0f, 1f)] public float receiveVolume = 0.7f;

        /// <summary>Случайный клип из набора, либо null.</summary>
        public static AudioClip Pick(AudioClip[] clips)
        {
            if (clips == null || clips.Length == 0)
            {
                return null;
            }

            for (int i = 0; i < clips.Length; i++)
            {
                if (clips[i] != null)
                {
                    return clips[Random.Range(0, clips.Length)];
                }
            }

            return null;
        }
    }
}
