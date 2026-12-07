using System;
using System.Collections.Generic;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class SnippetMasterResourceBoxCacheData : global::System.IDisposable
	{
		[global::MessagePack.KeyAttribute("resourceBoxes")]
		public global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterResourceBox>> resourceBoxes;

		public void Dispose()
		{
			resourceBoxes.Clear();
			resourceBoxes = null;
		}

		public SnippetMasterResourceBoxCacheData()
		{
			resourceBoxes = new global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterResourceBox>>();
		}
	}
}
