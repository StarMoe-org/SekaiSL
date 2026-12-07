using System;
using UnityEngine;

namespace Sekai.Dialog
{
	public class ConfirmCustomRoomMusicScoreDialog : global::Sekai.Common1ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private ConfirmCustomRoomMusicScoreCell[] _cells;

		public static ConfirmCustomRoomMusicScoreDialog Show(ConfirmCustomRoomMusicScoreCellViewData[] cellDataList)
		{
			ConfirmCustomRoomMusicScoreDialog confirmCustomRoomMusicScoreDialog = global::Sekai.ScreenManager.Instance.Show1ButtonDialog<ConfirmCustomRoomMusicScoreDialog>(global::Sekai.DialogType.ConfirmCustomRoomMusicScoreDialog, null);
			confirmCustomRoomMusicScoreDialog.Setup(cellDataList);
			return confirmCustomRoomMusicScoreDialog;
		}

		public void Setup(ConfirmCustomRoomMusicScoreCellViewData[] cellDataList)
		{
			ConfirmCustomRoomMusicScoreCell[] cells = _cells;
			int num = 4;
			long num2 = 4L;
			while (true)
			{
				int num3 = cells.Length;
				if (num + -4 >= num3)
				{
					return;
				}
				if (cellDataList == null)
				{
					throw new global::System.NullReferenceException();
				}
				if ((uint)(num + -4) >= (uint)num3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				ConfirmCustomRoomMusicScoreCell confirmCustomRoomMusicScoreCell = cells[(nint)(num2 + -4L)];
				int num4 = cellDataList.Length;
				global::UnityEngine.GameObject gameObject = confirmCustomRoomMusicScoreCell.gameObject;
				if (num + -4 < num4)
				{
					gameObject.SetActive(value: true);
					ConfirmCustomRoomMusicScoreCell[] cells2 = _cells;
					if ((uint)(num + -4) >= (uint)cells2.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)(num + -4) >= (uint)cellDataList.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					ConfirmCustomRoomMusicScoreCell confirmCustomRoomMusicScoreCell2 = cells2[(nint)(num2 + -4L)];
					if (confirmCustomRoomMusicScoreCell2 is null)
					{
						break;
					}
					ConfirmCustomRoomMusicScoreCellViewData viewData = cellDataList[(nint)(num2 + -4L)];
					confirmCustomRoomMusicScoreCell2.SetupPlayerInfo(viewData);
					confirmCustomRoomMusicScoreCell2.SetupScoreInfo(viewData);
				}
				else
				{
					gameObject.SetActive(value: false);
				}
				cells = _cells;
				num++;
				num2++;
			}
			throw new global::System.NullReferenceException();
		}

		public void UpdateScoreInfo(int cellIndex, ConfirmCustomRoomMusicScoreCellViewData viewData)
		{
			if ((uint)cellIndex >> 31 << 31 == 0)
			{
				ConfirmCustomRoomMusicScoreCell[] cells = _cells;
				if (cells.Length > cellIndex && cells[cellIndex].gameObject.activeSelf)
				{
					_cells[cellIndex].SetupScoreInfo(viewData);
				}
			}
		}

		private void OnDestroy()
		{
			ConfirmCustomRoomMusicScoreCell[] cells = _cells;
			long num = 4L;
			while (num + -4L < cells.Length)
			{
				if (cells[(nint)(num + -4L)] != null)
				{
					_cells[(nint)(num + -4L)].RemoveBeforeHonorImages();
				}
				cells = _cells;
				num++;
			}
		}
	}
}
