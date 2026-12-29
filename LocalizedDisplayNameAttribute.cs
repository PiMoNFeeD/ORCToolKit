using System.ComponentModel;
using System.Diagnostics;

namespace ORCToolKit
{
	public class LocalizedDisplayNameAttribute: DisplayNameAttribute
	{
		public LocalizedDisplayNameAttribute( string displayName ) : base( displayName )
		{
		}

		public override string DisplayName
		{
			get
			{
				string? localizedText = Resources.ORCToolKit.ResourceManager.GetString( DisplayNameValue );
				Debug.Assert( localizedText != null );
				return localizedText ?? string.Empty;
			}
		}
	}
}
