using UnityEngine;

namespace LotusTemple
{
    /// <summary>
    /// Cross-fades between the outdoor ambience (wind, leaves, birds) and the quiet hall tone
    /// depending on how far the player's head is from the middle of the temple.
    /// Put it on any object, assign the two AudioSources, and leave "listener" empty to use the main camera.
    /// </summary>
    public class AmbienceMixer : MonoBehaviour
    {
        [SerializeField] private AudioSource outdoor;
        [SerializeField] private AudioSource hall;
        [SerializeField] private Transform listener;
        [Tooltip("Inside this distance from the temple centre you are in the hall.")]
        [SerializeField] private float hallRadius = 15f;
        [Tooltip("Outside this distance the hall tone is silent and the outdoor sound is at full volume.")]
        [SerializeField] private float fadeEndRadius = 26f;
        [SerializeField] private float outdoorVolume = 0.6f;
        [SerializeField] private float outdoorVolumeInside = 0.12f;
        [SerializeField] private float hallVolume = 0.5f;
        [SerializeField] private float fadeSpeed = 1.5f;

        private float blend = 1f; // 1 = fully outside, 0 = fully inside

        private void Start()
        {
            if (listener == null && Camera.main != null) listener = Camera.main.transform;
            foreach (var src in new[] { outdoor, hall })
            {
                if (src == null) continue;
                src.loop = true;
                src.spatialBlend = 0f;
                if (!src.isPlaying) src.Play();
            }
        }

        private void Update()
        {
            if (listener == null)
            {
                if (Camera.main == null) return;
                listener = Camera.main.transform;
            }

            Vector3 d = listener.position - transform.position;
            d.y = 0f;
            float target = Mathf.InverseLerp(hallRadius, fadeEndRadius, d.magnitude);
            blend = Mathf.MoveTowards(blend, target, fadeSpeed * Time.deltaTime);
            float t = Mathf.SmoothStep(0f, 1f, blend);

            if (outdoor != null) outdoor.volume = Mathf.Lerp(outdoorVolumeInside, outdoorVolume, t);
            if (hall != null) hall.volume = (1f - t) * hallVolume;
        }
    }
}
