using UnityEngine;

namespace Sekai.Rendering.Mysekai
{
	[global::UnityEngine.ExecuteAlways]
	public class MysekaiAreaLight : MysekaiLight
	{
		[global::UnityEngine.SerializeField]
		private bool isCastShadowActive = true;

		[global::UnityEngine.SerializeField]
		private MysekaiShadowSettings settings = new MysekaiShadowSettings();

		public MysekaiShadowSettings Settings => settings;

		public bool IsCastShadowActive
		{
			get
			{
				return isCastShadowActive;
			}
			set
			{
				isCastShadowActive = value;
			}
		}
	}
}
