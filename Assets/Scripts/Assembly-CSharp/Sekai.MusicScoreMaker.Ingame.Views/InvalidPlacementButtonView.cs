using CP;
using Sekai.MusicScoreMaker.Ingame.Events;
using Sekai.UI;
using UnityEngine;

namespace Sekai.MusicScoreMaker.Ingame.Views
{
	public class InvalidPlacementButtonView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _buttonObject;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _countText;

		private void Awake()
		{
			Setup();
		}

		private void Setup()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.ValidateViewEvent>(OnValidateView);
			UpdateDisplay(0);
		}

		private void OnDestroy()
		{
			Dispose();
		}

		private void Dispose()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.ValidateViewEvent>(OnValidateView);
		}

		private void OnValidateView(global::Sekai.MusicScoreMaker.Ingame.Events.ValidateViewEvent evt)
		{
			UpdateDisplay(evt.InvalidPlacementCount);
		}

		private void UpdateDisplay(int invalidPlacementCount)
		{
			if (!(_buttonObject == null))
			{
				_buttonObject.SetActive(invalidPlacementCount > 0);
				bool flag = _countText != null;
				if (invalidPlacementCount >= 1 && flag)
				{
					_countText.text = ((int)invalidPlacementCount).ToString();
				}
			}
		}
	}
}
