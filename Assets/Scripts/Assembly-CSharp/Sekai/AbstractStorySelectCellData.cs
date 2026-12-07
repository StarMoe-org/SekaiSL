using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Cysharp.Threading.Tasks;

namespace Sekai
{
	public abstract class AbstractStorySelectCellData : IStorySelectCellData, global::System.IEquatable<global::Sekai.IStorySelectCellData>
	{
		private static readonly global::System.Collections.Generic.Dictionary<global::Sekai.StoryType, int> DisplayOrderDictionary = new global::System.Collections.Generic.Dictionary<global::Sekai.StoryType, int>
		{
			{
				StoryType.unit_story,
				0
			},
			{
				StoryType.event_story,
				1
			}
		};

		private readonly global::System.Action onDecideCallback;

		public IMasterStory MasterStory { get; }

		public abstract string Summary { get; }

		public bool IsKeyStory { get; protected set; }

		public bool ShowsInHolding { get; }

		public UnitType UnitType { get; protected set; }

		public abstract int StoryId { get; }

		public abstract string BannerAssetBundleName { get; }

		public abstract string BannerFileName { get; }

		public abstract string CharaAssetBundleName { get; }

		public abstract string CharaFileName { get; }

		public abstract string LogoAssetBundleName { get; }

		public abstract string LogoFileName { get; }

		public abstract string BackgroundBundleName { get; }

		public abstract string BackgroundFileName { get; }

		public abstract string BgmBundleName { get; }

		public abstract string BgmName { get; }

		public abstract bool NeedsCheckUnread { get; }

		public int DisplayOrder
		{
			get
			{
				IMasterStory masterStory = MasterStory;
				return DisplayOrderDictionary[masterStory.StoryType];
			}
		}

		protected AbstractStorySelectCellData(IMasterStory master, bool showsInHolding, global::System.Action onDecideCallback)
		{
			MasterStory = master;
			this.onDecideCallback = onDecideCallback;
			ShowsInHolding = showsInHolding;
		}

		public void OnDecideCallback()
		{
			onDecideCallback?.Invoke();
		}

		

		

		public bool IsAppearCharacters(int[] charaIds)
		{
			
			int num = charaIds.Length;
			if (num < 1)
			{
				return num <= 0;
			}
			bool flag = num > 0;
			uint num2 = (uint)num;
			long num3 = 0L;
			int num4;
			while (true)
			{
				if ((uint)num3 >= num2)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				
				{
					return !flag;
				}
				num4 = charaIds.Length;
				if (num3 + 1L >= num4)
				{
					break;
				}
				long num5 = num3 + 1L;
				flag = num3 + 1L < num4;
				num2 = (uint)num4;
				num3 = num5;
			}
			return num3 + 1L >= num4;
		}

		public virtual bool IsFiltered(UnitType unitType)
		{
			return unitType == UnitType.any;
		}

		public override int GetHashCode()
		{
			return MasterStory.GetHashCode();
		}

		bool global::System.IEquatable<global::Sekai.IStorySelectCellData>.Equals(IStorySelectCellData other)
		{
			return EqualsProcess(other);
		}

		protected virtual bool EqualsProcess(IStorySelectCellData other)
		{
			if (other != null)
			{
				return MasterStory.Equals(other.MasterStory);
			}
			return false;
		}
	}
}
