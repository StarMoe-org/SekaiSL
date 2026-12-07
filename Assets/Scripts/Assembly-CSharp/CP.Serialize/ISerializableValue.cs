namespace CP.Serialize
{
	public interface ISerializableValue
	{
		bool Serialize(SerializableValueSet valueSet, SerializableBuffer buffer);

		bool Deserialize(SerializableValueSet valueSet, SerializableBuffer buffer);
	}
}
