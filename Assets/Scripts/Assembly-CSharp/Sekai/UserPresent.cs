using System.Collections.Generic;

namespace Sekai
{
	public class UserPresent
	{
		public global::System.Collections.Generic.IReadOnlyList<global::Sekai.UserPresentData> Presents { get; }

		public global::System.Collections.Generic.IReadOnlyList<global::Sekai.UserPresentHistoryData> PresentHistories { get; }

		public UserPresent(global::System.Collections.Generic.List<global::Sekai.UserPresentData> presents, global::System.Collections.Generic.List<global::Sekai.UserPresentHistoryData> presentHistories)
		{
			Presents = presents;
			PresentHistories = presentHistories;
		}
	}
}
