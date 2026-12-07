using UnityEngine;

namespace Sekai.Core
{
	public class MusicVideoData : global::UnityEngine.ScriptableObject
	{
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HideInInspector]
		private int id;

		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		private new string name;

		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		private CharacterInfo[] characterInfos;

		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		private StageInfo stageInfo;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HideInInspector]
		private CameraInfo cameraInfo;

		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		private PostEffectInfo postEffectInfo;

		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		private CutinInfo cutinInfo;

		public int Id => id;

		public string Name
		{
			get
			{
				return name;
			}
			set
			{
				name = value;
			}
		}

		public CharacterInfo[] CharacterInfos => characterInfos;

		public StageInfo StageInfo
		{
			get
			{
				return stageInfo;
			}
			set
			{
				stageInfo = value;
			}
		}

		public CameraInfo CameraInfo => cameraInfo;

		public PostEffectInfo PostEffectInfo => postEffectInfo;

		public CutinInfo CutinInfo => cutinInfo;
	}
}
