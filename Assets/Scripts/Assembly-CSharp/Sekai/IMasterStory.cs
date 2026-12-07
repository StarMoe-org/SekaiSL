using System;

namespace Sekai
{
	public interface IMasterStory : global::System.IEquatable<global::Sekai.IMasterStory>
	{
		int Id { get; }

		string Title { get; }

		string AssetbundleName { get; }

		StoryType StoryType { get; }
	}
}
