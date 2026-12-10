using UnityEngine;

namespace LotusTemple
{
    // Fades between the outdoor sound and the quiet hall sound,
    // depending on how far the player is from the middle of the temple.
    // Put it on the object at the temple centre and drag the two AudioSources into the slots.
    // (The player's camera must have the "MainCamera" tag, which the XR rig already has.)
    public class AmbienceMixer : MonoBehaviour
    {
        [SerializeField] private AudioSource outdoor;
        [SerializeField] private AudioSource hall;
        [SerializeField] private float hallRadius = 15f;     // closer than this = inside the hall
        [SerializeField] private float fadeEndRadius = 26f;  // further than this = fully outdoors
        [SerializeField] private float outdoorVolume = 0.6f;
        [SerializeField] private float outdoorVolumeInside = 0.12f;
        [SerializeField] private float hallVolume = 0.5f;
        [SerializeField] private float fadeSpeed = 1.5f;

        private float outside = 1f; // 0 = in the hall, 1 = outdoors

        private void Update()
        {
            // How far the player is from the temple centre, along the ground.
            Vector3 away = Camera.main.transform.position - transform.position;
            away.y = 0f;

            // 0 inside the hall, 1 outdoors, smoothly in between. Move towards it slowly so the sound fades.
            float target = Mathf.InverseLerp(hallRadius, fadeEndRadius, away.magnitude);
            outside = Mathf.MoveTowards(outside, target, fadeSpeed * Time.deltaTime);

            outdoor.volume = Mathf.Lerp(outdoorVolumeInside, outdoorVolume, outside);
            hall.volume = (1f - outside) * hallVolume;
        }
    }
}
