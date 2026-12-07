using SGE.SSS;

namespace Sekai
{
	public class CDCParam
	{
		public string Ics { get; private set; }

		public bool Ijb { get; private set; }

		public bool Hig { get; private set; }

		public string Msl { get; private set; }

		public bool Ida { get; private set; }

		public string Acs { get; private set; }

		public bool Per { get; private set; }

		public bool Imu { get; private set; }

		public bool Ir { get; private set; }

		public void Execute()
		{
			Acs = global::SGE.SSS.Anatomia.GetString(global::SGE.SSS.Anatomia.CName, global::SGE.SSS.Anatomia.StringType.s);
			Per = global::SGE.SSS.Anatomia.GetBoolean(global::SGE.SSS.Anatomia.CName, global::SGE.SSS.Anatomia.BooleanType.p);
			Imu = global::SGE.SSS.Anatomia.GetBoolean(global::SGE.SSS.Anatomia.CName, global::SGE.SSS.Anatomia.BooleanType.e);
			Ir = global::SGE.SSS.Anatomia.GetBoolean(global::SGE.SSS.Anatomia.CName, global::SGE.SSS.Anatomia.BooleanType.r);
			Ida = global::SGE.SSS.Anatomia.GetBoolean(global::SGE.SSS.Anatomia.CName, global::SGE.SSS.Anatomia.BooleanType.d);
		}
	}
}
