namespace ORCToolKit.FileTypes
{
	public enum Endianness
	{
		Little,
		Big,
	}

	public interface IFileType
	{
		public FileType Type { get; }

		public void Reset();
		public void LoadFromBuffer( Stream bufferStream, FileType fileType );
		public void SaveToBuffer( Stream bufferStream, FileType fileType );
	}
}
