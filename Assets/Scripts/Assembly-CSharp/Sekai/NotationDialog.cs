using System;
using Beebyte.Obfuscator;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	[global::Beebyte.Obfuscator.SkipAttribute]
	public class NotationDialog : Common1ButtonDialog
	{
		private readonly string[] urls = new string[5]
		{
			"rule/index.html",
			"license/index.html",
			string.Empty,
			"telecommunications_business_law/index.html",
			"staff/index.html"
		};

		public const int TERM_OF_SERVICE_TAB_INDEX = 0;

		public const int TELECOMMUNICATION_BUSINESS_LAW_TAB_INDEX = 3;

		private const string PRIVACY_POLICY_URL = "https://www.sega.co.jp/privacypolicy/app.html";

		private const int PRIVACY_POLICY_TAB_INDEX = 2;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup toggle;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform webViewRect;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomWebView webView;

		private int? _startTabIndex;

		[global::Beebyte.Obfuscator.SkipAttribute]
		public override void Close()
		{
			try
			{
				
				base.Close();
			}
			catch (global::System.Exception)
			{
				base.Close();
			}
		}

		public void SetStartTabIndex(int startTabIndex)
		{
			int? num = null;
			_startTabIndex = startTabIndex;
		}

		protected override void OnFinishOpenAnimation()
		{
			base.OnFinishOpenAnimation();
			Setup();
		}

		private void Setup()
		{
			
			global::Sekai.UI.CustomWebView customWebView = webView;
			
			
			
			
			
			
			
			toggle.OnSelectedIndexChanged = OnSelectedTab;
			toggle.InitializeSelectIndex(((int?)_startTabIndex).GetValueOrDefault());
		}

		private void OnSelectedTab(int index)
		{
			
			string url = ((index != 2) ? (EnvironmentConfig.SekaiWebDomain + urls[index]) : "https://www.sega.co.jp/privacypolicy/app.html") + $"?t={(global::System.DateTime.Now):yyyyMMddHHmmss}";
			
		}

		

		
	}
}
