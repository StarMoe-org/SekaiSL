using System;
using System.Collections.Generic;
using UnityEngine;

namespace Coffee.UIParticleExtensions
{
	internal static class ListExtensions
	{
		public static bool SequenceEqualFast(this global::System.Collections.Generic.List<bool> self, global::System.Collections.Generic.List<bool> value)
		{
			int count = self.Count;
			if (count == value.Count)
			{
				if (count >= 1)
				{
					int num = 0;
					bool flag;
					bool flag2;
					while (true)
					{
						flag = self[num];
						flag2 = value[num];
						if (flag != flag2)
						{
							break;
						}
						if (num + 1 < self.Count)
						{
							num++;
							continue;
						}
						return flag == flag2;
					}
					return flag == flag2;
				}
				return true;
			}
			return false;
		}

		public static int CountFast(this global::System.Collections.Generic.List<bool> self)
		{
			if (self.Count >= 1)
			{
				int num = 0;
				int num2 = 0;
				bool flag;
				while (true)
				{
					flag = self[num];
					if (num + 1 >= self.Count)
					{
						break;
					}
					num++;
					num2 += (flag ? 1 : 0);
				}
				return num2 + (flag ? 1 : 0);
			}
			return 0;
		}

		public static bool AnyFast<T>(this global::System.Collections.Generic.List<T> self) where T : UnityEngine.Object
		{
			int count = self.Count;
			if (count < 1)
			{
				return count > 0;
			}
			bool result = count > 0;
			int num = 0;
			int count2;
			while (true)
			{
				if ((bool)self[num])
				{
					return result;
				}
				count2 = self.Count;
				if (num + 1 >= count2)
				{
					break;
				}
				int num2 = num + 1;
				result = num + 1 < count2;
				num = num2;
			}
			return num + 1 < count2;
		}

		public static bool AnyFast<T>(this global::System.Collections.Generic.List<T> self, global::System.Predicate<T> predicate) where T : UnityEngine.Object
		{
			int count = self.Count;
			if (count < 1)
			{
				return count > 0;
			}
			bool result = count > 0;
			int num = 0;
			int count2;
			while (true)
			{
				if ((bool)self[num] && predicate(self[num]))
				{
					return result;
				}
				count2 = self.Count;
				if (num + 1 >= count2)
				{
					break;
				}
				int num2 = num + 1;
				result = num + 1 < count2;
				num = num2;
			}
			return num + 1 < count2;
		}
	}
}
