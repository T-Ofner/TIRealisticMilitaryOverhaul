using System;
using System.Runtime.InteropServices;

namespace System.Threading.Tasks
{
	// Token: 0x020004E8 RID: 1256
	[StructLayout(LayoutKind.Auto)]
	internal struct IndexRange
	{
		// Token: 0x04001E4A RID: 7754
		internal long m_nFromInclusive;

		// Token: 0x04001E4B RID: 7755
		internal long m_nToExclusive;

		// Token: 0x04001E4C RID: 7756
		internal volatile Shared<long> m_nSharedCurrentIndexOffset;

		// Token: 0x04001E4D RID: 7757
		internal int m_bRangeFinished;
	}
}
