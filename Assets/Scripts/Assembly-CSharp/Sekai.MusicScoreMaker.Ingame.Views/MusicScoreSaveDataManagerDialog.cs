using System;
using System.IO;
using CP;
using Sekai.Extensions;
using Sekai.MusicScoreMaker.Ingame.Events;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.MusicScoreMaker.Ingame.Views
{
	public class MusicScoreSaveDataManagerDialog : global::Sekai.Common1ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _scoreListContent;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _scoreListItemPrefab;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _saveButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _saveButtonText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _loadButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _deleteButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomInputFieldTextMesh _fileNameInputField;

		private (string name, global::System.DateTime lastWriteTime)[] _scoreNames;

		private string _selectedFile;

		private void DeleteAllMusicScore()
		{
			string[] files = global::System.IO.Directory.GetFiles(global::UnityEngine.Application.persistentDataPath, "*.json");
			if (files.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				string text = files[(nint)num];
				try
				{
					global::System.IO.File.Delete(text);
				}
				catch (global::System.Exception ex)
				{
					global::CP.LogUtility.LogError("譜面データの削除に失敗しました: " + ex.Message + "\nファイルパス: " + text + "\n" + ex.StackTrace + "\n");
				}
				if (num + 1L >= files.Length)
				{
					break;
				}
				num++;
			}
		}

		public void Setup(string lastFileName = "")
		{
			_fileNameInputField.text = lastFileName;
			_selectedFile = lastFileName;
			RefreshList();
			_saveButton.RemoveAllAndAddListener(OnSaveClicked);
			_loadButton.RemoveAllAndAddListener(OnLoadClicked);
			_deleteButton.RemoveAllAndAddListener(OnDeleteClicked);
			_fileNameInputField.onValueChanged.RemoveAllListeners();
			_fileNameInputField.onValueChanged.AddListener((string value) =>
			{
				_selectedFile = value;
				UpdateList(global::System.Array.FindIndex(_scoreNames, ((string name, global::System.DateTime lastWriteTime) x) =>
				{
					string text = value;
					return x.name == text;
				}));
			});
		}

		private void RefreshList()
		{
			foreach (global::UnityEngine.Transform item in _scoreListContent)
			{
				UnityEngine.Object.Destroy(item.gameObject);
			}
			_scoreNames = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PublishFirst<global::Sekai.MusicScoreMaker.Ingame.Events.LoadMusicScoreNamesEvent, (string, global::System.DateTime)[]>(new global::Sekai.MusicScoreMaker.Ingame.Events.LoadMusicScoreNamesEvent());
			(string, global::System.DateTime)[] scoreNames = _scoreNames;
			long num = 0L;
			int num2 = 0;
			bool flag = false;
			while (num < scoreNames.Length)
			{
				int index = num2;
				global::UnityEngine.GameObject gameObject = UnityEngine.Object.Instantiate(_scoreListItemPrefab, _scoreListContent);
				gameObject.SetActive(value: true);
				global::Sekai.UI.CustomTextMesh componentInChildren = gameObject.GetComponentInChildren<global::Sekai.UI.CustomTextMesh>();
				(string, global::System.DateTime)[] scoreNames2 = _scoreNames;
				componentInChildren.text = $"{scoreNames2[(nint)num].Item1} ({scoreNames2[(nint)num].Item2:yyyy/MM/dd HH:mm:ss})";
				global::UnityEngine.UI.Button component = gameObject.GetComponent<global::UnityEngine.UI.Button>();
				component.onClick.AddListener(() =>
				{
					OnSelectScore(index);
				});
				(string, global::System.DateTime)[] scoreNames3 = _scoreNames;
				component.enabled = _selectedFile != scoreNames3[(nint)num].Item1;
				bool flag2 = component.enabled;
				scoreNames = _scoreNames;
				if (scoreNames == null)
				{
					throw new global::System.NullReferenceException();
				}
				long num3 = num + 1L;
				int num4 = num2 + 1;
				flag = flag || !flag2;
				num2 = num4;
				num = num3;
			}
			_saveButtonText.text = ((!flag) ? "保存" : "上書き");
			string selectedFile = _selectedFile;
			_saveButton.enabled = selectedFile == null || !selectedFile.StartsWith("autosave_");
		}

		private void OnSelectScore(int index)
		{
			_selectedFile = _scoreNames[index].name;
			(string, global::System.DateTime)[] scoreNames = _scoreNames;
			if ((uint)index >= (uint)scoreNames.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::Sekai.UI.CustomInputFieldTextMesh fileNameInputField = _fileNameInputField;
			if (fileNameInputField is null)
			{
				throw new global::System.NullReferenceException();
			}
			fileNameInputField.text = scoreNames[index].Item1;
			UpdateList(index);
		}

		private void UpdateList(int index)
		{
			global::UnityEngine.RectTransform scoreListContent = _scoreListContent;
			int num = 0;
			bool flag = false;
			while (num < scoreListContent.childCount)
			{
				global::UnityEngine.UI.Button component = _scoreListContent.GetChild(num).GetComponent<global::UnityEngine.UI.Button>();
				component.enabled = index != num;
				bool flag2 = component.enabled;
				scoreListContent = _scoreListContent;
				if (scoreListContent is null)
				{
					throw new global::System.NullReferenceException();
				}
				int num2 = num + 1;
				flag = flag || !flag2;
				num = num2;
			}
			_saveButtonText.text = ((!flag) ? "保存" : "上書き");
			string selectedFile = _selectedFile;
			_saveButton.enabled = selectedFile == null || !selectedFile.StartsWith("autosave_");
		}

		private void OnSaveClicked()
		{
			string text = _fileNameInputField.text;
			if (!string.IsNullOrEmpty(text))
			{
				global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher instance = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance;
				global::Sekai.MusicScoreMaker.Ingame.Events.SaveMusicScoreEvent saveMusicScoreEvent = new global::Sekai.MusicScoreMaker.Ingame.Events.SaveMusicScoreEvent();
				saveMusicScoreEvent.FileName = text;
				instance.Publish(saveMusicScoreEvent);
				RefreshList();
			}
		}

		private void OnLoadClicked()
		{
			global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher instance = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance;
			global::Sekai.MusicScoreMaker.Ingame.Events.LoadMusicScoreEvent loadMusicScoreEvent = new global::Sekai.MusicScoreMaker.Ingame.Events.LoadMusicScoreEvent();
			loadMusicScoreEvent.FileName = _selectedFile;
			instance.Publish(loadMusicScoreEvent);
		}

		private void OnDeleteClicked()
		{
			global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher instance = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance;
			global::Sekai.MusicScoreMaker.Ingame.Events.DeleteMusicScoreEvent deleteMusicScoreEvent = new global::Sekai.MusicScoreMaker.Ingame.Events.DeleteMusicScoreEvent();
			deleteMusicScoreEvent.FileName = _selectedFile;
			instance.Publish(deleteMusicScoreEvent);
			RefreshList();
		}
	}
}
