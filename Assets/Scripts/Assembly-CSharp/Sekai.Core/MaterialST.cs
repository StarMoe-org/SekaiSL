using UnityEngine;

namespace Sekai.Core
{
	[global::UnityEngine.ExecuteInEditMode]
	public class MaterialST : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		public float tilingX;

		[global::UnityEngine.SerializeField]
		public float tilingY;

		[global::UnityEngine.SerializeField]
		public float offsetX;

		[global::UnityEngine.SerializeField]
		public float offsetY;

		private global::UnityEngine.Renderer renderer;

		private global::UnityEngine.MaterialPropertyBlock materialProperty;

		private void LateUpdate()
		{
			if (materialProperty == null)
			{
				materialProperty = new global::UnityEngine.MaterialPropertyBlock();
			}
			if (renderer == null)
			{
				renderer = GetComponent<global::UnityEngine.Renderer>();
			}
			if (renderer != null)
			{
				renderer.GetPropertyBlock(materialProperty);
				global::UnityEngine.MaterialPropertyBlock materialPropertyBlock = materialProperty;
				float z = offsetX;
				float w = offsetY;
				float x = tilingX;
				float y = tilingY;
				materialPropertyBlock.SetVector(global::Sekai.ShaderPropertyID.MAIN_TEX_ST_ID, new global::UnityEngine.Vector4
				{
					x = x,
					y = y,
					z = z,
					w = w
				});
				renderer.SetPropertyBlock(materialProperty);
			}
		}
	}
}
