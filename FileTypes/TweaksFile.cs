using Lua;
using ORCToolKit.Extensions;
using System.Runtime.InteropServices;
using System.Text;

namespace ORCToolKit.FileTypes
{
	static public class LuaTweakFunctions
	{
		static public TweaksFile? Root;

		static public ValueTask<int> TweakBool( LuaFunctionExecutionContext context, CancellationToken cancellationToken )
		{
			string name = context.GetArgument<string>( 0 );
			CRC32 nameHash = new CRC32( name ); // don't use name.GetCRC32() so that it registers into the string map
			Boolean value = context.GetArgument<Boolean>( 1 );

			// only return *after* registering it into the string map
			if ( Root == null )
				return new ValueTask<int>( 0 );

			TweaksFile.TweakBool? tweakBool = Root.TweakBools.Find( v => (name.GetCRC32() == v.NameHash) );
			if ( tweakBool == null )
			{
				tweakBool = new TweaksFile.TweakBool();
				tweakBool.NameHash = nameHash;
				Root.TweakBools.Add( tweakBool );
			}

			tweakBool.Value = value;
			return new ValueTask<int>( 0 );
		}

		static public ValueTask<int> TweakInt( LuaFunctionExecutionContext context, CancellationToken cancellationToken )
		{
			string name = context.GetArgument<string>( 0 );
			CRC32 nameHash = new CRC32( name ); // don't use name.GetCRC32() so that it registers into the string map
			Int32 value = context.GetArgument<Int32>( 1 );

			// only return *after* registering it into the string map
			if ( Root == null )
				return new ValueTask<int>( 0 );

			TweaksFile.TweakInt? tweakInt = Root.TweakInts.Find( v => (nameHash == v.NameHash) );
			if ( tweakInt == null )
			{
				tweakInt = new TweaksFile.TweakInt();
				tweakInt.NameHash = nameHash;
				Root.TweakInts.Add( tweakInt );
			}

			tweakInt.Value = value;
			return new ValueTask<int>( 0 );
		}

		static public ValueTask<int> TweakFloat( LuaFunctionExecutionContext context, CancellationToken cancellationToken )
		{
			string name = context.GetArgument<string>( 0 );
			CRC32 nameHash = new CRC32( name ); // don't use name.GetCRC32() so that it registers into the string map
			Single value = context.GetArgument<Single>( 1 );

			// only return *after* registering it into the string map
			if ( Root == null )
				return new ValueTask<int>( 0 );

			TweaksFile.TweakFloat? tweakFloat = Root.TweakFloats.Find( v => (nameHash == v.NameHash) );
			if ( tweakFloat == null )
			{
				tweakFloat = new TweaksFile.TweakFloat();
				tweakFloat.NameHash = nameHash;
				Root.TweakFloats.Add( tweakFloat );
			}

			tweakFloat.Value = value;
			return new ValueTask<int>( 0 );
		}

		static public ValueTask<int> TweakFloatArray( LuaFunctionExecutionContext context, CancellationToken cancellationToken )
		{
			string name = context.GetArgument<string>( 0 );
			CRC32 nameHash = new CRC32( name ); // don't use name.GetCRC32() so that it registers into the string map
			Int32 numArguments = context.GetArgument<Int32>( 1 );
			if ( context.ArgumentCount != numArguments + 2 )
				throw new LuaRuntimeException( context.State, new ArgumentException() );

			// only return *after* registering it into the string map
			if ( Root == null )
				return new ValueTask<int>( 0 );

			TweaksFile.TweakFloatArray? tweakFloatArray = Root.TweakFloatArrays.Find( v => (nameHash == v.NameHash) );
			if ( tweakFloatArray == null )
			{
				tweakFloatArray = new TweaksFile.TweakFloatArray();
				tweakFloatArray.NameHash = nameHash;
				Root.TweakFloatArrays.Add( tweakFloatArray );
			}

			tweakFloatArray.Values = new Single[numArguments];
			for ( Int32 i = 0; i < numArguments; i++ )
				tweakFloatArray.Values[i] = context.GetArgument<Single>( i + 2 );
			return new ValueTask<int>( 0 );
		}
	};

	public class TweaksFile: IFileType
	{
		[StructLayout( LayoutKind.Sequential, Pack = 1 )]
		public class TweakBool
		{
			[LocalizedDisplayName( "TweaksFile.NameHash.Name" ), LocalizedDescription( "TweaksFile.NameHash.Description" )]
			public CRC32 NameHash { get; set; } = 0;

			[MarshalAs( UnmanagedType.U1 )]
			private Boolean _value = false;

			[LocalizedDisplayName( "TweaksFile.Value.Name" )]
			public Boolean Value { get { return _value; } set { _value = value; } }

			public override string ToString()
			{
				return $"{NameHash.ToString()} (bool): {Value}";
			}
		};

		[StructLayout( LayoutKind.Sequential, Pack = 1 )]
		public class TweakInt
		{
			[LocalizedDisplayName( "TweaksFile.NameHash.Name" ), LocalizedDescription( "TweaksFile.NameHash.Description" )]
			public CRC32 NameHash { get; set; } = 0;
			[LocalizedDisplayName( "TweaksFile.Value.Name" )]
			public Int32 Value { get; set; } = 0;

			public override string ToString()
			{
				return $"{NameHash.ToString()} (int): {Value}";
			}
		};

		[StructLayout( LayoutKind.Sequential, Pack = 1 )]
		public class TweakFloat
		{
			[LocalizedDisplayName( "TweaksFile.NameHash.Name" ), LocalizedDescription( "TweaksFile.NameHash.Description" )]
			public CRC32 NameHash { get; set; } = 0;
			[LocalizedDisplayName( "TweaksFile.Value.Name" )]
			public Single Value { get; set; } = 0;

			public override string ToString()
			{
				return $"{NameHash.ToString()} (float): {Value}";
			}
		};

		[StructLayout( LayoutKind.Sequential, Pack = 1 )]
		public class TweakFloatArray
		{
			[LocalizedDisplayName( "TweaksFile.NameHash.Name" ), LocalizedDescription( "TweaksFile.NameHash.Description" )]
			public CRC32 NameHash { get; set; } = 0;


			// hack for UI... couldn't get ArrayEditor to work properly with type 'object' for Value
			[LocalizedDisplayName( "TweaksFile.ValueLength.Name" )]
			public Int32 ValueLength
			{
				get
				{
					return Values.Length;
				}
				set
				{
					Int32 newValueLength = value;
					if ( newValueLength < 1 )
						newValueLength = 1;

					// resize the array by creating a new one
					Single[] newArrayValue = new Single[newValueLength];
					Array.Copy( Values, newArrayValue, Math.Min( ValueLength, newValueLength ) );
					Values = newArrayValue;
				}
			}

			[LocalizedDisplayName( "TweaksFile.Values.Name" )]
			public Single[] Values { get; set; } = new Single[1];

			public void LoadFromBuffer( Stream bufferStream, Endianness endian )
			{
				using ( BinaryReader reader = new BinaryReader( bufferStream, Encoding.UTF8, true ) )
				{
					NameHash = reader.ReadUInt32( endian );
					Byte valueCount = reader.ReadByte();
					if ( valueCount < 0 )
						throw new FileFormatException();

					Values = reader.ReadSingleArray( valueCount, endian );
				}
			}

			public void SaveToBuffer( Stream bufferStream, Endianness endian )
			{
				using ( BinaryWriter writer = new BinaryWriter( bufferStream, Encoding.UTF8, true ) )
				{
					writer.Write( NameHash, endian );
					writer.Write( Convert.ToByte( Values.Length ) );
					foreach ( Single value in Values )
						writer.Write( value, endian );
				}
			}

			public override string ToString()
			{
				const Int32 MaxElementsToDisplay = 10;
				string values = "[";
				Int32 length = Math.Min( MaxElementsToDisplay, Values.Length );
				for ( Int32 i = 0; i < length; i++ )
				{
					values += Values[i];
					if ( i == (length - 1) )
					{
						if ( length < Values.Length )
							values += ":...";
					}
					else
					{
						values += ",";
					}
				}
				values += "]";

				return $"{NameHash.ToString()} (float_array[{Values.Length}]): {values}";
			}
		};

		public List<TweakBool> TweakBools = new List<TweakBool>();
		public List<TweakInt> TweakInts = new List<TweakInt>();
		public List<TweakFloat> TweakFloats = new List<TweakFloat>();
		public List<TweakFloatArray> TweakFloatArrays = new List<TweakFloatArray>();
		public Int32 TotalEntries { get { return TweakBools.Count + TweakInts.Count + TweakFloats.Count + TweakFloatArrays.Count; } }

		private FileType _fileType = FileType.TweaksBinary; // determines whether this is gonna load and save as lua or tbin
		private Endianness _fileEndianness = Endianness.Little;

		public FileType Type => _fileType;

		public void Reset()
		{
			TweakBools.Clear();
			TweakInts.Clear();
			TweakFloats.Clear();
			TweakFloatArrays.Clear();
		}

		public void LoadFromBuffer( Stream bufferStream, FileType fileType )
		{
			Reset();

			_fileType = fileType;

			try
			{
				switch ( fileType )
				{
					case FileType.TweaksScript:
					{
						using ( StreamReader reader = new StreamReader( bufferStream, leaveOpen: true ) )
						{
							string script = reader.ReadToEnd();
							LuaTweakFunctions.Root = this;
							Program.LuaState.DoStringAsync( script );
						}
						break;
					}
					case FileType.TweaksBinary:
					{
						using ( BinaryReader reader = new BinaryReader( bufferStream ) )
						{
							// try to determine endianness
							// the file has no identifier, so try something similar to SSG archives
							_fileEndianness = reader.ReadUInt32() > 0xFFFF ? Endianness.Big : Endianness.Little;
							reader.BaseStream.Position -= Marshal.SizeOf<UInt32>();

							Int32 numBools = reader.ReadInt32( _fileEndianness );
							if ( numBools < 0 )
								throw new FileFormatException();

							if ( numBools > 0 )
							{
								TweakBool[] tweakBools = reader.ReadTypeArray<TweakBool>( numBools, _fileEndianness );
								TweakBools.AddRange( tweakBools );
							}

							Int32 numInts = reader.ReadInt32( _fileEndianness );
							if ( numInts < 0 )
								throw new FileFormatException();

							if ( numInts > 0 )
							{
								TweakInt[] tweakInts = reader.ReadTypeArray<TweakInt>( numInts, _fileEndianness );
								TweakInts.AddRange( tweakInts );
							}

							Int32 numFloats = reader.ReadInt32( _fileEndianness );
							if ( numFloats < 0 )
								throw new FileFormatException();

							if ( numFloats > 0 )
							{
								TweakFloat[] tweakFloats = reader.ReadTypeArray<TweakFloat>( numFloats, _fileEndianness );
								TweakFloats.AddRange( tweakFloats );
							}

							Int32 numFloatArrays = reader.ReadInt32( _fileEndianness );
							if ( numFloatArrays < 0 )
								throw new FileFormatException();

							if ( numFloatArrays > 0 )
							{
								// I am not C# nerd enough to do it in one line!
								TweakFloatArray[] tweakFloatArrays = new TweakFloatArray[numFloatArrays];
								for ( Int32 i = 0; i < numFloatArrays; i++ )
								{
									tweakFloatArrays[i] = new TweakFloatArray();
									tweakFloatArrays[i].LoadFromBuffer( bufferStream, _fileEndianness );
								}

								TweakFloatArrays.AddRange( tweakFloatArrays );
							}
						}
						break;
					}
					default:
					{
						throw new FileFormatException();
					}
				}
			}
			catch ( Exception ex )
			{
				MessageBox.Show( ex.Message, Resources.ORCToolKit.UnableToOpenFileTitle, MessageBoxButtons.OK, MessageBoxIcon.Error );
			}
			finally
			{
				LuaTweakFunctions.Root = null;
			}
		}

		public void SaveToBuffer( Stream bufferStream, FileType fileType )
		{
			try
			{
				switch ( fileType )
				{
					case FileType.TweaksScript:
					{
						// TODO: preserve the original order somehow...
						using ( StreamWriter writer = new StreamWriter( bufferStream ) )
						{
							foreach ( TweakBool tweakBool in TweakBools )
							{
								string line = $"tweak_bool(\"{tweakBool.NameHash}\", {tweakBool.Value.ToString().ToLower()} )";
								writer.WriteLine( line );
							}

							foreach ( TweakInt tweakInt in TweakInts )
							{
								string line = $"tweak_int(\"{tweakInt.NameHash}\", {tweakInt.Value} )";
								writer.WriteLine( line );
							}

							foreach ( TweakFloat tweakFloat in TweakFloats )
							{
								string line = $"tweak_float(\"{tweakFloat.NameHash}\", {tweakFloat.Value} )";
								writer.WriteLine( line );
							}

							foreach ( TweakFloatArray tweakFloatArray in TweakFloatArrays )
							{
								string line = $"tweak_floatarray(\"{tweakFloatArray.NameHash}\", {tweakFloatArray.Values.Length}";
								foreach ( Single value in tweakFloatArray.Values )
									line += $", {value}";
								line += " )";
								writer.WriteLine( line );
							}
						}
						break;
					}
					case FileType.TweaksBinary:
					{
						using ( BinaryWriter writer = new BinaryWriter( bufferStream ) )
						{
							writer.Write( TweakBools.Count, _fileEndianness );
							foreach ( TweakBool tweakBool in TweakBools )
								writer.WriteType<TweakBool>( tweakBool, _fileEndianness );

							writer.Write( TweakInts.Count, _fileEndianness );
							foreach ( TweakInt tweakInt in TweakInts )
								writer.WriteType<TweakInt>( tweakInt, _fileEndianness );

							writer.Write( TweakFloats.Count, _fileEndianness );
							foreach ( TweakFloat tweakFloat in TweakFloats )
								writer.WriteType<TweakFloat>( tweakFloat, _fileEndianness );

							writer.Write( TweakFloatArrays.Count, _fileEndianness );
							foreach ( TweakFloatArray tweakFloatArray in TweakFloatArrays )
								tweakFloatArray.SaveToBuffer( bufferStream, _fileEndianness );
						}
						break;
					}
					default:
					{
						throw new FileFormatException();
					}
				}
			}
			catch ( Exception ex )
			{
				MessageBox.Show( ex.Message, Resources.ORCToolKit.UnableToSaveFileTitle, MessageBoxButtons.OK, MessageBoxIcon.Error );
			}
		}
	}
}
