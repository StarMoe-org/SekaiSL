using System;
using UnityEngine;

namespace Sekai
{
	[global::UnityEngine.ExecuteInEditMode]
	public class SekaiDirectionalLight : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private SekaiCharacterDirectionalLight characterDirectionalLightData;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color shadowColor = new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		};

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.SerializeField]
		private float shadowThreshold = 13f / 32f;

		public SekaiCharacterDirectionalLight CharacterDirectionalLightData => characterDirectionalLightData;

		public void Reset()
		{
			transform.localEulerAngles = new global::UnityEngine.Vector3
			{
				x = -45f,
				y = 60f
			};
		}

		private void Start()
		{
			if (characterDirectionalLightData != null)
			{
				characterDirectionalLightData.Initialize();
			}
		}

		private void Update()
		{
			global::UnityEngine.Vector3 forward = transform.forward;
			global::UnityEngine.Shader.SetGlobalVector("_WorldSpaceLightPos0", new global::UnityEngine.Vector4
			{
				x = forward.x,
				y = forward.y,
				z = forward.z
			});
			global::UnityEngine.Shader.SetGlobalVector("_SekaiDirectionalLight", new global::UnityEngine.Vector4
			{
				x = forward.x,
				y = forward.y,
				z = forward.z
			});
			global::UnityEngine.Shader.SetGlobalColor("_SekaiShadowColor", shadowColor);
			global::UnityEngine.Shader.SetGlobalFloat("_SekaiShadowThreshold", shadowThreshold);
			if (characterDirectionalLightData != null && characterDirectionalLightData is null)
			{
				throw new global::System.NullReferenceException();
			}
		}

		private void OnDrawGizmos()
		{
			global::UnityEngine.Color color = global::UnityEngine.Gizmos.color;
			global::UnityEngine.Gizmos.color = new global::UnityEngine.Color
			{
				r = 1f,
				g = 235f / 255f,
				b = 4f / 255f,
				a = 1f
			};
			global::UnityEngine.Vector3 position = transform.position;
			float x = global::UnityEngine.Vector3.one.x;
			float y = global::UnityEngine.Vector3.one.y;
			float z = global::UnityEngine.Vector3.one.z;
			global::UnityEngine.Gizmos.DrawCube(position, new global::UnityEngine.Vector3
			{
				x = x * 0.2f,
				y = y * 0.2f,
				z = z * 0.2f
			});
			global::UnityEngine.Vector3 position2 = transform.position;
			global::UnityEngine.Vector3 forward = transform.forward;
			global::UnityEngine.Vector3 forward2 = transform.forward;
			global::UnityEngine.Gizmos.DrawRay(new global::UnityEngine.Vector3
			{
				x = position2.x - forward.x * 0.1f,
				y = position2.y - forward.y * 0.1f,
				z = position2.z - forward.z * 0.1f
			}, new global::UnityEngine.Vector3
			{
				x = forward2.x * -2f,
				y = forward2.y * -2f,
				z = forward2.z * -2f
			});
			global::UnityEngine.Vector3 position3 = transform.position;
			global::UnityEngine.Vector3 up = transform.up;
			global::UnityEngine.Vector3 right = transform.right;
			global::UnityEngine.Vector3 forward3 = transform.forward;
			global::UnityEngine.Vector3 forward4 = transform.forward;
			global::UnityEngine.Gizmos.DrawRay(new global::UnityEngine.Vector3
			{
				x = position3.x + (up.x + right.x - forward3.x) * 0.1f,
				y = position3.y + (up.y + right.y - forward3.y) * 0.1f,
				z = position3.z + (up.z + right.z - forward3.z) * 0.1f
			}, new global::UnityEngine.Vector3
			{
				x = forward4.x * -2f,
				y = forward4.y * -2f,
				z = forward4.z * -2f
			});
			global::UnityEngine.Vector3 position4 = transform.position;
			global::UnityEngine.Vector3 up2 = transform.up;
			global::UnityEngine.Vector3 right2 = transform.right;
			global::UnityEngine.Vector3 forward5 = transform.forward;
			global::UnityEngine.Vector3 forward6 = transform.forward;
			global::UnityEngine.Gizmos.DrawRay(new global::UnityEngine.Vector3
			{
				x = position4.x + (up2.x - right2.x - forward5.x) * 0.1f,
				y = position4.y + (up2.y - right2.y - forward5.y) * 0.1f,
				z = position4.z + (up2.z - right2.z - forward5.z) * 0.1f
			}, new global::UnityEngine.Vector3
			{
				x = forward6.x * -2f,
				y = forward6.y * -2f,
				z = forward6.z * -2f
			});
			global::UnityEngine.Vector3 position5 = transform.position;
			global::UnityEngine.Vector3 up3 = transform.up;
			global::UnityEngine.Vector3 right3 = transform.right;
			global::UnityEngine.Vector3 forward7 = transform.forward;
			global::UnityEngine.Vector3 forward8 = transform.forward;
			global::UnityEngine.Gizmos.DrawRay(new global::UnityEngine.Vector3
			{
				x = position5.x + (right3.x - up3.x - forward7.x) * 0.1f,
				y = position5.y + (right3.y - up3.y - forward7.y) * 0.1f,
				z = position5.z + (right3.z - up3.z - forward7.z) * 0.1f
			}, new global::UnityEngine.Vector3
			{
				x = forward8.x * -2f,
				y = forward8.y * -2f,
				z = forward8.z * -2f
			});
			global::UnityEngine.Vector3 position6 = transform.position;
			global::UnityEngine.Vector3 up4 = transform.up;
			global::UnityEngine.Vector3 right4 = transform.right;
			global::UnityEngine.Vector3 forward9 = transform.forward;
			global::UnityEngine.Vector3 forward10 = transform.forward;
			global::UnityEngine.Gizmos.DrawRay(new global::UnityEngine.Vector3
			{
				x = position6.x + (-up4.x - right4.x - forward9.x) * 0.1f,
				y = position6.y + (-up4.y - right4.y - forward9.y) * 0.1f,
				z = position6.z + (-up4.z - right4.z - forward9.z) * 0.1f
			}, new global::UnityEngine.Vector3
			{
				x = forward10.x * -2f,
				y = forward10.y * -2f,
				z = forward10.z * -2f
			});
			global::UnityEngine.Gizmos.color = color;
		}
	}
}
