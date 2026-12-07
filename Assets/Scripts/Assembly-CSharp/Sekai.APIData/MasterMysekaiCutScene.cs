using System;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiCutScene : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		

		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("timelineAssetbundleName")]
		public string timelineAssetbundleName;

		[global::MessagePack.KeyAttribute("mysekaiCutSceneConditionType")]
		public string mysekaiCutSceneConditionType;

		[global::MessagePack.KeyAttribute("externalId")]
		public int externalId;

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
		{
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
		{
			if (!string.IsNullOrEmpty(mysekaiCutSceneConditionType))
			{
				
				
				
			}
		}
	}
}
