using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class AwardGetDialog : Common1ButtonDialog
	{
		public class DummyAwardData
		{
			public int Id;

			public string Name;

			public DummyAwardData(int id, string name)
			{
				Name = name;
				Id = id;
			}
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomText awardNameText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage awardImage;

		public void Initialize(DummyAwardData data)
		{
			string arg = data.Name;
			awardNameText.text = $"[{arg}]";
		}
	}
}
