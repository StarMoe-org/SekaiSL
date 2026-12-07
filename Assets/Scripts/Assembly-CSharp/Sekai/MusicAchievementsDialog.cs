using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;

namespace Sekai
{
	public class MusicAchievementsDialog : Common1ButtonDialog
	{
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		internal sealed class _003C_003Ec__DisplayClass16_0
		{
			public global::System.Tuple<string, int, int> rank;

			internal bool _003CAddNewAchievements_003Eb__0(UserMusicAchievement x)
			{
				global::System.Tuple<string, int, int> tuple = rank;
				return x.musicAchievementId == tuple.Item2;
			}

			internal bool _003CAddNewAchievements_003Eb__1(UserMusicAchievement x)
			{
				global::System.Tuple<string, int, int> tuple = rank;
				return x.musicAchievementId == tuple.Item2;
			}
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		internal sealed class _003C_003Ec__DisplayClass16_1
		{
			public global::System.Tuple<int, int, int> combo;

			internal bool _003CAddNewAchievements_003Eb__2(UserMusicAchievement x)
			{
				global::System.Tuple<int, int, int> tuple = combo;
				return x.musicAchievementId == tuple.Item2;
			}

			internal bool _003CAddNewAchievements_003Eb__3(UserMusicAchievement x)
			{
				global::System.Tuple<int, int, int> tuple = combo;
				return x.musicAchievementId == tuple.Item2;
			}
		}

		[StructLayout((LayoutKind)3)]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private struct _003CAddNewAchievements_003Ed__16 : global::System.Runtime.CompilerServices.IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public MusicAchievementsDialog _003C_003E4__this;

			public UserMusicAchievement[] newAchievements;

			public UserMusicAchievement[] allAchievements;

			public int musicId;

			public MusicDifficulty diff;

			internal _003C_003Ec__DisplayClass16_0 _003C_003E8__1;

			internal _003C_003Ec__DisplayClass16_1 _003C_003E8__2;

			internal global::System.Collections.Generic.List<global::Sekai.UserMusicAchievement> _003CrestAchievements_003E5__2;

			internal int _003Cindex_003E5__3;

			internal global::Cysharp.Threading.Tasks.UniTask.Awaiter _003C_003Eu__1;

			internal global::System.Collections.Generic.List<global::System.Tuple<string, int, int>>.Enumerator _003C_003E7__wrap3;

			internal global::System.Collections.Generic.List<global::System.Tuple<int, int, int>>.Enumerator _003C_003E7__wrap4;

			public void MoveNext()
			{
				global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter6 = default;
				int num10 = default;
				bool flag6 = default;
				int num13 = default;
				bool flag8 = default;
				bool flag5 = default;
				global::System.Exception ex = default;
				global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter8 = default;
				bool flag7 = default;
				int num7;
				try
				{
					global::System.Collections.Generic.List<global::System.Tuple<string, int, int>>.Enumerator enumerator = default;
					global::System.Collections.Generic.List<global::System.Tuple<int, int, int>>.Enumerator enumerator2 = default;
					int num = _003C_003E1__state;
					MusicAchievementsDialog musicAchievementsDialog = _003C_003E4__this;
					if ((uint)num >= 4u)
					{
						musicAchievementsDialog.isPlaying = true;
						musicAchievementsDialog.animationCts = new global::System.Threading.CancellationTokenSource();
						_003CrestAchievements_003E5__2 = newAchievements.ToList();
					}
					bool flag = default;
					bool flag2 = default;
					global::System.Exception ex9;
					try
					{
						global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter3;
						bool flag4;
						global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter;
						if ((uint)num <= 3u)
						{
							switch (num)
							{
							case 3:
								break;
							default:
								awaiter3 = _003C_003Eu__1;
								_003C_003Eu__1 = default;
								_003C_003E1__state = -1;
								num = -1;
								flag4 = true;
								goto IL_0673;
							case 1:
								goto IL_0735;
							case 2:
								goto IL_0f23;
							}
							awaiter = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							_003C_003E1__state = -1;
							flag = true;
							goto IL_16d4;
						}
						UserMusicAchievement[] source = allAchievements;
						flag2 = (uint)num >> 31 != 0;
						global::System.Collections.Generic.List<global::Sekai.UserMusicAchievement> list = source.ToList();
						UserMusicAchievement[] array = newAchievements;
						flag2 = (uint)num >> 31 != 0;
						int num2 = array.Length;
						if (num2 >= 1)
						{
							long num3 = 0L;
							uint num4 = (uint)num2;
							while (true)
							{
								flag2 = (uint)num >> 31 != 0;
								if ((uint)num3 >= num4)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								flag2 = (uint)num >> 31 != 0;
								if (list == null)
								{
									throw new global::System.NullReferenceException();
								}
								UserMusicAchievement item = array[(nint)num3];
								flag2 = (uint)num >> 31 != 0;
								bool flag3 = list.Remove(item);
								int num5 = array.Length;
								if (num3 + 1L >= num5)
								{
									break;
								}
								num3++;
								num4 = (uint)num5;
							}
						}
						flag2 = (uint)num >> 31 != 0;
						int num6 = musicId;
						flag2 = (uint)num >> 31 != 0;
						UserMusicAchievement[] achievements = list.ToArray();
						flag2 = (uint)num >> 31 != 0;
						MusicDifficulty musicDifficulty = diff;
						flag2 = (uint)num >> 31 != 0;
						musicAchievementsDialog.SetUp(num6, achievements, musicDifficulty);
						flag2 = (uint)num >> 31 != 0;
						global::System.TimeSpan delayTimeSpan = global::System.TimeSpan.FromSeconds(0.5);
						flag2 = (uint)num >> 31 != 0;
						global::System.Threading.CancellationTokenSource animationCts = musicAchievementsDialog.animationCts;
						flag2 = (uint)num >> 31 != 0;
						flag2 = (uint)num >> 31 != 0;
						global::System.Threading.CancellationToken token = animationCts.Token;
						flag2 = (uint)num >> 31 != 0;
						global::Cysharp.Threading.Tasks.UniTask task = global::Cysharp.Threading.Tasks.UniTask.Delay(delayTimeSpan, ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token);
						flag2 = (uint)num >> 31 != 0;
						if (task.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
						{
							global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter2 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task);
							flag4 = (uint)num >> 31 != 0;
							awaiter3 = awaiter2;
							goto IL_0673;
						}
						_003C_003E1__state = 0;
						_003C_003Eu__1 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task);
						flag2 = false;
						global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter4 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task);
						flag2 = false;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter4, ref this);
						goto end_IL_00d7;
						IL_0df0:
						if (flag)
						{
							flag2 = flag;
							_003C_003E7__wrap3.Dispose();
						}
						int num8 = default;
						flag5 = default;
						int num9;
						if (ex == null)
						{
							if (num7 != 18)
							{
								ex9 = null;
								goto IL_1d60;
							}
							_003C_003E7__wrap3 = default;
							_003Cindex_003E5__3 = 0;
							flag2 = flag;
							global::System.Collections.Generic.List<global::System.Tuple<int, int, int>> currrentDisplayedCombo = musicAchievementsDialog.currrentDisplayedCombo;
							flag2 = flag;
							flag2 = flag;
							_003C_003E7__wrap4 = currrentDisplayedCombo.GetEnumerator();
							flag2 = flag;
							if (num8 == 2)
							{
								goto IL_0f23;
							}
							flag5 = flag;
							num9 = 0;
							goto IL_0f64;
						}
						flag2 = flag;
						throw ex;
						IL_0735:
						global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter5 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						_003C_003E1__state = -1;
						awaiter6 = awaiter5;
						flag6 = true;
						num10 = -1;
						int num11 = 1;
						goto IL_077f;
						IL_0f64:
						global::System.Exception ex3;
						try
						{
							_003C_003Ec__DisplayClass16_1 CS_0024_003C_003E8__locals4;
							int num12;
							switch (num9)
							{
							default:
							{
								flag = flag5;
								if (!_003C_003E7__wrap4.MoveNext())
								{
									break;
								}
								flag = flag5;
								flag = flag5;
								_003C_003E8__2 = new _003C_003Ec__DisplayClass16_1();
								flag = flag5;
								_003C_003Ec__DisplayClass16_1 obj = _003C_003E8__2;
								flag = flag5;
								obj.combo = ((global::System.Collections.Generic.List<global::System.Tuple<int, int, int>>.Enumerator)_003C_003E7__wrap4).Current;
								flag = flag5;
								flag = flag5;
								global::System.Collections.Generic.List<global::Sekai.MusicAchievementsCell> comboCellList = musicAchievementsDialog.comboCellList;
								flag = flag5;
								int index = _003Cindex_003E5__3;
								flag = flag5;
								MusicAchievementsCell musicAchievementsCell = comboCellList[index];
								flag = flag5;
								if (musicAchievementsCell.IsOpen)
								{
									flag = flag5;
								}
								else
								{
									UserMusicAchievement[] source2 = newAchievements;
									_003C_003Ec__DisplayClass16_1 CS_0024_003C_003E8__locals3 = _003C_003E8__2;
									flag = flag5;
									global::System.Func<global::Sekai.UserMusicAchievement, bool> predicate = (UserMusicAchievement x) =>
									{
										global::System.Tuple<int, int, int> tuple = CS_0024_003C_003E8__locals3.combo;
										return x.musicAchievementId == tuple.Item2;
									};
									flag = flag5;
									flag = flag5;
									if (source2.Any(predicate))
									{
										if (_003Cindex_003E5__3 == 0)
										{
											flag = flag5;
											goto IL_1344;
										}
										flag = flag5;
										global::System.TimeSpan delayTimeSpan2 = global::System.TimeSpan.FromSeconds(0.10000000149011612);
										flag = flag5;
										global::System.Threading.CancellationTokenSource animationCts2 = musicAchievementsDialog.animationCts;
										flag = flag5;
										flag = flag5;
										global::System.Threading.CancellationToken token2 = animationCts2.Token;
										flag = flag5;
										global::Cysharp.Threading.Tasks.UniTask task2 = global::Cysharp.Threading.Tasks.UniTask.Delay(delayTimeSpan2, ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token2);
										flag = flag5;
										flag = flag5;
										if (task2.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
										{
											global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter7 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task2);
											flag7 = flag5;
											awaiter8 = awaiter7;
											goto case 1;
										}
										_003C_003E1__state = 2;
										_003C_003Eu__1 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task2);
										flag = false;
										global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter9 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task2);
										flag = false;
										_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter9, ref this);
										goto IL_14bd;
									}
									flag = flag5;
								}
								goto IL_143e;
							}
							case 1:
								{
									flag = flag7;
									awaiter8.GetResult();
									flag = flag7;
									goto IL_1344;
								}
								IL_1344:
								musicAchievementsDialog.comboCellList[_003Cindex_003E5__3].PlayAnimation(musicAchievementsDialog.animationCts.Token).Forget();
								CS_0024_003C_003E8__locals4 = _003C_003E8__2;
								num12 = _003CrestAchievements_003E5__2.RemoveAll((UserMusicAchievement x) =>
								{
									global::System.Tuple<int, int, int> tupleLocal2 = CS_0024_003C_003E8__locals4.combo;
									return x.musicAchievementId == tupleLocal2.Item2;
								});
								goto IL_143e;
								IL_143e:
								_003C_003E8__2 = null;
								_003Cindex_003E5__3++;
								flag5 = flag;
								goto default;
							}
						}
						catch (global::System.Exception ex2)
						{
							ex3 = ex2;
							num7 = 0;
							goto IL_14da;
						}
						flag = flag5;
						ex3 = null;
						num7 = 25;
						goto IL_14da;
						IL_14bd:
						flag = false;
						ex3 = null;
						num7 = 11;
						goto IL_14da;
						IL_0f23:
						global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter10 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						_003C_003E1__state = -1;
						awaiter8 = awaiter10;
						flag7 = true;
						num9 = 1;
						goto IL_0f64;
						IL_0673:
						flag2 = flag4;
						awaiter3.GetResult();
						_003Cindex_003E5__3 = 0;
						flag2 = flag4;
						global::System.Collections.Generic.List<global::System.Tuple<string, int, int>> rankTaple = musicAchievementsDialog.rankTaple;
						flag2 = flag4;
						flag2 = flag4;
						_003C_003E7__wrap3 = rankTaple.GetEnumerator();
						flag2 = flag4;
						if (num == 1)
						{
							goto IL_0735;
						}
						flag8 = flag4;
						num13 = num;
						num11 = 0;
						goto IL_077f;
						IL_0dca:
						flag = false;
						ex = null;
						num7 = 11;
						num8 = 1;
						goto IL_0df0;
						IL_077f:
						try
						{
							int num14;
							switch (num11)
							{
							default:
							{
								flag = flag8;
								num8 = num13;
								if (!_003C_003E7__wrap3.MoveNext())
								{
									break;
								}
								flag = flag8;
								num8 = num13;
								flag = flag8;
								num8 = num13;
								_003C_003E8__1 = new _003C_003Ec__DisplayClass16_0();
								flag = flag8;
								num8 = num13;
								_003C_003Ec__DisplayClass16_0 obj2 = _003C_003E8__1;
								flag = flag8;
								num8 = num13;
								obj2.rank = ((global::System.Collections.Generic.List<global::System.Tuple<string, int, int>>.Enumerator)_003C_003E7__wrap3).Current;
								flag = flag8;
								num8 = num13;
								flag = flag8;
								num8 = num13;
								global::System.Collections.Generic.List<global::Sekai.MusicAchievementsCell> rankCellList = musicAchievementsDialog.rankCellList;
								flag = flag8;
								num8 = num13;
								int index2 = _003Cindex_003E5__3;
								flag = flag8;
								num8 = num13;
								MusicAchievementsCell musicAchievementsCell2 = rankCellList[index2];
								flag = flag8;
								num8 = num13;
								if (musicAchievementsCell2.IsOpen)
								{
									flag = flag8;
									num8 = num13;
								}
								else
								{
									UserMusicAchievement[] source3 = newAchievements;
									_003C_003Ec__DisplayClass16_0 CS_0024_003C_003E8__locals5 = _003C_003E8__1;
									flag = flag8;
									num8 = num13;
									global::System.Func<global::Sekai.UserMusicAchievement, bool> predicate2 = (UserMusicAchievement x) =>
									{
										global::System.Tuple<string, int, int> tupleLocal3 = CS_0024_003C_003E8__locals5.rank;
										return x.musicAchievementId == tupleLocal3.Item2;
									};
									flag = flag8;
									num8 = num13;
									flag = flag8;
									num8 = num13;
									if (source3.Any(predicate2))
									{
										if (_003Cindex_003E5__3 == 0)
										{
											flag = flag8;
											num8 = num13;
											goto IL_0c41;
										}
										flag = flag8;
										num8 = num13;
										global::System.TimeSpan delayTimeSpan3 = global::System.TimeSpan.FromSeconds(0.10000000149011612);
										flag = flag8;
										num8 = num13;
										global::System.Threading.CancellationTokenSource animationCts3 = musicAchievementsDialog.animationCts;
										flag = flag8;
										num8 = num13;
										flag = flag8;
										num8 = num13;
										global::System.Threading.CancellationToken token3 = animationCts3.Token;
										flag = flag8;
										num8 = num13;
										global::Cysharp.Threading.Tasks.UniTask task3 = global::Cysharp.Threading.Tasks.UniTask.Delay(delayTimeSpan3, ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token3);
										flag = flag8;
										num8 = num13;
										flag = flag8;
										num8 = num13;
										if (task3.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
										{
											global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter11 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task3);
											bool flag9 = flag8;
											num10 = num13;
											flag6 = flag9;
											awaiter6 = awaiter11;
											goto case 1;
										}
										_003C_003E1__state = 1;
										_003C_003Eu__1 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task3);
										flag = false;
										num8 = 1;
										global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter12 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task3);
										flag = false;
										num8 = 1;
										_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter12, ref this);
										goto IL_0dca;
									}
									flag = flag8;
									num8 = num13;
								}
								goto IL_0d3b;
							}
							case 1:
								{
									flag = flag6;
									num8 = num10;
									awaiter6.GetResult();
									flag = flag6;
									num8 = num10;
									goto IL_0c41;
								}
								IL_0c41:
								musicAchievementsDialog.rankCellList[_003Cindex_003E5__3].PlayAnimation(musicAchievementsDialog.animationCts.Token).Forget();
								Sekai.MusicAchievementsDialog._003C_003Ec__DisplayClass16_0 _003C_003E8__1Capture = _003C_003E8__1;
								num14 = _003CrestAchievements_003E5__2.RemoveAll((UserMusicAchievement x) =>
								{
									global::System.Tuple<string, int, int> tupleLocal4 = _003C_003E8__1Capture.rank;
									return x.musicAchievementId == tupleLocal4.Item2;
								});
								goto IL_0d3b;
								IL_0d3b:
								_003C_003E8__1 = null;
								_003Cindex_003E5__3++;
								flag8 = flag;
								num13 = num8;
								goto default;
							}
						}
						catch (global::System.Exception ex4)
						{
							ex = ex4;
							num7 = 0;
							goto IL_0df0;
						}
						flag = flag8;
						ex = null;
						num7 = 18;
						num8 = num13;
						goto IL_0df0;
						IL_14da:
						if (flag)
						{
							flag2 = flag;
							_003C_003E7__wrap4.Dispose();
						}
						if (ex3 != null)
						{
							flag2 = flag;
							throw ex3;
						}
						if (num7 != 25)
						{
							ex9 = null;
							goto IL_1d60;
						}
						_003C_003E7__wrap4 = default;
						flag2 = flag;
						global::System.TimeSpan delayTimeSpan4 = global::System.TimeSpan.FromSeconds(0.7);
						flag2 = flag;
						global::System.Threading.CancellationTokenSource animationCts4 = musicAchievementsDialog.animationCts;
						flag2 = flag;
						flag2 = flag;
						global::System.Threading.CancellationToken token4 = animationCts4.Token;
						flag2 = flag;
						global::Cysharp.Threading.Tasks.UniTask task4 = global::Cysharp.Threading.Tasks.UniTask.Delay(delayTimeSpan4, ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token4);
						flag2 = flag;
						flag2 = flag;
						if (task4.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
						{
							awaiter = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task4);
						}
						else
						{
							_003C_003E1__state = 3;
							_003C_003Eu__1 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task4);
							flag2 = false;
							global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter13 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task4);
							flag2 = false;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter13, ref this);
							goto end_IL_00d7;
						}
						IL_16d4:
						flag2 = flag;
						awaiter.GetResult();
						ex9 = null;
						num7 = 37;
						goto IL_1d60;
						end_IL_00d7:;
					}
					catch (global::System.Exception ex5)
					{
						try
						{
							global::System.Exception ex7;
							if (ex5 is object)
							{
								enumerator = musicAchievementsDialog.rankTaple.GetEnumerator();
								int num15 = 0;
								try
								{
									while (enumerator.MoveNext())
									{
										global::System.Tuple<string, int, int> current = enumerator.Current;
										global::System.Tuple<string, int, int> rank = current;
										if (!musicAchievementsDialog.rankCellList[num15].IsOpen && _003CrestAchievements_003E5__2.Any((UserMusicAchievement x) =>
										{
											global::System.Tuple<string, int, int> tupleLocal5 = rank;
											return x.musicAchievementId == tupleLocal5.Item2;
										}))
										{
											musicAchievementsDialog.rankCellList[num15].PlayAnimation(musicAchievementsDialog.animationCts.Token).Forget();
										}
										num15++;
									}
								}
								finally
								{
									if (flag2)
									{
										enumerator.Dispose();
									}
								}
								enumerator2 = musicAchievementsDialog.currrentDisplayedCombo.GetEnumerator();
								int num16 = 0;
								try
								{
									while (enumerator2.MoveNext())
									{
										global::System.Tuple<int, int, int> combo = enumerator2.Current;
										if (!musicAchievementsDialog.comboCellList[num16].IsOpen && _003CrestAchievements_003E5__2.Any((UserMusicAchievement x) =>
										{
											global::System.Tuple<int, int, int> tupleLocal6 = combo;
											return x.musicAchievementId == tupleLocal6.Item2;
										}))
										{
											musicAchievementsDialog.comboCellList[num16].PlayAnimation(musicAchievementsDialog.animationCts.Token).Forget();
										}
										num16++;
									}
								}
								catch (global::System.Exception ex6)
								{
									ex7 = ex6;
									goto IL_1c4a;
								}
								ex7 = null;
							}
							else
							{
								throw ex5;
							}
							IL_1c4a:
							if (flag2)
							{
								enumerator2.Dispose();
							}
							if (ex7 != null)
							{
								throw ex7;
							}
						}
						catch (global::System.Exception ex8)
						{
							ex9 = ex8;
							flag = flag2;
							num7 = 0;
							goto IL_1d60;
						}
						flag = flag2;
						ex9 = null;
						num7 = 37;
						goto IL_1d60;
					}
					flag = false;
					ex9 = null;
					num7 = 11;
					IL_1d60:
					if (flag)
					{
						musicAchievementsDialog.userMusicAchievements = allAchievements;
						musicAchievementsDialog.SetDifficultyComboData(musicAchievementsDialog.GetComboByDifficulty(diff));
						musicAchievementsDialog.SetScoreRankData(musicAchievementsDialog.rankTaple);
						musicAchievementsDialog.OnStartRewordDialog?.Invoke();
						musicAchievementsDialog.TabEnable(b: true);
						musicAchievementsDialog.positiveButton.enabled = true;
						musicAchievementsDialog.isPlaying = false;
					}
					if (ex9 != null)
					{
						throw ex9;
					}
				}
				catch (global::System.Exception exception)
				{
					_003C_003E1__state = -2;
					_003CrestAchievements_003E5__2 = null;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				if (num7 == 37)
				{
					_003C_003E1__state = -2;
					_003CrestAchievements_003E5__2 = null;
					_003C_003Et__builder.SetResult();
				}
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			public void SetStateMachine(global::System.Runtime.CompilerServices.IAsyncStateMachine stateMachine)
			{
				_003C_003Et__builder.SetStateMachine(stateMachine);
			}
		}

		public global::System.Action OnStartRewordDialog;

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::Sekai.MusicAchievementsTab> tabList;

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::Sekai.MusicAchievementsCell> comboCellList;

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::Sekai.MusicAchievementsCell> rankCellList;

		private global::System.Collections.Generic.List<global::System.Tuple<int, int, int>> currrentDisplayedCombo;

		private global::System.Collections.Generic.Dictionary<global::Sekai.MusicDifficulty, global::System.Collections.Generic.List<global::System.Tuple<int, int, int>>> musicDifficultyComboDic;

		private global::System.Collections.Generic.List<global::System.Tuple<string, int, int>> rankTaple;

		private UserMusicAchievement[] userMusicAchievements;

		private static string[] rankString = new string[4] { "C", "B", "A", "S" };

		private bool isPlaying;

		private global::System.Threading.CancellationTokenSource animationCts;

		protected override void Awake()
		{
			base.Awake();
			currrentDisplayedCombo = new global::System.Collections.Generic.List<global::System.Tuple<int, int, int>>();
			rankTaple = new global::System.Collections.Generic.List<global::System.Tuple<string, int, int>>();
		}

		private void SetupMusicDifficultyComboDic(MasterMusicAllModel musicAllModel)
		{
			musicDifficultyComboDic = musicAllModel.MusicDifficulties.ToDictionary((MasterMusicDifficultyModel x) => x.MusicDifficulty, (MasterMusicDifficultyModel _) => new global::System.Collections.Generic.List<global::System.Tuple<int, int, int>>());
		}

		private void SetupUI(MasterMusicAllModel musicAllModel)
		{
			global::System.Collections.Generic.List<global::Sekai.MusicAchievementsTab>.Enumerator enumerator = tabList.GetEnumerator();
			int num = 1;
			try
			{
				while (enumerator.MoveNext())
				{
					MusicAchievementsTab current = enumerator.Current;
					object obj = global::System.Enum.ToObject(typeof(MusicDifficulty), num);
					if (obj == null)
					{
						throw new global::System.NullReferenceException();
					}
					MusicDifficulty difficulty = (MusicDifficulty)obj;
					MasterMusicDifficultyModel masterMusicDifficulty = musicAllModel.GetMasterMusicDifficulty(difficulty);
					current.Difficulty = difficulty;
					current.OnClickCallBack = TabClick;
					current.Setup(masterMusicDifficulty);
					num++;
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			tabList[0].Open();
		}

		private void TabEnable(bool b)
		{
			foreach (MusicAchievementsTab tab in tabList)
			{
				tab.button.enabled = b;
			}
			foreach (MusicAchievementsCell comboCell in comboCellList)
			{
				comboCell.button.enabled = b;
			}
			foreach (MusicAchievementsCell rankCell in rankCellList)
			{
				rankCell.button.enabled = b;
			}
		}

		private global::System.Collections.Generic.List<global::System.Tuple<int, int, int>> GetComboByDifficulty(MusicDifficulty diff)
		{
			return musicDifficultyComboDic[diff];
		}

		[global::System.Runtime.CompilerServices.AsyncStateMachineAttribute(typeof(_003CAddNewAchievements_003Ed__16))]
		public global::Cysharp.Threading.Tasks.UniTask AddNewAchievements(int musicId, UserMusicAchievement[] newAchievements, UserMusicAchievement[] allAchievements, MusicDifficulty diff = MusicDifficulty.easy)
		{
			_003CAddNewAchievements_003Ed__16 obj = new _003CAddNewAchievements_003Ed__16
			{
				_003C_003E1__state = -1,
				_003C_003E4__this = this,
				newAchievements = newAchievements,
				allAchievements = allAchievements,
				musicId = musicId,
				diff = diff
			};
			obj.MoveNext();
			return ((global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder)obj._003C_003Et__builder).Task;
		}

		public void SetUp(int musicId, UserMusicAchievement[] achievements, MusicDifficulty diff = MusicDifficulty.easy)
		{
			MasterMusicAll masterMusicAll = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(musicId);
			MasterMusicAllModel masterMusicAllModel = new MasterMusicAllModel(masterMusicAll);
			if (masterMusicAllModel.ExistDifficulty(diff))
			{
				SetupMusicDifficultyComboDic(masterMusicAllModel);
				SetupUI(masterMusicAllModel);
				MasterMusicAchievement[] musicAchievements = masterMusicAll.musicAchievements;
				if (musicAchievements.Length >= 1)
				{
					long num = 0L;
					while (true)
					{
						MasterMusicAchievement ac = musicAchievements[(nint)num];
						SetupCombo(masterMusicAllModel, ac);
						SetupScoreRank(null, ac);
						if (num + 1L >= musicAchievements.Length)
						{
							break;
						}
						num++;
					}
				}
				userMusicAchievements = achievements;
				SetDifficultyComboData(musicDifficultyComboDic[diff]);
				SetScoreRankData(rankTaple);
				TabClick(diff);
				SetupAppendTab(masterMusicAllModel);
				tabList[(int)(diff + -1)].Open();
			}
			else
			{
				Close();
			}
		}

		private void SetupAppendTab(MasterMusicAllModel musicAllModel)
		{
			MusicAchievementsTab musicAchievementsTab = tabList.FirstOrDefault((MusicAchievementsTab x) => x.Difficulty == MusicDifficulty.append);
			if (!(musicAchievementsTab == null))
			{
				if (musicAllModel.ExistsAppend)
				{
					musicAchievementsTab.Show();
				}
				else
				{
					musicAchievementsTab.Hide();
				}
			}
		}

		private void SetupCombo(MasterMusicAllModel musicAllModel, MasterMusicAchievement ac)
		{
			if (!(ac.musicAchievementType != "combo") && musicAllModel.ExistDifficulty(ac.MusicDifficulty))
			{
				int totalNoteCount = MusicUtility.GetMasterMusicDifficulty(musicAllModel.Id, ac.MusicDifficulty).totalNoteCount;
				global::System.Collections.Generic.List<global::System.Tuple<int, int, int>> list = musicDifficultyComboDic[ac.MusicDifficulty];
				float num = float.Parse(ac.musicAchievementTypeValue);
				int id = ac.id;
				int resourceBoxId = ac.resourceBoxId;
				int item;
				if ((float)global::System.Math.Floor(num * (float)totalNoteCount) == float.PositiveInfinity)
				{
					item = int.MinValue;
				}
				else
				{
					float num2 = (float)global::System.Math.Floor(num * (float)totalNoteCount);
					item = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
				}
				list.Add(new global::System.Tuple<int, int, int>(item, id, resourceBoxId));
			}
		}

		private void SetupScoreRank(MasterMusicAllModel musicAllModel, MasterMusicAchievement ac)
		{
			if (ac.musicAchievementType == "score_rank")
			{
				rankTaple.Add(new global::System.Tuple<string, int, int>(ac.musicAchievementTypeValue, ac.id, ac.resourceBoxId));
			}
		}

		private bool IsClearAchievements(int id)
		{
			UserMusicAchievement[] array = userMusicAchievements;
			if (array != null)
			{
				int num = array.Length;
				if (num < 1)
				{
					return false;
				}
				long num2 = 0L;
				int num3 = 0;
				int musicAchievementId;
				while (true)
				{
					musicAchievementId = array[(nint)num2].musicAchievementId;
					if (num3 + 1 >= num)
					{
						return musicAchievementId == id;
					}
					if (musicAchievementId == id)
					{
						break;
					}
					num2++;
					num3++;
				}
				return musicAchievementId == id;
			}
			return false;
		}

		private void SetScoreRankData(global::System.Collections.Generic.List<global::System.Tuple<string, int, int>> rankList)
		{
			rankCellList[0].Setup(IsClearAchievements(rankList[0].Item2), rankList[0].Item3);
			rankCellList[1].Setup(IsClearAchievements(rankList[1].Item2), rankList[1].Item3);
			rankCellList[2].Setup(IsClearAchievements(rankList[2].Item2), rankList[2].Item3);
			rankCellList[3].Setup(IsClearAchievements(rankList[3].Item2), rankList[3].Item3);
		}

		private void SetDifficultyComboData(global::System.Collections.Generic.List<global::System.Tuple<int, int, int>> difficultyList)
		{
			comboCellList[0].Setup(difficultyList[0].Item1.ToString(), IsClearAchievements(difficultyList[0].Item2), difficultyList[0].Item3);
			comboCellList[1].Setup(difficultyList[1].Item1.ToString(), IsClearAchievements(difficultyList[1].Item2), difficultyList[1].Item3);
			comboCellList[2].Setup(difficultyList[2].Item1.ToString(), IsClearAchievements(difficultyList[2].Item2), difficultyList[2].Item3);
			comboCellList[3].Setup(string.Format(WordingManager.Get("WORD_FULL")), IsClearAchievements(difficultyList[3].Item2), difficultyList[3].Item3);
		}

		private void ChangeTab(MusicDifficulty diff)
		{
			SetDifficultyComboData(musicDifficultyComboDic[diff]);
			currrentDisplayedCombo = musicDifficultyComboDic[diff];
		}

		private void TabClick(MusicDifficulty diff)
		{
			foreach (MusicAchievementsTab tab in tabList)
			{
				tab.Close();
			}
			ChangeTab(diff);
		}

		protected override void OnClickOK()
		{
			if (isPlaying)
			{
				animationCts?.Cancel();
			}
			else
			{
				base.OnClickOK();
			}
		}
	}
}
