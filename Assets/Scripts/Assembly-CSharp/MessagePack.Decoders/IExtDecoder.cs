namespace MessagePack.Decoders
{
	internal interface IExtDecoder
	{
		global::MessagePack.ExtensionResult Read(byte[] bytes, int offset, out int readSize);
	}
}
