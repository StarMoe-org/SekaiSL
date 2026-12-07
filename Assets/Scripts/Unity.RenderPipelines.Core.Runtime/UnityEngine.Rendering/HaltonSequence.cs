namespace UnityEngine.Rendering
{
	public static class HaltonSequence
	{
		public static float Get(int index, int radix)
		{
			if (index >= 1)
			{
				int num = index;
				float num2 = 0f;
				float num3 = 1f;
				while (true)
				{
					int num4 = num;
					int num5 = radix;
					int num6 = num4;
					if (num5 switch
					{
						0 => 0, 
						-1 => -num6, 
						_ => num6 / num5, 
					} <= 0)
					{
						break;
					}
					int num7 = num;
					int num8 = radix;
					int num9 = num7;
					int num10 = num8 switch
					{
						0 => 0, 
						-1 => -num9, 
						_ => num9 / num8, 
					};
					float num11 = num2;
					float num12 = num3 / (float)radix;
					int num13 = num;
					int num14 = num;
					int num15 = radix;
					int num16 = num14;
					float num17 = num11 + num12 * (float)(num13 - num15 switch
					{
						0 => 0, 
						-1 => -num16, 
						_ => num16 / num15, 
					} * radix);
					num3 /= (float)radix;
					num2 = num17;
					num = num10;
				}
				float num18 = num2;
				float num19 = num3 / (float)radix;
				int num20 = num;
				int num21 = num;
				int num22 = radix;
				int num23 = num21;
				return num18 + num19 * (float)(num20 - num22 switch
				{
					0 => 0, 
					-1 => -num23, 
					_ => num23 / num22, 
				} * radix);
			}
			return 0f;
		}
	}
}
