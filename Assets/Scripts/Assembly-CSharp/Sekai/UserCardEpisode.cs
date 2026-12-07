using System;
using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserCardEpisode : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("cardEpisodeId")]
		public int cardEpisodeId;

		[global::MessagePack.KeyAttribute("scenarioStatus")]
		public string scenarioStatus;

		[global::MessagePack.KeyAttribute("scenarioStatusReasons")]
		public string[] scenarioStatusReasons;

		[global::MessagePack.KeyAttribute("isNotSkipped")]
		public bool isNotSkipped;

		

		

		

		

		public UserCardEpisode(UserCardEpisode source)
		{
			cardEpisodeId = source.cardEpisodeId;
			scenarioStatus = ((!string.IsNullOrEmpty(source.scenarioStatus)) ? string.Intern(source.scenarioStatus) : string.Empty);
			
			scenarioStatusReasons = new string[source.scenarioStatusReasons.Length];
			string[] array = scenarioStatusReasons;
			long num = 0L;
			while (true)
			{
				int num2 = array.Length;
				if (num >= num2)
				{
					break;
				}
				string[] array2 = source.scenarioStatusReasons;
				if ((uint)num >= (uint)array2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if ((uint)num >= (uint)num2)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array[(nint)num] = array2[(nint)num];
				array = scenarioStatusReasons;
				num++;
			}
			isNotSkipped = source.isNotSkipped;
		}

		public UserCardEpisode()
		{
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
		{
			scenarioStatus = ((!string.IsNullOrEmpty(scenarioStatus)) ? string.Intern(scenarioStatus) : string.Empty);
			
		}

		public void OnBeforeSerialize()
		{
		}
	}
}
