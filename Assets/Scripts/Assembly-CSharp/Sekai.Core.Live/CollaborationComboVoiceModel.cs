using System.Collections.Generic;

namespace Sekai.Core.Live
{
	public sealed class CollaborationComboVoiceModel
	{
		private readonly int[] _comboVoiceThresholdComboCounts;

		private readonly global::System.Collections.Generic.Dictionary<int, string> _comboVoiceCueNames;

		public global::System.Collections.Generic.IReadOnlyCollection<int> ComboThresholds => _comboVoiceThresholdComboCounts;

		public global::System.Collections.Generic.IReadOnlyDictionary<int, string> ComboVoiceCueNames => _comboVoiceCueNames;

		public CollaborationComboVoiceModel()
		{
			_comboVoiceThresholdComboCounts = new int[36]
			{
				50, 100, 200, 300, 400, 500, 600, 700, 800, 900,
				1000, 1100, 1200, 1300, 1400, 1500, 1600, 1700, 1800, 1900,
				2000, 2100, 2200, 2300, 2400, 2500, 2600, 2700, 2800, 2900,
				3000, 3100, 3200, 3300, 3400, 3500
			};
			_comboVoiceCueNames = new global::System.Collections.Generic.Dictionary<int, string>();
			int[] comboVoiceThresholdComboCounts = _comboVoiceThresholdComboCounts;
			if (comboVoiceThresholdComboCounts.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				int num2 = comboVoiceThresholdComboCounts[(nint)num];
				string value = $"se_live_combo_voice_{num2}";
				_comboVoiceCueNames[num2] = value;
				if (num + 1L >= comboVoiceThresholdComboCounts.Length)
				{
					break;
				}
				num++;
			}
		}

		public string GetMatchedComboVoiceThresholdCount(int comboCount)
		{
			global::System.Collections.Generic.Dictionary<int, string> comboVoiceCueNames = _comboVoiceCueNames;
			if (comboVoiceCueNames != null && comboVoiceCueNames.Count != 0)
			{
				foreach (int key in _comboVoiceCueNames.Keys)
				{
					if (key != comboCount)
					{
						continue;
					}
					return _comboVoiceCueNames[comboCount];
				}
			}
			return string.Empty;
		}
	}
}
