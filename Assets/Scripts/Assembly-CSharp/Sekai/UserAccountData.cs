namespace Sekai
{
	public class UserAccountData
	{
		public long UserId { get; set; }

		public string Credential { get; set; }

		public UserAccountData()
		{
			UserId = 0L;
			Credential = string.Empty;
		}
	}
}
