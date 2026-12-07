using System;
using System.Collections.Generic;
using CP;
using UnityEngine;

namespace Sekai
{
	public class SupportContactCommonParts : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private SupportContactItemParts _playerName;

		[global::UnityEngine.SerializeField]
		private SupportContactItemParts _playerId;

		[global::UnityEngine.SerializeField]
		private SupportContactItemParts _playerRank;

		[global::UnityEngine.SerializeField]
		private SupportContactItemParts _applicationVersion;

		[global::UnityEngine.SerializeField]
		private SupportContactItemParts _osVersion;

		[global::UnityEngine.SerializeField]
		private SupportContactItemParts _deviceName;

		private global::System.Collections.Generic.List<global::Sekai.SupportContactItemParts> _partsList;

		public void Initialize()
		{
			_partsList = new global::System.Collections.Generic.List<global::Sekai.SupportContactItemParts>();
			string item = ((!global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Exists) ? WordingManager.Get("WORD_NOT_LOGIN") : global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId.ToString());
			SupportContactItemParts playerName = _playerName;
			string title = WordingManager.Get("WORD_PLAYER_ID");
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			list.Add(item);
			playerName.Initialize(title, SupportContactItemParts.PartsType.Text, list);
			SupportContactItemParts playerId = _playerId;
			string title2 = WordingManager.Get("WORD_PLAYER_NAME");
			global::System.Collections.Generic.List<string> list2 = new global::System.Collections.Generic.List<string>();
			string text = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information?.userGamedata?.name;
			if (text == null)
			{
				text = WordingManager.Get("WORD_NOT_LOGIN");
			}
			list2.Add(text);
			playerId.Initialize(title2, SupportContactItemParts.PartsType.Text, list2);
			UserInformationModel information = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information;
			string item2 = ((information == null) ? WordingManager.Get("WORD_NOT_LOGIN") : ((information.userGamedata != null) ? global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information?.userGamedata?.rank.ToString() : WordingManager.Get("WORD_NOT_LOGIN")));
			SupportContactItemParts playerRank = _playerRank;
			string title3 = WordingManager.Get("WORD_PLAYER_RANK");
			global::System.Collections.Generic.List<string> list3 = new global::System.Collections.Generic.List<string>();
			list3.Add(item2);
			playerRank.Initialize(title3, SupportContactItemParts.PartsType.Text, list3);
			SupportContactItemParts applicationVersion = _applicationVersion;
			string title4 = WordingManager.Get("WORD_APPLICATION_VERSION");
			global::System.Collections.Generic.List<string> list4 = new global::System.Collections.Generic.List<string>();
			list4.Add(EnvironmentConfig.ClientVersion);
			applicationVersion.Initialize(title4, SupportContactItemParts.PartsType.Text, list4);
			SupportContactItemParts osVersion = _osVersion;
			string title5 = WordingManager.Get("WORD_OS_VERSION");
			global::System.Collections.Generic.List<string> list5 = new global::System.Collections.Generic.List<string>();
			list5.Add(global::UnityEngine.SystemInfo.operatingSystem);
			osVersion.Initialize(title5, SupportContactItemParts.PartsType.Text, list5);
			SupportContactItemParts deviceName = _deviceName;
			string title6 = WordingManager.Get("WORD_DEVICE_NAME");
			global::System.Collections.Generic.List<string> list6 = new global::System.Collections.Generic.List<string>();
			list6.Add(global::UnityEngine.SystemInfo.deviceModel);
			deviceName.Initialize(title6, SupportContactItemParts.PartsType.Text, list6);
			_partsList.Add(_playerName);
			_partsList.Add(_playerId);
			_partsList.Add(_playerRank);
			_partsList.Add(_applicationVersion);
			_partsList.Add(_osVersion);
			_partsList.Add(_deviceName);
		}

		public string GetContents()
		{
			global::System.Collections.Generic.List<global::Sekai.SupportContactItemParts>.Enumerator enumerator = _partsList.GetEnumerator();
			string text = "";
			try
			{
				while (enumerator.MoveNext())
				{
					SupportContactItemParts current = enumerator.Current;
					text = text + current.Title + " : " + current.GetContents() + "\n";
				}
				return text;
			}
			finally
			{
				enumerator.Dispose();
			}
		}
	}
}
