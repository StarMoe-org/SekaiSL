using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class DifficultieNumberPairs : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomText easy;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomText normal;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomText hard;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomText expert;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomText master;

		public void Setup(int easy, int normal, int hard, int expert, int master)
		{
			this.easy.text = ((int)easy).ToString();
			this.normal.text = ((int)normal).ToString();
			this.hard.text = ((int)hard).ToString();
			this.expert.text = ((int)expert).ToString();
			this.master.text = ((int)master).ToString();
		}
	}
}
