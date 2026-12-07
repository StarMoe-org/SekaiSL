using System.Runtime.CompilerServices;

namespace UnityEngine.Rendering.Universal
{
	internal struct LayerBatch
	{
		public int startLayerID;

		public int endLayerValue;

		public global::UnityEngine.Rendering.SortingLayerRange layerRange;

		public LightStats lightStats;

		private unsafe fixed int renderTargetIds[4];

		private unsafe fixed bool renderTargetUsed[4];

		public unsafe void InitRTIds(int index)
		{
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				((bool*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref renderTargetUsed[0]))[num] = false;
				int num3 = global::UnityEngine.Shader.PropertyToID($"_LightTexture_{index}_{num2}");
				*(int*)((byte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref renderTargetIds[0]) + num * 4L) = num3;
				if (num * 4L + -12L == 0L)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public unsafe global::UnityEngine.Rendering.RenderTargetIdentifier GetRTId(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.RenderTextureDescriptor desc, int index)
		{
			if (!((bool*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref renderTargetUsed[0]))[index])
			{
				cmd.GetTemporaryRT(*(int*)((byte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref renderTargetIds[0]) + (index & 0x3FFFFFFFFFFFFFFFL) * 4L), desc, global::UnityEngine.FilterMode.Bilinear);
				((bool*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref renderTargetUsed[0]))[index] = true;
			}
			int nameID = *(int*)((byte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref renderTargetIds[0]) + (index & 0x3FFFFFFFFFFFFFFFL) * 4L);
			global::UnityEngine.Rendering.RenderTargetIdentifier renderTargetIdentifier = default;
			return new global::UnityEngine.Rendering.RenderTargetIdentifier(nameID);
		}

		public unsafe void ReleaseRT(global::UnityEngine.Rendering.CommandBuffer cmd)
		{
			long num = 0L;
			long num2 = -16L;
			while (true)
			{
				if (((bool*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref renderTargetUsed[0]))[num])
				{
					cmd.ReleaseTemporaryRT(*(int*)((byte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref renderTargetIds[0]) + (num2 + 16L)));
					((bool*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref renderTargetUsed[0]))[num] = false;
				}
				if (num2 + 4L == 0L)
				{
					break;
				}
				num++;
				num2 += 4L;
			}
		}
	}
}
