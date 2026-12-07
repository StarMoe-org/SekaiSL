namespace CP
{
	public enum LogFilterType
	{
		System = 1,
		API = 2,
		Live = 4,
		UI = 8,
		L2D = 0x10,
		Area = 0x20,
		Sound = 0x40,
		Multiplay = 0x80,
		Chat = 0x100,
		VirtualLive = 0x200,
		Adjust = 0x400,
		IAP = 0x800,
		FireBase = 0x1000,
		MultiplayDebug = 0x2000,
		Facebook = 0x4000,
		Mysekai = 0x8000,
		MysekaiAI = 0x10000,
		MysekaiHarvest = 0x20000,
		Master = 0x40000,
		Asset = 0x80000,
		Client = 0x100000,
		Inherit = 0x200000,
		MusicScoreMaker = 0x400000
	}
}
