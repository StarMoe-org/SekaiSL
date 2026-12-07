using System;
using System.Collections.Generic;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiGateCharacterVisitCountRate
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("characterCount1SpawnRate")]
		public float characterCount1SpawnRate;

		[global::MessagePack.KeyAttribute("characterCount2SpawnRate")]
		public float characterCount2SpawnRate;

		[global::MessagePack.KeyAttribute("characterCount3SpawnRate")]
		public float characterCount3SpawnRate;

		[global::MessagePack.KeyAttribute("characterCount4SpawnRate")]
		public float characterCount4SpawnRate;

		[global::MessagePack.KeyAttribute("characterCount5SpawnRate")]
		public float characterCount5SpawnRate;

		[global::MessagePack.IgnoreMemberAttribute]
		public int VisitCharacterCount
		{
			get
			{
				float[] array = new float[5];
				int num = array.Length;
				array[0] = characterCount5SpawnRate;
				array[1] = characterCount4SpawnRate;
				array[2] = characterCount3SpawnRate;
				array[3] = characterCount2SpawnRate;
				array[4] = characterCount1SpawnRate;
				if (num >= 1)
				{
					long num2 = 0L;
					int num3 = 0;
					while (true)
					{
						if ((uint)num == num2)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if (array[(nint)num2] > 0f)
						{
							break;
						}
						if (num2 + 1L < num)
						{
							num2++;
							num3++;
							continue;
						}
						return 0;
					}
					return num - num3;
				}
				return 0;
			}
		}

		[global::MessagePack.IgnoreMemberAttribute]
		public global::System.Collections.Generic.Dictionary<int, float> CharacterVisitCountRateDictionary
		{
			get
			{
				global::System.Collections.Generic.Dictionary<int, float> dictionary = new global::System.Collections.Generic.Dictionary<int, float>();
				dictionary.Add(1, characterCount1SpawnRate);
				dictionary.Add(2, characterCount2SpawnRate);
				dictionary.Add(3, characterCount3SpawnRate);
				dictionary.Add(4, characterCount4SpawnRate);
				dictionary.Add(5, characterCount5SpawnRate);
				return dictionary;
			}
		}
	}
}
