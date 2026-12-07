using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace Sekai.Mysekai.Rendering
{
	public static class MysekaiCommandBufferExtension
	{
		public static void SetGlobalFloatSafe(this global::UnityEngine.Rendering.CommandBuffer cmd, int nameId, float value, float zeroValueThreshold = 0.001f)
		{
			cmd.SetGlobalFloat(nameId, (!(global::System.Math.Abs(value) < zeroValueThreshold)) ? value : 0f);
		}

		public static void SetGlobalColorSafe(this global::UnityEngine.Rendering.CommandBuffer cmd, int nameId, global::UnityEngine.Color value, float zeroValueThreshold = 0.001f)
		{
			cmd.SetGlobalColor(nameId, new global::UnityEngine.Color
			{
				r = ((!(global::System.Math.Abs(value.r) < zeroValueThreshold)) ? value.r : 0f),
				g = ((!(global::System.Math.Abs(value.g) < zeroValueThreshold)) ? value.g : 0f),
				b = ((!(global::System.Math.Abs(value.b) < zeroValueThreshold)) ? value.b : 0f),
				a = ((!(global::System.Math.Abs(value.a) < zeroValueThreshold)) ? value.a : 0f)
			});
		}

		public static void SetGlobalVectorSafe(this global::UnityEngine.Rendering.CommandBuffer cmd, int nameId, global::UnityEngine.Vector4 value, float zeroValueThreshold = 0.001f)
		{
			cmd.SetGlobalVector(nameId, new global::UnityEngine.Vector4
			{
				x = ((!(global::System.Math.Abs(value.x) < zeroValueThreshold)) ? value.x : 0f),
				y = ((!(global::System.Math.Abs(value.y) < zeroValueThreshold)) ? value.y : 0f),
				z = ((!(global::System.Math.Abs(value.z) < zeroValueThreshold)) ? value.z : 0f),
				w = ((!(global::System.Math.Abs(value.w) < zeroValueThreshold)) ? value.w : 0f)
			});
		}
	}
}
