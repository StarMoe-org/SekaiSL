using System;
using System.Collections.Generic;
using Beebyte.Obfuscator;
using CP;
using UnityEngine;

namespace Sekai
{
	public class DanceFormationSelectBalloon : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject characterIconPrefab;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform formationRoot;

		[global::UnityEngine.SerializeField]
		private TweenScale balloonTween;

		private global::System.Collections.Generic.List<global::Sekai.DanceFormationCharacterIcon> icons;

		private int formationNumberMax;

		public global::System.Action<int> OnChangeFormation { get; set; }

		public void Initialize(global::System.Collections.Generic.List<int> charactersIds, int[] editFormation, int formationNumberMax, global::System.Action<int> onChangeFormation)
		{
			this.formationNumberMax = formationNumberMax;
			try
			{
				icons = new global::System.Collections.Generic.List<global::Sekai.DanceFormationCharacterIcon>();
				if (charactersIds.Count >= 1)
				{
					int num = 0;
					while (true)
					{
						DanceFormationCharacterIcon component = global::CP.GameObjectUtility.Instantiate(characterIconPrefab, formationRoot, "icon" + num).GetComponent<DanceFormationCharacterIcon>();
						int num2 = editFormation[num];
						component.Setup(charactersIds[num], num2 + 1, OnClickIcon);
						if (num2 + 1 > formationNumberMax)
						{
							component.VisibleFormationNumber = false;
						}
						component.VisibleFrame = false;
						icons.Add(component);
						int count = charactersIds.Count;
						if (num + 1 >= count)
						{
							break;
						}
						num++;
					}
				}
				balloonTween.transform.localScale = global::UnityEngine.Vector3.zero;
				gameObject.SetActive(value: false);
				OnChangeFormation = onChangeFormation;
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public void UpdateFormation(int[] editFormation)
		{
			global::System.Collections.Generic.List<global::Sekai.DanceFormationCharacterIcon> list = icons;
			long num = 0L;
			int num2 = 0;
			while (num < list.Count)
			{
				int num3 = editFormation[(nint)num];
				list[num2].FormationNumber = num3 + 1;
				global::System.Collections.Generic.List<global::Sekai.DanceFormationCharacterIcon> list2 = icons;
				int num4 = formationNumberMax;
				list2[num2].VisibleFormationNumber = num3 + 1 <= num4;
				list = icons;
				num++;
				num2++;
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void Open(DanceFormationCharacterIcon targetIcon, int selectDeckIndex)
		{
			balloonTween.transform.localScale = global::UnityEngine.Vector3.zero;
			gameObject.SetActive(value: true);
			balloonTween.ClearCallback();
			balloonTween.Play(TweenBase.PlayDirection.Forward);
			global::UnityEngine.Transform transform = balloonTween.transform;
			global::UnityEngine.Vector3 localPosition = targetIcon.transform.localPosition;
			global::UnityEngine.Vector3 localPosition2 = targetIcon.transform.localPosition;
			transform.localPosition = new global::UnityEngine.Vector3
			{
				x = localPosition.x,
				y = localPosition2.y + 32f
			};
			foreach (DanceFormationCharacterIcon icon in icons)
			{
				icon.IsSelected = false;
			}
			icons[selectDeckIndex].IsSelected = true;
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void Close()
		{
			balloonTween.AddCallback(OnFinishCloseTween);
			balloonTween.Play(TweenBase.PlayDirection.Back);
		}

		private void OnFinishCloseTween(TweenBase tween)
		{
			gameObject.SetActive(value: false);
		}

		private void OnClickIcon(DanceFormationCharacterIcon icon)
		{
			OnChangeFormation(icon.FormationNumber);
			Close();
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnClickCancel()
		{
			Close();
		}
	}
}
