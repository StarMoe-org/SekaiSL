using UnityEngine.Rendering;

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	public struct ComputeBufferDesc
	{
		public int count;

		public int stride;

		public global::UnityEngine.ComputeBufferType type;

		public string name;

		public ComputeBufferDesc(int count, int stride)
		{
			this = default;
			this.count = count;
			this.stride = stride;
		}

		public ComputeBufferDesc(int count, int stride, global::UnityEngine.ComputeBufferType type)
		{
			this = default;
			this.count = count;
			this.stride = stride;
			this.type = type;
		}

		public override int GetHashCode()
		{
			global::UnityEngine.Rendering.HashFNV1A32 hashFNV1A = global::UnityEngine.Rendering.HashFNV1A32.Create();
			int num = count;
			int num2 = stride;
			global::UnityEngine.ComputeBufferType computeBufferType = type;
			return (((((num ^ hashFNV1A.value) * 16777619) ^ num2) * 16777619) ^ (int)computeBufferType) * 16777619;
		}
	}
}
