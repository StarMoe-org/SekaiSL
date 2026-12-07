using Sekai.Core.Rendering;
using UnityEngine;

namespace Sekai
{
	[global::UnityEngine.ExecuteAlways]
	public class SekaiGlobalSpotLight : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color outerColor = new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		};

		[global::UnityEngine.SerializeField]
		private float radiusNear = 999f;

		[global::UnityEngine.SerializeField]
		private float radiusFar = 1000f;

		public global::UnityEngine.Color OuterColor
		{
			get
			{
				return outerColor;
			}
			set
			{
				outerColor = value;
			}
		}

		public float RadiusNear
		{
			get
			{
				return radiusNear;
			}
			set
			{
				radiusNear = value;
			}
		}

		public float RadiusFar
		{
			get
			{
				return radiusFar;
			}
			set
			{
				radiusFar = value;
			}
		}

		public void SetEnabled(bool isEnable)
		{
			gameObject.SetActive(isEnable);
			global::Sekai.Core.Rendering.RenderUtility.SetGlobalSpotLightEnabled(isEnable);
		}

		public bool CheckInsideOnHorizontal(global::UnityEngine.Vector3 pos)
		{
			if (gameObject.activeInHierarchy)
			{
				global::UnityEngine.Vector3 position = transform.position;
				float num = radiusFar;
				return (pos.z - position.z) * (pos.z - position.z) + ((pos.x - position.x) * (pos.x - position.x) + 0f) <= num * num;
			}
			return true;
		}

		public void Reset()
		{
			outerColor = new global::UnityEngine.Color
			{
				r = 1f,
				g = 1f,
				b = 1f,
				a = 1f
			};
			radiusNear = 999f;
			radiusFar = 1000f;
			transform.position = global::UnityEngine.Vector3.zero;
		}

		private void Update()
		{
			int sEKAI_GLOBAL_SPOT_LIGHT_POS_ID = ShaderPropertyID.SEKAI_GLOBAL_SPOT_LIGHT_POS_ID;
			global::UnityEngine.Vector3 position = transform.position;
			global::UnityEngine.Shader.SetGlobalVector(sEKAI_GLOBAL_SPOT_LIGHT_POS_ID, new global::UnityEngine.Vector4
			{
				x = position.x,
				y = position.y,
				z = position.z
			});
			global::UnityEngine.Shader.SetGlobalColor(ShaderPropertyID.SEKAI_GLOBAL_SPOT_LIGHT_COLOR_ID, outerColor);
			float num = radiusNear;
			global::UnityEngine.Shader.SetGlobalFloat(ShaderPropertyID.SEKAI_GLOBAL_SPOT_LIGHT_RADIUS_NEAR_ID, num * num);
			float num2 = radiusFar;
			global::UnityEngine.Shader.SetGlobalFloat(ShaderPropertyID.SEKAI_GLOBAL_SPOT_LIGHT_RADIUS_FAR_ID, num2 * num2);
		}
	}
}
