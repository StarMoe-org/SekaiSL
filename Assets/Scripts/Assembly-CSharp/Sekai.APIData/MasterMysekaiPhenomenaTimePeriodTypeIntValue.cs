using System;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiPhenomenaTimePeriodTypeIntValue : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("mysekaiPhenomenaTimePeriodType")]
		public string mysekaiPhenomenaTimePeriodType;

		

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			if (!string.IsNullOrEmpty(mysekaiPhenomenaTimePeriodType))
			{
				
				
				
			}
		}
	}
}
