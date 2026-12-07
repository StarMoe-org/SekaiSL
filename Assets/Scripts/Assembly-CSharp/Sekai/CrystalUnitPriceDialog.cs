using System.Collections.Generic;
using CP;

using UnityEngine;

namespace Sekai
{
	public class CrystalUnitPriceDialog : Common1ButtonDialog
	{
		

		public void Setup()
		{
			ChargedCurrency chargedCurrency = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.chargedCurrency;
			
			UserGamedata.PaidUnitPrice[] paidUnitPrices2;
			if (chargedCurrency != null)
			{
				global::System.Collections.Generic.List<global::Sekai.UserGamedata.PaidUnitPrice> paidUnitPrices = chargedCurrency.paidUnitPrices;
				
				paidUnitPrices2 = paidUnitPrices?.ToArray();
			}
			else
			{
				
				paidUnitPrices2 = null;
			}
			
		}
	}
}
