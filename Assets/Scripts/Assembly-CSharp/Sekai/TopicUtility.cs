using CP;
using Sekai.Extensions;

namespace Sekai
{
	public static class TopicUtility
	{
		public static bool IsUnreadTopic(string type, out MasterTopic masterData)
		{
			masterData = null;
			MasterTopic[] unreadTopics = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUnreadTopics(type);
			if (!unreadTopics.IsNullOrEmpty())
			{
				masterData = unreadTopics[0];
			}
			return masterData != null;
		}

		public static void ReadTopicAPI(MasterTopic masterTopic)
		{
			UIUtility.ExecuteTopicAPI(masterTopic);
		}
	}
}
