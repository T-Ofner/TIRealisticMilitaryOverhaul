using System;
using System.Runtime.InteropServices;

namespace System.Threading
{
	// Token: 0x0200046A RID: 1130
	[ComVisible(true)]
	[Serializable]
	public enum ApartmentState
	{
		// Token: 0x04001CA5 RID: 7333
		STA,
		// Token: 0x04001CA6 RID: 7334
		MTA,
		// Token: 0x04001CA7 RID: 7335
		Unknown
	}
}
