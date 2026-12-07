using UnityEngine;

namespace Sekai.Core.Live.MaterialController
{
	[global::UnityEngine.ExecuteInEditMode]
	public class BrightnessMaterial : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.RangeAttribute(0f, 2f)]
		[global::UnityEngine.SerializeField]
		public float intensity;

		[global::UnityEngine.SerializeField]
		public global::UnityEngine.Vector4 mainTexST;

		private global::UnityEngine.Renderer renderer;

		private global::UnityEngine.MaterialPropertyBlock propertyBlock;

		private void Awake()
		{
			Setup();
		}

		private void Setup()
		{
			if (renderer == null)
			{
				renderer = GetComponent<global::UnityEngine.Renderer>();
			}
			if (propertyBlock == null)
			{
				propertyBlock = new global::UnityEngine.MaterialPropertyBlock();
			}
		}

		private void Update()
		{
			renderer?.GetPropertyBlock(propertyBlock);
			propertyBlock.SetFloat(global::Sekai.ShaderPropertyID.INTENSITY_ID, intensity);
			propertyBlock.SetVector(global::Sekai.ShaderPropertyID.MAIN_TEX_ST_ID, mainTexST);
			renderer?.SetPropertyBlock(propertyBlock);
		}

		public BrightnessMaterial()
		{
			mainTexST.w = 0f;
			intensity = 0.1f;
			mainTexST.x = 1f;
			mainTexST.y = 1f;
			mainTexST.z = 0f;
		}
	}
}
