using System;
using System.Collections.Generic;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;

namespace Sekai
{
	public class LiveBonusNoticeState : InsertNoticeStateBase
	{
		private readonly float maxAnimationWaitTimeSec;

		private global::System.Threading.CancellationTokenSource cancelSource;

		private global::System.Collections.Generic.List<global::Sekai.InsertNoticeRoot> notices = new global::System.Collections.Generic.List<global::Sekai.InsertNoticeRoot>();

		private int requestNoticeCount;

		

		public void AddNoticeData(global::System.Collections.Generic.List<(string name, int count)> data)
		{
			string format = WordingManager.Get("MSG_GIVE_LIVE_BONUS");
			if (data.Count < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				(string, int) tuple = data[num];
				AnimationAsync(message: string.Format(arg1: data[num].count, format: format, arg0: tuple.Item1), cancelToken: cancelSource.Token).Forget();
				requestNoticeCount++;
				if (num + 1 >= data.Count)
				{
					break;
				}
				num++;
			}
		}

		public override void OnEnter()
		{
			cancelSource = new global::System.Threading.CancellationTokenSource();
			
			
			int num = 0;
			global::System.Collections.Generic.List<global::Sekai.InsertNoticeRoot> list2;
			while (true)
			{
				
				
				list2 = notices;
				
				
				
				num++;
			}
			
			
			
			
			
		}

		public override void OnExit()
		{
			cancelSource?.Cancel();
			cancelSource = null;
			
			
			global::System.Collections.Generic.List<global::Sekai.InsertNoticeRoot> list = notices;
			int count = list.Count;
			list.Clear();
			notices = null;
			requestNoticeCount = 0;
		}

		private async global::Cysharp.Threading.Tasks.UniTask AnimationAsync(global::System.Threading.CancellationToken cancelToken, string message)
		{
			int runIndex = -1;
			while (!cancelToken.IsCancellationRequested && (uint)runIndex >> 31 << 31 != 0)
			{
				global::System.Collections.Generic.List<global::Sekai.InsertNoticeRoot> list = notices;
				int num = 0;
				bool flag = false;
				while (true)
				{
					if (num < list.Count)
					{
						if (list[num] == null)
						{
							list = notices;
							int num2 = num + 1;
							flag = (uint)(num + 1) >> 31 != 0;
							num = num2;
							continue;
						}
						runIndex = num;
						if (!flag)
						{
							break;
						}
					}
					else if ((uint)runIndex >> 31 << 31 == 0)
					{
						break;
					}
					await global::Cysharp.Threading.Tasks.UniTask.DelayFrame(1);
					break;
				}
			}
			if (cancelToken.IsCancellationRequested)
			{
				return;
			}
			try
			{
				InsertNoticeRoot notice = notices[runIndex];
				notices[runIndex] = null;
				notice.Refresh();
				notice.LiveBonusNoticeCell.gameObject.SetActive(value: true);
				notice.LiveBonusNoticeCell.Refresh(message);
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_REWARD_DIALOG_OPEN");
				await notice.PlayInAnime();
				if (!cancelToken.IsCancellationRequested)
				{
					
				}
				if (!cancelToken.IsCancellationRequested)
				{
					await notice.PlayOutAnime();
				}
				notices[runIndex] = notice;
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
			int num3 = requestNoticeCount;
			requestNoticeCount = num3 + -1;
			if (num3 + -1 <= 0 && !cancelToken.IsCancellationRequested)
			{
				
			}
		}
	}
}
