using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class InputNameDialog : Common1ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomInputFieldTextMesh customInputField;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh placeHolder;

		private bool isExecutingAPI;

		private const int CARACTER_LIMIT = 10;

		public void Setup(string name)
		{
			string text = WordingManager.Get("WORD_DEFAULT_USER_NAME");
			placeHolder.text = text;
			customInputField.characterLimit = 10;
			isExecutingAPI = false;
		}

		protected override void OnClickOK()
		{
			if (isExecutingAPI)
			{
				return;
			}
			if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.ExistsInstance)
			{
				if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information == null)
				{
					base.OnClickOK();
				}
				else if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata == null)
				{
					base.OnClickOK();
				}
				else if (Validate())
				{
					ExecuteAPI();
				}
			}
			else
			{
				base.OnClickOK();
			}
		}

		protected bool Validate()
		{
			global::Sekai.UI.CustomInputFieldTextMesh customInputFieldTextMesh = customInputField;
			customInputFieldTextMesh.text = customInputFieldTextMesh.text.Trim();
			string text = customInputField.text;
			int length = text.Length;
			if (length < 11)
			{
				if (length >= 1)
				{
					if (!NGWordChecker.CheckNGWords(text))
					{
						return true;
					}
					NGWordChecker.ShowNGWordSubWindow();
					return false;
				}
				return true;
			}
			SubWindowDialog subWindowDialog = ScreenManager.Instance.ShowSubWindowDialog<SubWindowDialog>(WordingManager.Get("MSG_ERROR_NAME_INPUT_MAX"));
			return false;
		}

		private void ExecuteAPI()
		{
			string text = customInputField.text;
			if (text.Length <= 0)
			{
				text = placeHolder.text;
			}
			global::UnityEngine.Debug.Log("userName " + text);
			
			
			isExecutingAPI = true;
		}

		private void OnFinishUserNameAPI(APICore<UserNameAPIRequest, UserNameAPIResponse> apiCore)
		{
			if (apiCore.CurrentState == APIState.SuccessComplete)
			{
				base.OnClickOK();
				
			}
			else
			{
				isExecutingAPI = false;
			}
		}
	}
}
