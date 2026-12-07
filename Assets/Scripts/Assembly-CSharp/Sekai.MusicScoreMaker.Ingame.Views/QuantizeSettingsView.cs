using System.Collections.Generic;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.MusicScoreMaker.Ingame.Events;
using Sekai.UI;
using TMPro;
using UnityEngine;

namespace Sekai.MusicScoreMaker.Ingame.Views
{
	public class QuantizeSettingsView : global::UnityEngine.MonoBehaviour
	{
		private static readonly int[] PresetDivisions = new int[11]
		{
			4, 8, 12, 16, 24, 32, 48, 64, 96, 128,
			1920
		};

		private const int DefaultDivision = 16;

		private const int DefaultDropdownIndex = 3;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomDropdown _quantizeDivisionDropdown;

		private int _customDivision = 16;

		private bool _isCustomSelected;

		private static int CustomIndex => PresetDivisions.Length;

		private static string GetPresetDivisionLabel(int division)
		{
			object[] array = new object[1];
			object obj = division;
			if (obj != null)
			{
				array[0] = obj;
				return global::Sekai.WordingManager.GetFormat("WORD_QUANTIZE_FORMAT", array);
			}
			array[0] = obj;
			return global::Sekai.WordingManager.GetFormat("WORD_QUANTIZE_FORMAT", array);
		}

		private void OnDestroy()
		{
			Dispose();
		}

		public void Setup()
		{
			InitializeQuantizeDivisionDropdown();
			UpdateUI();
			SetupEventDispatcher();
		}

		private void SetupEventDispatcher()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.IncrementQuantizeDivisionEvent>(IncrementQuantizeDivision);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.DecrementQuantizeDivisionEvent>(DecrementQuantizeDivision);
			_quantizeDivisionDropdown.onValueChanged.AddListener(OnQuantizeDivisionChanged);
		}

		public void Dispose()
		{
			if (_quantizeDivisionDropdown != null)
			{
				_quantizeDivisionDropdown.onValueChanged.RemoveAllListeners();
				_quantizeDivisionDropdown.ClearItemClickCallbacks();
			}
			DisposeEventDispatcher();
		}

		private void DisposeEventDispatcher()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.IncrementQuantizeDivisionEvent>(IncrementQuantizeDivision);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.DecrementQuantizeDivisionEvent>(DecrementQuantizeDivision);
		}

		private void InitializeQuantizeDivisionDropdown()
		{
			if (!(_quantizeDivisionDropdown == null))
			{
				_quantizeDivisionDropdown.ClearOptions();
				global::System.Collections.Generic.List<global::TMPro.TMP_Dropdown.OptionData> list = new global::System.Collections.Generic.List<global::TMPro.TMP_Dropdown.OptionData>(PresetDivisions.Length + 1);
				for (long num = 0L; num < PresetDivisions.Length; num++)
				{
					list.Add(new global::TMPro.TMP_Dropdown.OptionData(GetPresetDivisionLabel(PresetDivisions[(nint)num])));
				}
				list.Add(new global::TMPro.TMP_Dropdown.OptionData(global::Sekai.WordingManager.Get("WORD_CUSTOM")));
				_quantizeDivisionDropdown.AddOptions(list);
				_quantizeDivisionDropdown.SetOnItemClick(CustomIndex, OnCustomItemClicked);
				_quantizeDivisionDropdown.value = 3;
			}
		}

		private void UpdateUI()
		{
			if (!(_quantizeDivisionDropdown == null))
			{
				int num = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PublishFirst<global::Sekai.MusicScoreMaker.Ingame.Events.GetQuantizeDivisionEvent, int>(new global::Sekai.MusicScoreMaker.Ingame.Events.GetQuantizeDivisionEvent());
				int dropdownIndexFromDivision = GetDropdownIndexFromDivision(num);
				bool isCustomSelected;
				if (dropdownIndexFromDivision == CustomIndex)
				{
					_customDivision = num;
					isCustomSelected = true;
				}
				else
				{
					isCustomSelected = false;
				}
				global::Sekai.UI.CustomDropdown quantizeDivisionDropdown = _quantizeDivisionDropdown;
				_isCustomSelected = isCustomSelected;
				quantizeDivisionDropdown.value = dropdownIndexFromDivision;
			}
		}

		private int GetDropdownIndexFromDivision(int division)
		{
			int num = 0;
			long num2 = 0L;
			while (num < PresetDivisions.Length)
			{
				if (PresetDivisions[(nint)num2] != division)
				{
					num2 = (uint)(num + 1);
					num++;
					continue;
				}
				return num;
			}
			return CustomIndex;
		}

		private void OnQuantizeDivisionChanged(int value)
		{
			int customIndex = CustomIndex;
			if ((uint)value >> 31 << 31 == 0 && customIndex != value && PresetDivisions.Length > value)
			{
				int division = PresetDivisions[value];
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_DECIDE1");
				global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher instance = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance;
				global::Sekai.MusicScoreMaker.Ingame.Events.SetQuantizeDivisionEvent setQuantizeDivisionEvent = new global::Sekai.MusicScoreMaker.Ingame.Events.SetQuantizeDivisionEvent();
				setQuantizeDivisionEvent.Division = division;
				instance.Publish(setQuantizeDivisionEvent);
				UpdateUI();
			}
		}

		private void OnCustomItemClicked()
		{
			if (_isCustomSelected)
			{
				_quantizeDivisionDropdown.Hide();
			}
			WaitForDropdownCloseAndOpenDialog().Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTaskVoid WaitForDropdownCloseAndOpenDialog()
		{
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => !_quantizeDivisionDropdown.IsExpanded);
			OpenCustomQuantizeDialog();
		}

		private void OpenCustomQuantizeDialog()
		{
			int currentDivision = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PublishFirst<global::Sekai.MusicScoreMaker.Ingame.Events.GetQuantizeDivisionEvent, int>(new global::Sekai.MusicScoreMaker.Ingame.Events.GetQuantizeDivisionEvent());
			global::Sekai.MusicScoreMaker.Ingame.MusicScoreMakerCustomQuantizeDialog dialog = null;
			dialog = global::Sekai.ScreenManager.Instance.Show2ButtonDialog<global::Sekai.MusicScoreMaker.Ingame.MusicScoreMakerCustomQuantizeDialog>(global::Sekai.DialogType.MusicScoreMakerCustomQuantizeDialog, null, "WORD_DECIDE", "WORD_CANCEL", () =>
			{
				OnCustomQuantizeDialogOK(dialog);
			}, () =>
			{
				UpdateUI();
			});
			dialog.Setup(currentDivision);
		}

		private void OnCustomQuantizeDialogOK(global::Sekai.MusicScoreMaker.Ingame.MusicScoreMakerCustomQuantizeDialog dialog)
		{
			if (dialog != null)
			{
				_customDivision = dialog.GetInputDivision();
				global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher instance = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance;
				global::Sekai.MusicScoreMaker.Ingame.Events.SetQuantizeDivisionEvent setQuantizeDivisionEvent = new global::Sekai.MusicScoreMaker.Ingame.Events.SetQuantizeDivisionEvent();
				setQuantizeDivisionEvent.Division = _customDivision;
				instance.Publish(setQuantizeDivisionEvent);
				UpdateUI();
			}
		}

		private void OnCustomQuantizeDialogCancel()
		{
			UpdateUI();
		}

		private void IncrementQuantizeDivision(global::Sekai.MusicScoreMaker.Ingame.Events.IncrementQuantizeDivisionEvent e)
		{
			if (!(_quantizeDivisionDropdown == null))
			{
				int value = _quantizeDivisionDropdown.value;
				if (value < CustomIndex)
				{
					_quantizeDivisionDropdown.value = value + 1;
				}
			}
		}

		private void DecrementQuantizeDivision(global::Sekai.MusicScoreMaker.Ingame.Events.DecrementQuantizeDivisionEvent e)
		{
			if (!(_quantizeDivisionDropdown == null))
			{
				global::Sekai.UI.CustomDropdown quantizeDivisionDropdown = _quantizeDivisionDropdown;
				int value = quantizeDivisionDropdown.value;
				if (value >= 1)
				{
					quantizeDivisionDropdown.value = value + -1;
				}
			}
		}
	}
}
