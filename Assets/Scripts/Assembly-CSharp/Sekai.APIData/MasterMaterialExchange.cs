using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMaterialExchange
	{
		public const string REFRESH_CYCLE_NONE = "none";

		public const string REFRESH_CYCLE_WEEKLY = "weekly";

		public const string REFRESH_CYCLE_MONTHLY = "monthly";

		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("materialExchangeSummaryId")]
		public int materialExchangeSummaryId;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("displayName")]
		public string displayName;

		[global::MessagePack.KeyAttribute("isDisplayQuantity")]
		public bool isDisplayQuantity;

		[global::MessagePack.KeyAttribute("thumbnailAssetbundleName")]
		public string thumbnailAssetbundleName;

		[global::MessagePack.KeyAttribute("resourceBoxId")]
		public int resourceBoxId;

		[global::MessagePack.KeyAttribute("refreshCycle")]
		public string refreshCycle;

		[global::MessagePack.KeyAttribute("exchangeLimit")]
		public int exchangeLimit;

		[global::MessagePack.KeyAttribute("startAt")]
		public long startAt;

		[global::MessagePack.KeyAttribute("endAt")]
		public long endAt;

		[global::MessagePack.KeyAttribute("costs")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMaterialExchangeCost> costs;

		[global::MessagePack.KeyAttribute("materialExchangeRelationParents")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMaterialExchangeRelationParent> materialExchangeRelationParents;

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public MasterMaterialExchangeCost GetMaterialExchangeCost(int materialExchangeCostGroupId)
		{
			global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMaterialExchangeCost> list = costs;
			if (list != null)
			{
				global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMaterialExchangeCost>.Enumerator enumerator = list.GetEnumerator();
				while (true)
				{
					try
					{
						if (enumerator.MoveNext())
						{
							if (enumerator.Current == null)
							{
								throw new global::System.NullReferenceException();
							}
							goto IL_00a6;
						}
					}
					catch (global::System.Exception ex)
					{
						enumerator.Dispose();
						if (ex == null)
						{
							break;
						}
						throw;
					}
					enumerator.Dispose();
					break;
					IL_00a6:
					if (enumerator.Current.costGroupId != materialExchangeCostGroupId)
					{
						continue;
					}
					((global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMaterialExchangeCost>.Enumerator)enumerator).Dispose();
					return enumerator.Current;
				}
			}
			return null;
		}
	}
}
