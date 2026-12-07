using System;
using UnityEngine;

namespace Sekai
{
	public class EventBreakTimeUtilityTest : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("シミュレーション設定")]
		private bool runSimulation;

		private void Start()
		{
			if (runSimulation)
			{
				RunSimulation();
			}
		}

		private void RunSimulation()
		{
			global::UnityEngine.Debug.Log("===== EventBreakTimeUtility シミュレーション開始 =====");
			global::UnityEngine.Debug.Log("\n===== 手動計算との比較 =====");
			SimulateScenario1();
			SimulateScenario2();
			SimulateScenario3();
			global::UnityEngine.Debug.Log("===== シミュレーション終了 =====");
		}

		private void TestWithActualUtility()
		{
		}

		private void SimulateScenario1()
		{
			global::UnityEngine.Debug.Log("\n--- シナリオ1: 休憩pt満タン状態 ---");
			global::UnityEngine.Debug.Log($"現在pt: {1000}/{1000}");
			global::UnityEngine.Debug.Log($"割合: {1f:P2} (期待値: 100%)");
		}

		private void SimulateScenario2()
		{
			global::UnityEngine.Debug.Log("\n--- シナリオ2: 休憩pt半分消費 ---");
			long num = global::System.DateTimeOffset.Now.ToUnixTimeMilliseconds();
			global::UnityEngine.Debug.Log($"現在pt: {500}/{1000}");
			global::UnityEngine.Debug.Log($"割合: {0.5f:P2} (期待値: 50%)");
			global::UnityEngine.Debug.Log($"次回回復まで: {15f:F2}分 (期待値: 約15分)");
			float num2 = CalculateTimeUntilFullRecoveryManual(500, 10, 30, num + -900000L, 0L, num);
			global::UnityEngine.Debug.Log($"全回復まで: {num2:F2}分");
			global::UnityEngine.Debug.Log($"全回復まで: {num2 / 60f:F2}時間");
			global::UnityEngine.Debug.Log($"  - あと{50}回で全回復");
			object[] array = new object[4] { 30, 50, 15f, null };
			object obj = num2;
			if (obj != null)
			{
				array[3] = obj;
				global::UnityEngine.Debug.Log(string.Format("  - 計算: ({0} * ({1} - 1)) + {2:F2} = {3:F2}分", array));
			}
			else
			{
				array[3] = obj;
				global::UnityEngine.Debug.Log(string.Format("  - 計算: ({0} * ({1} - 1)) + {2:F2} = {3:F2}分", array));
			}
		}

		private void SimulateScenario3()
		{
			global::UnityEngine.Debug.Log("\n--- シナリオ3: 休憩pt残りわずか + プレイ時間積立あり ---");
			long num = global::System.DateTimeOffset.Now.ToUnixTimeMilliseconds();
			global::UnityEngine.Debug.Log($"現在pt: {50}/{1000}");
			global::UnityEngine.Debug.Log($"割合: {0.05f:P2} (期待値: 5%)");
			global::UnityEngine.Debug.Log($"次回回復まで: {15f:F2}分");
			global::UnityEngine.Debug.Log("  - 前回減少から20分経過");
			global::UnityEngine.Debug.Log("  - プレイ時間5分積立あり");
			global::UnityEngine.Debug.Log("  - 実質経過時間: 20 - 5 = 15分");
			global::UnityEngine.Debug.Log($"  - 次回まで: 30 - 15 = {15f:F2}分 (期待値: 約15分)");
			float num2 = CalculateTimeUntilFullRecoveryManual(50, 10, 30, num + -1200000L, 300000L, num);
			global::UnityEngine.Debug.Log($"全回復まで: {num2:F2}分");
			global::UnityEngine.Debug.Log($"全回復まで: {num2 / 60f:F2}時間");
			global::UnityEngine.Debug.Log($"  - あと{5}回で全回復");
			object[] array = new object[4] { 30, 5, 15f, null };
			object obj = num2;
			if (obj != null)
			{
				array[3] = obj;
				global::UnityEngine.Debug.Log(string.Format("  - 計算: ({0} * ({1} - 1)) + {2:F2} = {3:F2}分", array));
			}
			else
			{
				array[3] = obj;
				global::UnityEngine.Debug.Log(string.Format("  - 計算: ({0} * ({1} - 1)) + {2:F2} = {3:F2}分", array));
			}
		}

		private float CalculateRatioManual(int currentPoint, int minPoint, int maxPoint)
		{
			if (maxPoint <= minPoint)
			{
				return 0f;
			}
			return (float)((currentPoint >= minPoint) ? (((currentPoint <= maxPoint) ? currentPoint : maxPoint) - minPoint) : 0) / (float)(maxPoint - minPoint);
		}

		private float CalculateTimeUntilNextRecoveryManual(long lastDecreaseAt, long playTimeUsedMillis, long currentTimeMillis, int decreaseMinutes)
		{
			float num = (float)decreaseMinutes + (float)(currentTimeMillis - (playTimeUsedMillis + lastDecreaseAt)) / -60000f;
			float num2 = 0f;
			float num3 = num;
			uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
			uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
			return (num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 & num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 > num2)) ? num2 : num3)))));
		}

		private float CalculateTimeUntilFullRecoveryManual(int currentPoint, int decreasePoint, int decreaseMinutes, long lastDecreaseAt, long playTimeUsedMillis, long currentTimeMillis)
		{
			if (currentPoint < 1)
			{
				return 0f;
			}
			if (decreasePoint < 1)
			{
				return 0f;
			}
			float num = (float)decreaseMinutes + (float)(currentTimeMillis - (playTimeUsedMillis + lastDecreaseAt)) / -60000f;
			float num2 = 0f;
			float num3 = num;
			uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
			uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
			float num6 = ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 & num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 > num2)) ? num2 : num3))))));
			int num7;
			if ((float)global::System.Math.Ceiling((float)currentPoint / (float)decreasePoint) == float.PositiveInfinity)
			{
				num7 = int.MaxValue;
			}
			else
			{
				float num8 = (float)global::System.Math.Ceiling((float)currentPoint / (float)decreasePoint);
				num7 = ((num8 == num8) ? ((!(num8 < 2.1474836E+09f)) ? int.MaxValue : ((num8 > -2.1474836E+09f) ? ((int)num8) : int.MinValue)) : 0) + -1;
			}
			float num9 = num6 + (float)(num7 * decreaseMinutes);
			float num10 = 0f;
			float num11 = num9;
			uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
			uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
			return (num11 == num10) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 & num13)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : ((!(num11 > num10)) ? num10 : num11)))));
		}
	}
}
