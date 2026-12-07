using System.Collections.Generic;

namespace Sekai
{
	public class AprilFoolCache
	{
		public bool TabReadFlag;

		public readonly global::System.Collections.Generic.Dictionary<int, bool> MusicReadFlagMap;

		public readonly global::System.Collections.Generic.Dictionary<int, int> MusicVocalIdMap;

		public AprilFoolCache()
		{
			MusicReadFlagMap = new global::System.Collections.Generic.Dictionary<int, bool>();
			MusicVocalIdMap = new global::System.Collections.Generic.Dictionary<int, int>();
		}
	}
}
