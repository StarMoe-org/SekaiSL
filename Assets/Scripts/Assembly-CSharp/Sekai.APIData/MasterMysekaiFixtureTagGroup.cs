using System.Collections.Generic;
using CP;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiFixtureTagGroup : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("mysekaiFixtureTagId1")]
		public int mysekaiFixtureTagId1;

		[global::MessagePack.KeyAttribute("mysekaiFixtureTagId2")]
		public int mysekaiFixtureTagId2;

		[global::MessagePack.KeyAttribute("mysekaiFixtureTagId3")]
		public int mysekaiFixtureTagId3;

		[global::MessagePack.KeyAttribute("mysekaiFixtureTagId4")]
		public int mysekaiFixtureTagId4;

		[global::MessagePack.KeyAttribute("mysekaiFixtureTagId5")]
		public int mysekaiFixtureTagId5;

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}

		public int[] GetFixtureTagIds()
		{
			global::System.Collections.Generic.List<int> list = new global::System.Collections.Generic.List<int>();
			int num = mysekaiFixtureTagId1;
			if (num != 0)
			{
				list.Add(num);
			}
			int num2 = mysekaiFixtureTagId2;
			if (num2 != 0)
			{
				list.Add(num2);
			}
			int num3 = mysekaiFixtureTagId3;
			if (num3 != 0)
			{
				list.Add(num3);
			}
			int num4 = mysekaiFixtureTagId4;
			if (num4 != 0)
			{
				list.Add(num4);
			}
			int num5 = mysekaiFixtureTagId5;
			if (num5 != 0)
			{
				list.Add(num5);
			}
			return list.ToArray();
		}

		public MasterMysekaiFixtureTag[] GetFixtureTags()
		{
			global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiFixtureTag> list = new global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiFixtureTag>();
			if (mysekaiFixtureTagId1 != 0)
			{
				list.Add(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureTag(mysekaiFixtureTagId1));
			}
			if (mysekaiFixtureTagId2 != 0)
			{
				list.Add(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureTag(mysekaiFixtureTagId2));
			}
			if (mysekaiFixtureTagId3 != 0)
			{
				list.Add(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureTag(mysekaiFixtureTagId3));
			}
			if (mysekaiFixtureTagId4 != 0)
			{
				list.Add(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureTag(mysekaiFixtureTagId4));
			}
			if (mysekaiFixtureTagId5 != 0)
			{
				list.Add(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureTag(mysekaiFixtureTagId5));
			}
			return list.ToArray();
		}

		public string[] GetFixtureTagNames()
		{
			int[] array = new int[5];
			int num = array.Length;
			array[0] = mysekaiFixtureTagId1;
			array[1] = mysekaiFixtureTagId2;
			array[2] = mysekaiFixtureTagId3;
			array[3] = mysekaiFixtureTagId4;
			array[4] = mysekaiFixtureTagId5;
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			if (array.Length >= 1)
			{
				long num2 = 0L;
				while (true)
				{
					int num3 = array[(nint)num2];
					if (num3 != 0)
					{
						MasterMysekaiFixtureTag mysekaiFixtureTag = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureTag(num3);
						if (mysekaiFixtureTag != null)
						{
							list.Add(mysekaiFixtureTag.name);
						}
					}
					if (num2 + 1L >= array.Length)
					{
						break;
					}
					num2++;
				}
				return list.ToArray();
			}
			return list.ToArray();
		}
	}
}
