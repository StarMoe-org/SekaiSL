using System.Collections.Generic;
using UnityEngine;

namespace Sekai.Core.Live
{
	public class PresetMapper
	{
		private readonly global::System.Collections.Generic.Dictionary<string, int> idIndexMap = new global::System.Collections.Generic.Dictionary<string, int>();

		

		public int GetIndex(string presetId)
		{
			if (idIndexMap != null)
			{
				if (string.IsNullOrEmpty(presetId))
				{
					global::UnityEngine.Debug.LogError("preset not found : presetId=" + presetId);
					return -1;
				}
				if (!idIndexMap.ContainsKey(presetId))
				{
					global::UnityEngine.Debug.LogError("preset not found : presetId=" + presetId);
					return -1;
				}
				return idIndexMap[presetId];
			}
			global::UnityEngine.Debug.LogError("preset not found : presetId=" + presetId);
			return -1;
		}
	}
}
