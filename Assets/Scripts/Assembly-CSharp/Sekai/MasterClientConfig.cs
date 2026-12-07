using System.Collections.Generic;
using System.Globalization;
using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterClientConfig : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("value")]
		public string value;

		[global::MessagePack.KeyAttribute("type")]
		public string type;

		[global::MessagePack.IgnoreMemberAttribute]
		private static global::System.Globalization.CultureInfo culture = global::System.Globalization.CultureInfo.CreateSpecificCulture("ja-JP");

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
		{
			AddToClientConfig();
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		private void AddToClientConfig()
		{
			switch (type)
			{
			case "Int":
			{
				if (int.TryParse(value, out var result2))
				{
					ClientConfig.IntConfigs[id] = result2;
				}
				break;
			}
			case "Float":
			{
				if (float.TryParse(value, global::System.Globalization.NumberStyles.Float | global::System.Globalization.NumberStyles.AllowThousands, culture.NumberFormat, out var result3))
				{
					ClientConfig.FloatConfigs[id] = result3;
				}
				break;
			}
			case "String":
			{
				global::System.Collections.Generic.Dictionary<int, string> stringConfigs = ClientConfig.StringConfigs;
				string text = value;
				stringConfigs[id] = text;
				break;
			}
			case "Bool":
			{
				if (bool.TryParse(value, out var result))
				{
					ClientConfig.BoolConfigs[id] = result;
				}
				break;
			}
			default:
				global::CP.LogUtility.LogError(type + "は実装されていません");
				break;
			}
		}
	}
}
