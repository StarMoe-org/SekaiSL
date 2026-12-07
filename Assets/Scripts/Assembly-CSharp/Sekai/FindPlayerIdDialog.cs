using System;
using CP;
using CP.Extensions;
using Cysharp.Threading.Tasks;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class FindPlayerIdDialog : Common2ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomInputFieldTextMesh customInputField;

		private bool isExecutingAPI;

		public global::System.Action<global::Sekai.GetAnotherProfileResponse> OnFoundPLayerId;

		private bool _searchDisabledMine;

		public void SetupSearchDisabledMine(bool searchDisabledMine)
		{
			_searchDisabledMine = searchDisabledMine;
		}

		protected override void OnClickOK()
		{
			if (!isExecutingAPI && !customInputField.text.IsNullOrEmpty())
			{
				if (long.TryParse(customInputField.text, out var result))
				{
					global::Cysharp.Threading.Tasks.UniTask uniTask = ExecuteFind(result);
				}
				else
				{
					
				}
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask ExecuteFind(long id)
		{
			isExecutingAPI = true;
			
			{
				
				{
					if (this is null)
					{
						throw new global::System.NullReferenceException();
					}
					
				}
			}
			isExecutingAPI = false;
		}

		protected void ShowNotFound()
		{
			
		}

		private bool EnabledPositiveButton(string val)
		{
			if (!string.IsNullOrEmpty(val))
			{
				if (_searchDisabledMine)
				{
					if (!(val == global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.UserId.ToString()))
					{
						return true;
					}
					return false;
				}
				return true;
			}
			return false;
		}

		private void Start()
		{
			positiveButton.enabled = false;
			customInputField.onEndEdit.AddListener((string _val) =>
			{
				positiveButton.enabled = EnabledPositiveButton(_val);
			});
		}
	}
}
