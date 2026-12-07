using UnityEngine;

namespace DG.Tweening.Core
{
	public class DOTweenSettings : global::UnityEngine.ScriptableObject
	{
		public enum SettingsLocation
		{
			AssetsDirectory,
			DOTweenDirectory,
			DemigiantDirectory
		}

		public const string AssetName = "DOTweenSettings";

		public bool useSafeMode = true;

		public float timeScale = 1f;

		public bool useSmoothDeltaTime;

		public float maxSmoothUnscaledTime = 0.15f;

		public bool showUnityEditorReport;

		public global::DG.Tweening.LogBehaviour logBehaviour = global::DG.Tweening.LogBehaviour.ErrorsOnly;

		public bool drawGizmos = true;

		public bool defaultRecyclable;

		public global::DG.Tweening.AutoPlay defaultAutoPlay = global::DG.Tweening.AutoPlay.All;

		public global::DG.Tweening.UpdateType defaultUpdateType;

		public bool defaultTimeScaleIndependent;

		public global::DG.Tweening.Ease defaultEaseType = global::DG.Tweening.Ease.OutQuad;

		public float defaultEaseOvershootOrAmplitude = 1.70158f;

		public float defaultEasePeriod;

		public bool defaultAutoKill = true;

		public global::DG.Tweening.LoopType defaultLoopType;

		public SettingsLocation storeSettingsLocation;
	}
}
