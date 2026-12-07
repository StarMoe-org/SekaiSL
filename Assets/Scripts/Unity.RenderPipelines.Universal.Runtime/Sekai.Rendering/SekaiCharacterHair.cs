using UnityEngine;

namespace Sekai.Rendering
{
	[global::UnityEngine.ExecuteAlways]
	public class SekaiCharacterHair : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform headTransform;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector3 offset;

		private static readonly int HeadPositionId = global::UnityEngine.Shader.PropertyToID("_HeadPosition");

		private const string HAIR_SHADOW_KEYWORD = "_HAIR_SHADOW";

		private const string LAMBERT_KEYWORD = "_LAMBERT";

		private global::UnityEngine.Material[] materials;

		public void Setup(global::UnityEngine.Transform headTrans, bool useHairShadow)
		{
			headTransform = headTrans;
			PopulateMaterials();
			global::UnityEngine.Material[] array = materials;
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::UnityEngine.Material material = array[(nint)num];
				if (useHairShadow)
				{
					material.EnableKeyword("_HAIR_SHADOW");
					material.EnableKeyword("_LAMBERT");
				}
				else
				{
					material.DisableKeyword("_HAIR_SHADOW");
					material.DisableKeyword("_LAMBERT");
				}
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private void OnEnable()
		{
			PopulateMaterials();
		}

		private void PopulateMaterials()
		{
			materials = GetComponent<global::UnityEngine.Renderer>().sharedMaterials;
		}

		public void OnUpdate()
		{
			if (!headTransform)
			{
				return;
			}
			global::UnityEngine.Vector3 vector = headTransform.TransformPoint(offset);
			global::UnityEngine.Material[] array = materials;
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				array[(nint)num].SetVector(HeadPositionId, new global::UnityEngine.Vector4
				{
					x = vector.x,
					y = vector.y,
					z = vector.z
				});
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private void OnDrawGizmos()
		{
			if ((bool)headTransform)
			{
				global::UnityEngine.Gizmos.DrawWireSphere(headTransform.TransformPoint(offset), 0.02f);
			}
		}
	}
}
