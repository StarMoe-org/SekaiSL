using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.Utility;

namespace Sekai
{
	public class MasterLessonMaterialCell : UIPartsSelectNumberItemCell
	{
		public class MasterLessonMaterialCellViewData : ViewData
		{
			private global::System.Collections.Generic.IReadOnlyList<global::Sekai.MasterLessonCost> MasterLessonCosts { get; }

			private global::System.Collections.Generic.IReadOnlyDictionary<int, int> CostQuantityTable { get; }

			public int MaxSelectableCostCount { get; }

			public global::System.Collections.Generic.IEnumerable<int> SelectedMasterLessonCostIds => global::Sekai.Utility.MasterLessonUtility.GetMasterLessonCostIds(CostQuantityTable, ItemSelectNum);

			public int SelectedMasterLessonCostCount => global::Sekai.Utility.MasterLessonUtility.GetMasterLessonCostCount(CostQuantityTable, ItemSelectNum);

			public int IncrementCostQuantity => global::Sekai.Utility.MasterLessonUtility.GetIncrementCostQuantity(CostQuantityTable, ItemSelectNum);

			public int DecrementCostQuantity => global::Sekai.Utility.MasterLessonUtility.GetDecrementCostQuantity(CostQuantityTable, ItemSelectNum);

			

			public MasterLessonMaterialCellViewData(int resourceId, global::System.Collections.Generic.IEnumerable<global::Sekai.MasterLessonCost> masterLessonCosts)
			{
				UserResource userResource = new UserResource(amount: global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MaterialList.FirstOrDefault((UserMaterial x) => x.materialId == resourceId)?.quantity ?? 0, id: resourceId, type: "material", level: 1);
				MasterLessonCosts = masterLessonCosts.OrderBy((MasterLessonCost x) => x.masterRank).ToList();
				CostQuantityTable = global::Sekai.Utility.MasterLessonUtility.GetCostQuantityTable(MasterLessonCosts);
				MaxSelectableCostCount = global::Sekai.Utility.MasterLessonUtility.GetMaxCostCount(CostQuantityTable, userResource.quantity);
				SetData(itemName: WordingManager.GetFormat("WORD_MULTIPLE_ITEM_FORMAT", global::Sekai.Utility.ResourceBoxUtility.GetResourceName(userResource), MasterLessonCosts[0].quantity), itemId: userResource.resourceId, itemNum: userResource.quantity, itemValue: 0, itemSelectNum: 0);
				UserResource = userResource;
			}

			public override void SetSliderMaxValueByMaxExp(int maxExp)
			{
				int num = MaxSelectableCostCount;
				SliderMaxValue = global::Sekai.Utility.MasterLessonUtility.GetTotalCost(CostQuantityTable, (maxExp >= 0) ? ((num >= maxExp) ? maxExp : num) : 0);
			}

			public int GetTotalCost(int count)
			{
				return global::Sekai.Utility.MasterLessonUtility.GetTotalCost(CostQuantityTable, count);
			}

			public int GetNearestCost(int value)
			{
				return global::Sekai.Utility.MasterLessonUtility.GetNearestCost(CostQuantityTable, value);
			}

			public global::System.Collections.Generic.IEnumerable<int> GetSelectedMasterLessonCostIds(int selectedMasterRank)
			{
				return from x in MasterLessonCosts.Where((MasterLessonCost x) => x.masterRank > selectedMasterRank).Take(global::Sekai.Utility.MasterLessonUtility.GetMasterLessonCostCount(CostQuantityTable, ItemSelectNum))
					select x.id;
			}
		}

		private new MasterLessonMaterialCellViewData ViewData
		{
			get
			{
				ViewData viewData = base.viewData;
				if (viewData != null)
				{
					bool flag = viewData is MasterLessonMaterialCellViewData;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
					MasterLessonMaterialCellViewData masterLessonMaterialCellViewData = viewData as MasterLessonMaterialCellViewData;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
				}
				return viewData as MasterLessonMaterialCellViewData;
			}
		}

		public override int GetValueChangeNum(float num)
		{
			MasterLessonMaterialCellViewData masterLessonMaterialCellViewData = ViewData;
			int value;
			if ((float)global::System.Math.Floor(num) == float.PositiveInfinity)
			{
				value = int.MinValue;
			}
			else
			{
				float num2 = (float)global::System.Math.Floor(num);
				value = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
			}
			int nearestCost = masterLessonMaterialCellViewData.GetNearestCost(value);
			int itemSelectNumMax = GetItemSelectNumMax();
			return (nearestCost >= 0) ? ((itemSelectNumMax >= nearestCost) ? nearestCost : itemSelectNumMax) : 0;
		}

		protected override int GetItemSelectNumMax()
		{
			int itemSelectNumMax = base.GetItemSelectNumMax();
			return ViewData.GetTotalCost(itemSelectNumMax);
		}

		private int GetClampSelectNum(int value)
		{
			int itemSelectNumMax = GetItemSelectNumMax();
			return (value >= 0) ? ((itemSelectNumMax >= value) ? value : itemSelectNumMax) : 0;
		}

		protected override void IncrementSelectNum()
		{
			int incrementCostQuantity = ViewData.IncrementCostQuantity;
			int itemSelectNumMax = GetItemSelectNumMax();
			UpdateItemSelectNum((incrementCostQuantity >= 0) ? ((itemSelectNumMax >= incrementCostQuantity) ? incrementCostQuantity : itemSelectNumMax) : 0);
		}

		protected override void DecrementSelectNum()
		{
			int decrementCostQuantity = ViewData.DecrementCostQuantity;
			int itemSelectNumMax = GetItemSelectNumMax();
			UpdateItemSelectNum((decrementCostQuantity >= 0) ? ((itemSelectNumMax >= decrementCostQuantity) ? decrementCostQuantity : itemSelectNumMax) : 0);
		}
	}
}
