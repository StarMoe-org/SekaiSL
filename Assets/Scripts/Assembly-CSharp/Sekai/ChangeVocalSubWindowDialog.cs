using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using Beebyte.Obfuscator;
using CP;
using Sekai.UI;
using Sekai.Utility;
using UnityEngine;

namespace Sekai
{
	public class ChangeVocalSubWindowDialog : SubWindowDialog
	{
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003CAdjustScrollsPosition_003Ed__23 : global::System.Collections.Generic.IEnumerator<object>, global::System.Collections.IEnumerator, global::System.IDisposable
		{
			internal int _003C_003E1__state;

			internal object _003C_003E2__current;

			public ChangeVocalSubWindowDialog _003C_003E4__this;

			object global::System.Collections.Generic.IEnumerator<object>.Current
			{
				[global::System.Diagnostics.DebuggerHiddenAttribute]
				get
				{
					return _003C_003E2__current;
				}
			}

			object global::System.Collections.IEnumerator.Current
			{
				[global::System.Diagnostics.DebuggerHiddenAttribute]
				get
				{
					return _003C_003E2__current;
				}
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			public _003CAdjustScrollsPosition_003Ed__23(int _003C_003E1__state)
			{
				this._003C_003E1__state = _003C_003E1__state;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.IDisposable.Dispose()
			{
			}

			public bool MoveNext()
			{
				int num = _003C_003E1__state;
				if ((uint)num <= 1u)
				{
					ChangeVocalSubWindowDialog changeVocalSubWindowDialog = _003C_003E4__this;
					_003C_003E1__state = -1;
					changeVocalSubWindowDialog.vocalListView.SetContentPosition(global::UnityEngine.Vector2.zero);
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
				}
				return (uint)num < 2u;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.Collections.IEnumerator.Reset()
			{
				throw new global::System.NotSupportedException();
			}
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.ListView vocalListView;

		private global::System.Collections.IEnumerator adjustCoroutine;

		private UserMusic userData;

		private MasterMusicAll masterData;

		private global::System.Collections.Generic.List<global::Sekai.ChangeVocalCell.ViewData> viewDataList = new global::System.Collections.Generic.List<global::Sekai.ChangeVocalCell.ViewData>();

		private float pageTimer;

		private int selectIndex;

		private int defaultVocalId;

		private bool _isSelectOnly;

		private global::System.Action _onApplyVocal;

		public int SelectVocalId => viewDataList[selectIndex].MasterData.Id;

		private MasterMusicVocalCharacter[] CreateDummyCharacters(int vocalId)
		{
			global::System.Collections.Generic.List<global::Sekai.MasterMusicVocalCharacter> list = new global::System.Collections.Generic.List<global::Sekai.MasterMusicVocalCharacter>();
			int num = UnityEngine.Random.Range(1, 26);
			if (num >= 1)
			{
				int num2 = 0;
				while (true)
				{
					MasterMusicVocalCharacter masterMusicVocalCharacter = new MasterMusicVocalCharacter();
					masterMusicVocalCharacter.musicId = masterData.music.id;
					masterMusicVocalCharacter.musicVocalId = vocalId;
					masterMusicVocalCharacter.seq = num2 + 1;
					masterMusicVocalCharacter.characterId = UnityEngine.Random.Range(1, 27);
					list.Add(masterMusicVocalCharacter);
					if (num == num2 + 1)
					{
						break;
					}
					num2++;
				}
			}
			global::UnityEngine.Debug.Log(list.Count.ToString());
			return list.ToArray();
		}

		public void Setup(int musicId, int vocalId, bool isSelectOnly = false, global::System.Action onApplyVocal = null, global::System.Func<global::Sekai.MasterMusicVocalModel, bool> vocalFilter = null)
		{
			_onApplyVocal = onApplyVocal;
			defaultVocalId = vocalId;
			masterData = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(musicId);
			userData = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MusicList.userMusics.FirstOrDefault((UserMusic x) => x.musicId == musicId);
			global::System.Collections.Generic.IReadOnlyList<global::Sekai.UserMusicVocal> userMusicVocals = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserMusicVocals(musicId);
			_isSelectOnly = isSelectOnly;
			if (vocalFilter != null && !masterData.musicVocals.Any((MasterMusicVocal masterMusicVocal) => vocalFilter(new MasterMusicVocalModel(masterMusicVocal))))
			{
				vocalFilter = null;
			}
			MasterSpecialSeason currentSpecialSeason = SpecialSeasonUtility.GetCurrentSpecialSeason();
			int num2;
			bool flag;
			if (currentSpecialSeason != null)
			{
				int id = currentSpecialSeason.id;
				int? num = null;
				num = id;
				bool hasValue = num.HasValue;
				num2 = num.GetValueOrDefault();
				flag = hasValue;
			}
			else
			{
				flag = false;
				num2 = 0;
			}
			foreach (MasterMusicVocal mv in masterData.musicVocals.OrderBy((MasterMusicVocal x) => x.seq))
			{
				ChangeVocalCell.ViewData viewData = new ChangeVocalCell.ViewData();
				viewData.MasterData = new MasterMusicVocalModel(mv);
				viewData.UserData = null;
				if (userData != null)
				{
					viewData.UserData = userMusicVocals.FirstOrDefault((UserMusicVocal x) =>
					{
						MasterMusicVocal masterMusicVocal = mv;
						return x.musicVocalId == masterMusicVocal.id;
					});
				}
				global::System.Func<global::Sekai.MasterMusicVocalModel, bool> func = vocalFilter;
				if ((func != null && !func(viewData.MasterData)) || (mv.MusicVocalType == MusicVocalType.streaming_live && viewData.UserData == null))
				{
					continue;
				}
				int specialSeasonId = mv.specialSeasonId;
				if (specialSeasonId >= 1)
				{
					if (flag && specialSeasonId == num2)
					{
						viewDataList.Insert(0, viewData);
					}
				}
				else
				{
					viewDataList.Add(viewData);
				}
			}
			global::System.Collections.Generic.List<global::Sekai.ChangeVocalCell.ViewData> list = viewDataList;
			int num3 = 0;
			bool flag2 = false;
			while (num3 < list.Count)
			{
				if (list[num3].MasterData.Id == defaultVocalId)
				{
					selectIndex = num3;
					flag2 = true;
				}
				list = viewDataList;
				num3++;
			}
			if (!flag2)
			{
				selectIndex = FindFirstOwnedVocalIndex();
			}
			vocalListView.OnCreateCell = OnCreateCell;
			vocalListView.OnInstantiate = OnInstantiate;
			global::System.Collections.Generic.List<global::Sekai.ChangeVocalCell.ViewData> list2 = viewDataList;
			vocalListView.CreateViewItem(list2.Count);
			pageTimer = 0f;
		}

		private int FindFirstOwnedVocalIndex()
		{
			global::System.Collections.Generic.List<global::Sekai.ChangeVocalCell.ViewData> list = viewDataList;
			int num = 0;
			while (true)
			{
				if (num < list.Count)
				{
					if (list[num].UserData != null)
					{
						break;
					}
					list = viewDataList;
					num++;
					continue;
				}
				num = 0;
				break;
			}
			return num;
		}

		private void OnInstantiate(global::Sekai.UI.ListViewItem item)
		{
			ChangeVocalCell changeVocalCell = ((item is not null) ? (item as ChangeVocalCell) : null);
			if (!(changeVocalCell == null))
			{
				changeVocalCell.OnClick = OnClickCell;
				if (!_isSelectOnly)
				{
					changeVocalCell.OnTransition = OnTransition;
				}
			}
		}

		private void OnCreateCell(global::Sekai.UI.ListViewItem item, int index)
		{
			ChangeVocalCell changeVocalCell = ((item is not null) ? (item as ChangeVocalCell) : null);
			changeVocalCell.Setup(viewDataList[index]);
			changeVocalCell.IsOn = index == selectIndex;
		}

		private void OnClickCell(ChangeVocalCell cell)
		{
			selectIndex = cell.CurrentIndex;
			vocalListView.OnExcuteAllCell(OnCellSelectedOff);
			cell.IsOn = true;
		}

		private void OnTransition(int musicVocalId)
		{
			global::Sekai.Utility.ScreenUtility.ToAnotherVocalShop(masterData.music.id, musicVocalId);
			Close();
		}

		protected override void CloseProcess()
		{
			Close();
			_onApplyVocal?.Invoke();
		}

		private void OnCellSelectedOff(global::Sekai.UI.ListViewItem item, int listIndex)
		{
			(item as ChangeVocalCell).IsOn = false;
		}

		private void OnCellCharacterUpdate(global::Sekai.UI.ListViewItem item, int listIndex)
		{
			(item as ChangeVocalCell).UpdateCharacterIconPage();
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public override void Open()
		{
			base.Open();
			adjustCoroutine = AdjustScrollsPosition();
			StartCoroutine(adjustCoroutine);
		}

		[global::System.Runtime.CompilerServices.IteratorStateMachineAttribute(typeof(_003CAdjustScrollsPosition_003Ed__23))]
		private global::System.Collections.IEnumerator AdjustScrollsPosition()
		{
			//yield-return decompiler failed: Unable to find 'return true' for yield return
			_003CAdjustScrollsPosition_003Ed__23 obj = new _003CAdjustScrollsPosition_003Ed__23(0);
			obj._003C_003E4__this = this;
			return obj;
		}

		protected override void OnFinishOpenAnimation()
		{
			base.OnFinishOpenAnimation();
			global::CP.SystemUtility.StopCoroutine(this, adjustCoroutine);
			vocalListView.SetContentPosition(global::UnityEngine.Vector2.zero);
		}

		private new void Update()
		{
			float num = pageTimer;
			float deltaTime = global::UnityEngine.Time.deltaTime;
			pageTimer = num + deltaTime;
			if (num + deltaTime >= 1.5f)
			{
				pageTimer = 0f;
				vocalListView.OnExcuteAllCell(OnCellCharacterUpdate);
			}
		}
	}
}
