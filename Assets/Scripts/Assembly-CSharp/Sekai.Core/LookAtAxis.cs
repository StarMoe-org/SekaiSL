using Sekai.Core.Rendering;
using UnityEngine;
using UnityEngine.Rendering;

namespace Sekai.Core
{
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.Renderer))]
	[global::UnityEngine.ExecuteInEditMode]
	public class LookAtAxis : global::UnityEngine.MonoBehaviour
	{
		public enum Axis
		{
			X,
			Y,
			Z
		}

		[global::UnityEngine.SerializeField]
		public Axis axis = Axis.Y;

		private void OnEnable()
		{
			global::UnityEngine.Rendering.RenderPipelineManager.beginCameraRendering += UpdateCamera;
		}

		private void OnDisable()
		{
			global::UnityEngine.Rendering.RenderPipelineManager.beginCameraRendering -= UpdateCamera;
		}

		private void UpdateCamera(global::UnityEngine.Rendering.ScriptableRenderContext context, global::UnityEngine.Camera camera)
		{
			if (!(global::Sekai.Core.Rendering.RenderConfig.lookAtTargetCamera != null) || !(global::Sekai.Core.Rendering.RenderConfig.lookAtTargetCamera != camera))
			{
				global::UnityEngine.Vector3 position = transform.position;
				global::UnityEngine.Vector3 position2 = camera.transform.position;
				global::UnityEngine.Quaternion quaternion = global::UnityEngine.Quaternion.LookRotation(upwards: global::UnityEngine.Vector3.up, forward: new global::UnityEngine.Vector3
				{
					x = position.x - position2.x,
					y = position.y - position2.y,
					z = position.z - position2.z
				});
				float w;
				float z2;
				float y2;
				float x2;
				if (transform.parent == null)
				{
					float x = quaternion.x;
					float y = quaternion.y;
					float z = quaternion.z;
					w = quaternion.w;
					z2 = z;
					y2 = y;
					x2 = x;
				}
				else
				{
					global::UnityEngine.Quaternion quaternion2 = global::UnityEngine.Quaternion.Inverse(transform.parent.rotation);
					float num = quaternion.z * quaternion2.y + (quaternion.x * quaternion2.w + quaternion.w * quaternion2.x) - quaternion.y * quaternion2.z;
					float num2 = quaternion.x * quaternion2.z + (quaternion.y * quaternion2.w + quaternion.w * quaternion2.y) - quaternion.z * quaternion2.x;
					float num3 = quaternion.y * quaternion2.x + (quaternion.z * quaternion2.w + quaternion.w * quaternion2.z) - quaternion.x * quaternion2.y;
					w = quaternion.w * quaternion2.w - quaternion.x * quaternion2.x - quaternion.y * quaternion2.y - quaternion.z * quaternion2.z;
					z2 = num3;
					y2 = num2;
					x2 = num;
				}
				global::UnityEngine.Vector3 vector = new global::UnityEngine.Quaternion
				{
					x = x2,
					y = y2,
					z = z2,
					w = w
				}.eulerAngles;
				global::UnityEngine.Vector3 vector2 = vector;
				float z3;
				float y3;
				float x4;
				switch (axis)
				{
				default:
				{
					float x5 = vector2.x;
					float y5 = vector2.y;
					z3 = vector2.z;
					y3 = y5;
					x4 = x5;
					break;
				}
				case Axis.Z:
					z3 = vector2.z;
					y3 = 0f;
					x4 = 0f;
					break;
				case Axis.Y:
				{
					float y4 = vector2.y;
					z3 = 0f;
					y3 = y4;
					x4 = 0f;
					break;
				}
				case Axis.X:
				{
					float x3 = vector2.x;
					z3 = 0f;
					y3 = 0f;
					x4 = x3;
					break;
				}
				}
				transform.localEulerAngles = new global::UnityEngine.Vector3
				{
					x = x4,
					y = y3,
					z = z3
				};
			}
		}
	}
}
