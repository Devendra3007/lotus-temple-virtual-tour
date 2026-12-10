using UnityEngine;

namespace LotusTemple
{
    // Slowly slides the water texture so the pools shimmer instead of looking frozen.
    // Put it on the object that has the water material.
    public class WaterScroll : MonoBehaviour
    {
        [SerializeField] private Vector2 speed = new Vector2(0.006f, 0.003f);

        private Material water;

        private void Start()
        {
            water = GetComponent<Renderer>().material; // our own copy, so the shared material is not changed
        }

        private void Update()
        {
            water.mainTextureOffset += speed * Time.deltaTime; // move the texture a tiny bit every frame
        }
    }
}
