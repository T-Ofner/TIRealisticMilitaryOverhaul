using System;
using System.Security;

namespace System.Globalization
{
	// Token: 0x02000440 RID: 1088
	internal struct InternalCodePageDataItem
	{
		// Token: 0x04001BCC RID: 7116
		internal ushort codePage;

		// Token: 0x04001BCD RID: 7117
		internal ushort uiFamilyCodePage;

		// Token: 0x04001BCE RID: 7118
		internal uint flags;

		// Token: 0x04001BCF RID: 7119
		[SecurityCritical]
		internal string Names;
	}
}
