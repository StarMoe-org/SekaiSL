namespace Sekai
{
	public static class ACUtility
	{
		private const string param_k = "AIzaSyCkCpweQ6j27g1DibN1fWnqUKrQH591cZ4";

		public static CDCParam GetStatus()
		{
			CDCParam cDCParam = new CDCParam();
			cDCParam.Execute();
			return cDCParam;
		}

		public static void SendStatus()
		{
			SendStatus(GetStatus());
		}

		public static void SendStatus(CDCParam param)
		{
			
			
		}
	}
}
