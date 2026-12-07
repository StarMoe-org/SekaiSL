using System;
using CP.Extensions;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMultiLiveLobby : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		public const string MATCHING_LOGIC_RANDOM = "random";

		public const string MATCHING_LOGIC_POWER = "power";

		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("photonLobbyName")]
		public string photonLobbyName;

		[global::MessagePack.KeyAttribute("matchingLogic")]
		public string matchingLogic;

		[global::MessagePack.KeyAttribute("totalPower")]
		public int totalPower;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.KeyAttribute("multiLiveLobbyType")]
		public string multiLiveLobbyType;

		

		

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
		{
			
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		public string ToStringForSmartBeat()
		{
			string[] array = new string[6] { "photonLobbyName: ", null, null, null, null, null };
			int num = array.Length;
			array[1] = photonLobbyName;
			array[2] = "\nmatchingLogic: ";
			array[3] = matchingLogic;
			array[4] = "\nmultiLiveLobbyType: ";
			array[5] = multiLiveLobbyType;
			return string.Concat(array);
		}

		
	}
}
