using System;
using CP;
using UnityEngine;

namespace Sekai
{
	public class MasterLessonResultSubWindowDialog 
	{
		public class DataShip : DataShipBase
		{
			public int MasterRankBefore { get; }

			public int MasterRankAfter { get; }

			public DataShip(int cardId, int masterRankBefore, int masterRankAfter)
				: base(cardId)
			{
				CardDeckCutOutViewDataBase cardViewData = CardViewData;
				MasterRankBefore = masterRankBefore;
				MasterRankAfter = masterRankAfter;
				int masterRankBonus = CardUtility.GetMasterRankBonus(cardViewData.MasterCard, masterRankBefore + 1, masterRankAfter);
				BeforeTotalParam = AfterTotalParam - masterRankBonus;
			}
		}

		[global::UnityEngine.SerializeField]
		private UIPartsMasterLevel[] masterLevels;

		protected  string EffectCueName => "SE_MASTER_RANK_RESULT_EFFECT2";

		protected  void InitializeView()
		{
			
			UIPartsMasterLevel[] array = masterLevels;
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UIPartsMasterLevel uIPartsMasterLevel = array[(nint)num];
				uIPartsMasterLevel.IsShowZero = true;
				
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		protected  void SetupEffectView()
		{
			
			SetupRankUpView();
		}

		private void SetupRankUpView()
		{
			UIPartsMasterLevel[] array = masterLevels;
			int num = array.Length;
			if (num < 1)
			{
				return;
			}
			int num2 = 0;
			long num3 = 0L;
			while (true)
			{
				if ((uint)num2 >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				
				
				
				num = array.Length;
				if (num2 + 1 >= num)
				{
					break;
				}
				num3 = (uint)(num2 + 1);
				num2++;
			}
		}

		protected  void CloseProcess()
		{
			
			
		}
	}
}
