using System.Collections.Generic;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class PostUserCardMasterLessonAPIRequest
	{
		[global::MessagePack.KeyAttribute("masterLessonCostIds")]
		public readonly global::System.Collections.Generic.List<int> MasterLessonCostIds;

		public PostUserCardMasterLessonAPIRequest(global::System.Collections.Generic.List<int> masterLessonCostIds)
		{
			MasterLessonCostIds = masterLessonCostIds;
		}
	}
}
