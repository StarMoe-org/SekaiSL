using System;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UIPartsMusicDifficulty : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _defaultImage;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _appendObject;

		public void Setup(MusicDifficulty musicDifficulty)
		{
			bool flag = musicDifficulty.IsAppend();
			global::Sekai.UI.CustomImage defaultImage = _defaultImage;
			global::UnityEngine.GameObject appendObject;
			bool active;
			if (flag)
			{
				defaultImage.SetActive(active: false);
				appendObject = _appendObject;
				active = true;
			}
			else
			{
				defaultImage.color = ColorUtility.GetDifficultyColor(musicDifficulty);
				_defaultImage.SetActive(active: true);
				appendObject = _appendObject;
				active = false;
			}
			appendObject.SetActive(active);
		}

		public void Setup(string musicDifficulty)
		{
			if (global::System.Enum.TryParse<MusicDifficulty>(musicDifficulty, ignoreCase: true, out var result))
			{
				Setup(result);
			}
		}

		public virtual void Show()
		{
			gameObject.SetActive(value: true);
		}

		public virtual void Hide()
		{
			gameObject.SetActive(value: false);
		}
	}
}
