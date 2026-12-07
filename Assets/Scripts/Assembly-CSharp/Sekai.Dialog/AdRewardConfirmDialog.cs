using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Dialog
{
	public class AdRewardConfirmDialog : global::Sekai.Common2ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomButton webviewOpenButton;

		public void Setup(string adRewardPlayType)
		{
			
			{
				webviewOpenButton.RemoveAllAndAddListener(() =>
				{
					
				});
			}
		}

		
	}
}
