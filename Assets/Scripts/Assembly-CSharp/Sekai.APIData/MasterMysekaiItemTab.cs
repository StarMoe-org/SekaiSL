using System;
using System.Collections.Generic;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiItemTab : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("mysekaiItemTypes")]
		public global::System.Collections.Generic.List<string> mysekaiItemTypes;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			
			global::System.Collections.Generic.List<string> list = mysekaiItemTypes;
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				if (num >= list.Count)
				{
					return;
				}
				
				
				
				
				
				
				
				list = mysekaiItemTypes;
				num++;
				num2++;
			}
			throw new global::System.IndexOutOfRangeException();
		}
	}
}
