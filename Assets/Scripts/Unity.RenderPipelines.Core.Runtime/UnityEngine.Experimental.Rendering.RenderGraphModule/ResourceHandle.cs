namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	internal struct ResourceHandle
	{
		private const uint kValidityMask = 4294901760u;

		private const uint kIndexMask = 65535u;

		internal uint m_Value;

		private static uint s_CurrentValidBit = 65536u;

		private static uint s_SharedResourceValidBit = 2147418112u;

		public int index => (ushort)m_Value;

		public RenderGraphResourceType type { get; private set; }

		public int iType => (int)type;

		internal ResourceHandle(int value, RenderGraphResourceType type, bool shared)
		{
			m_Value = ((!shared) ? s_CurrentValidBit : s_SharedResourceValidBit) | (uint)(value & 0xFFFF);
			this.type = type;
		}

		public static implicit operator int(ResourceHandle handle)
		{
			return (int)(handle.m_Value & 0xFFFF);
		}

		public bool IsValid()
		{
			short num = (short)(ushort)(m_Value >> 16);
			if ((ushort)num << 16 != 0)
			{
				if ((ushort)num << 16 == (int)s_CurrentValidBit)
				{
					return true;
				}
				return (ushort)num << 16 == (int)s_SharedResourceValidBit;
			}
			return false;
		}

		public static void NewFrame(int executionIndex)
		{
			uint num = s_CurrentValidBit;
			s_CurrentValidBit = (uint)((executionIndex & 0xFFFF) * 1522728960) ^ ((uint)executionIndex >> 16 << 16);
			int num2;
			if ((((executionIndex & 0xFFFF) * 1522728960) ^ (int)((uint)executionIndex >> 16 << 16)) != 0)
			{
				if (s_CurrentValidBit != s_SharedResourceValidBit)
				{
					return;
				}
				num2 = 0;
			}
			else
			{
				num2 = 0;
			}
			while (num == (uint)(num2 + 65536))
			{
				num2 += 65536;
			}
			s_CurrentValidBit = (uint)(num2 + 65536);
		}
	}
}
