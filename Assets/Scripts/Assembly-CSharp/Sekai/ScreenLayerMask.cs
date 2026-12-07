using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	public class ScreenLayerMask : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.SerializeField]
		private float weight;

		private global::UnityEngine.Material mat;

		private global::UnityEngine.UI.Mask mask;

		public float Weight
		{
			get
			{
				return weight;
			}
			set
			{
				global::UnityEngine.UI.Mask mask = this.mask;
				weight = value;
				mask.GetModifiedMaterial(mat).SetFloat(ShaderPropertyID.WEIGHT_ID, weight);
			}
		}

		private void Awake()
		{
			UpdateMaterial();
		}

		public void UpdateMaterial()
		{
			mat = GetComponent<global::UnityEngine.UI.RawImage>().material;
			mask = GetComponent<global::UnityEngine.UI.Mask>();
		}

		public void UpdateMaterial(global::UnityEngine.Material material)
		{
			mat = material;
			mask = GetComponent<global::UnityEngine.UI.Mask>();
		}
	}
}
