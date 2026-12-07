using CP;
using UnityEngine;

namespace Sekai
{
	public class TreeTalkBalloonController : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject talkBalloonPrefab;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _targetTransform;

		private global::UnityEngine.Camera _areaCamera;

		private global::UnityEngine.Camera _uiCamera;

		private TreeTalkBalloon _talkBalloon;

		private global::UnityEngine.MonoBehaviour _executor;

		private AreaObjectWorldTree _spawnTree;

		private void Awake()
		{
			enabled = false;
		}

		public void Init(global::UnityEngine.MonoBehaviour executor, AreaObjectWorldTree refSpawnTree, global::UnityEngine.Camera areaCamera, global::UnityEngine.Camera uiCamera)
		{
			_executor = executor;
			_areaCamera = areaCamera;
			_uiCamera = uiCamera;
			_talkBalloon = global::CP.GameObjectUtility.Instantiate(talkBalloonPrefab, _targetTransform, "TreeTalkBalloon").GetComponent<TreeTalkBalloon>();
			_spawnTree = refSpawnTree;
		}

		public TreeTalkBalloon Show(global::UnityEngine.Transform target, global::UnityEngine.Vector2 offset, string text)
		{
			_talkBalloon.SetupHUD(target, offset, _areaCamera, _uiCamera);
			_talkBalloon.TextBody = text;
			_talkBalloon.FadeIn(0.4f);
			_talkBalloon.gameObject.SetActive(value: true);
			_talkBalloon.transform.localScale = global::UnityEngine.Vector3.one;
			return _talkBalloon;
		}

		private void OnFinishTalkBalloon(TreeTalkBalloon tb = null)
		{
		}

		public void Stop()
		{
			HidePause(0.1f);
		}

		public void HidePause(float duration = 0.4f)
		{
			_talkBalloon.FadeOut(duration);
			_talkBalloon.TimeScale = 0f;
		}

		public void ShowResume()
		{
			_talkBalloon.FadeIn(0.4f);
			_talkBalloon.TimeScale = 1f;
		}

		public void SetActive(bool isActive)
		{
			enabled = isActive;
		}
	}
}
