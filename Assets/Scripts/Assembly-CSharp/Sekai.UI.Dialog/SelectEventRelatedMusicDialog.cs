using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Threading;
using CP;
using UnityEngine;

namespace Sekai.UI.Dialog
{
	public sealed class SelectEventRelatedMusicDialog : global::Sekai.Common1ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform listViewContentRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject cellSource;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomScrollRect listViewScrollRect;

		public event global::System.Action<int> SelectMusic;

		public void Setup(int[] musicIds)
		{
			int num = musicIds.Length;
			if (num >= 1)
			{
				long num2 = 0L;
				uint num3 = (uint)num;
				while (true)
				{
					if ((uint)num2 >= num3)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::UnityEngine.Transform parent = listViewContentRoot;
					global::UnityEngine.GameObject prefab = cellSource;
					int musicId = musicIds[(nint)num2];
					global::Sekai.EventRelatedMusicInfoCell eventRelatedMusicInfoCell = global::CP.GameObjectUtility.Instantiate<global::Sekai.EventRelatedMusicInfoCell>(prefab, parent);
					eventRelatedMusicInfoCell.Setup(musicId);
					eventRelatedMusicInfoCell.CellClicked += OnClickCell;
					int num4 = musicIds.Length;
					if (num2 + 1L >= num4)
					{
						break;
					}
					num2++;
					num3 = (uint)num4;
				}
				StartCoroutine(ForBackKey());
			}
			else
			{
				StartCoroutine(ForBackKey());
			}
		}

		private void OnClickCell(int musicId)
		{
			this.SelectMusic?.Invoke(musicId);
			Close();
		}

		private global::System.Collections.IEnumerator ForBackKey()
		{
			listViewScrollRect.normalizedPosition = global::UnityEngine.Vector2.one;
			listViewScrollRect.StopMovement();
			yield return null;
			listViewScrollRect.normalizedPosition = global::UnityEngine.Vector2.one;
			listViewScrollRect.StopMovement();
		}
	}
}
