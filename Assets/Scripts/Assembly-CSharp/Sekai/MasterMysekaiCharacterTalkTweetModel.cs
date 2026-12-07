using System.Text.RegularExpressions;
using CP;
using Sekai.ApiData;

namespace Sekai
{
	public class MasterMysekaiCharacterTalkTweetModel
	{
		private readonly global::Sekai.ApiData.MasterMysekaiCharacterTalkTweet _master;

		public int Id => _master.id;

		public string MotionName => _master.motionName;

		public string EmoticonName => _master.emoticonName;

		public string ExpressionEyeName => _master.expressionEyeName;

		public string ExpressionMouthName => _master.expressionMouthName;

		public string Text => _master.text;

		public string NoneNewLineText { get; }

		public MasterMysekaiCharacterTalkTweetModel(global::Sekai.ApiData.MasterMysekaiCharacterTalkTweet master)
		{
			if (master != null)
			{
				_master = master;
				NoneNewLineText = global::System.Text.RegularExpressions.Regex.Replace(_master.text, "\\r\\n|\\n|\\r", "");
			}
			else
			{
				global::CP.LogUtility.LogError("MasterMysekaiCharacterTalkTweetがnullです");
			}
		}
	}
}
