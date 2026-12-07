namespace MessagePack.Decoders
{
	internal interface IExtHeaderDecoder
	{
		global::MessagePack.ExtensionHeader Read(byte[] bytes, int offset, out int readSize);
	}
}
