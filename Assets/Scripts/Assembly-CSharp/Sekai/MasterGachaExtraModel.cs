using CP;
using UnityEngine;

namespace Sekai
{
	public class MasterGachaExtraModel
	{
		public MasterGachaExtra master { get; private set; }

		public int Id => master.id;

		public int ResourceBoxId => master.resourceBoxId;

		private string gachaExtraResourceDisplayType => master.gachaExtraResourceDisplayType;

		

		public MasterGachaExtraModel(MasterGachaExtra master)
		{
			if (master != null)
			{
				this.master = master;
				
			}
			else
			{
				global::UnityEngine.Debug.LogError("MasterGachaExtra is null");
			}
		}
	}
}
