using System;
using Beebyte.Obfuscator;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	[global::Beebyte.Obfuscator.SkipAttribute]
	public class UserMvDeckData
	{
		private static UserMvDeckData cache;

		[global::MessagePack.KeyAttribute("UserMVDeck")]
		public UserMvDeck[] UserMvDecks { get; set; }

		public UserMvDeckData()
		{
			UserMvDecks = CreateUserMvDeck();
		}

		public static UserMvDeckData LoadFromStorage()
		{
			UserMvDeckData userMvDeckData = cache;
			if (userMvDeckData == null)
			{
				UserMvDeckData userMvDeckData2 = PersistentDataUtility.Load<UserMvDeckData>();
				if (userMvDeckData2 == null)
				{
					userMvDeckData2 = new UserMvDeckData();
				}
				userMvDeckData2.SetDefaultValueIfNeeded();
				cache = userMvDeckData2;
				userMvDeckData = cache;
			}
			return userMvDeckData;
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public static void SaveToStorage(UserMvDeckData data)
		{
			bool flag = PersistentDataUtility.Save(data);
			cache = null;
		}

		public static void Delete()
		{
			PersistentDataUtility.Delete<UserMvDeckData>();
			DeleteCache();
		}

		public static void DeleteCache()
		{
			cache = null;
		}

		private void SetDefaultValueIfNeeded()
		{
			if (UserMvDecks == null)
			{
				UserMvDecks = CreateUserMvDeck();
			}
		}

		private UserMvDeck[] CreateUserMvDeck()
		{
			UserMvDeck[] array = new UserMvDeck[10];
			long num = -10L;
			long num2 = 0L;
			while (true)
			{
				UserMvDeck userMvDeck = new UserMvDeck(0, 0);
				if (array == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (userMvDeck != null && !(userMvDeck is UserMvDeck))
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				if ((uint)(num + 10L) >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array[(nint)num2] = userMvDeck;
				if ((ulong)num >= ulong.MaxValue)
				{
					break;
				}
				num++;
				num2++;
			}
			return array;
		}
	}
}
