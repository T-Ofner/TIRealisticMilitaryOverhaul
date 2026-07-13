using System;
using System.Security;

namespace System.Globalization
{
	// Token: 0x0200043F RID: 1087
	internal struct InternalEncodingDataItem
	{
		// Token: 0x04001BCA RID: 7114
		[SecurityCritical]
		internal string webName;

		// Token: 0x04001BCB RID: 7115
		internal ushort codePage;
	}
}
