using UnityEngine;

namespace LotusTemple
{
    /// <summary>
    /// Slowly slides the water's ripple texture so the pools shimmer instead of looking frozen.
    /// Put it on the object that has the water material. Cheap: it only changes one material value.
    /// </summary>
    [RequireComponent(typeof(Renderer))]
    public class WaterScroll : MonoBehaviour
    {
        [SerializeField] private Vector2 speed = new Vector2(0.006f, 0.003f);
        private Material runtimeMaterial;
        private Vector4 scaleOffset;
        private Vector2 offset;
        private static readonly int BaseMapSt = Shader.PropertyToID("_BaseMap_ST");

        private void Start()
        {
            runtimeMaterial = GetComponent<Renderer>().material; // an instance, so the shared asset is never changed
            scaleOffset = runtimeMaterial.GetVector(BaseMapSt);
            if (scaleOffset.x == 0f && scaleOffset.y == 0f) scaleOffset = new Vector4(1f, 1f, 0f, 0f);
        }

        private void Update()
        {
            offset += speed * Time.deltaTime;
            offset.x = Mathf.Repeat(offset.x, 1f);
            offset.y = Mathf.Repeat(offset.y, 1f);
            runtimeMaterial.SetVector(BaseMapSt, new Vector4(scaleOffset.x, scaleOffset.y, offset.x, offset.y));
        }
    }
}
