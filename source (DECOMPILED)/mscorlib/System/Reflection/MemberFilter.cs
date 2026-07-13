using System;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x020002EC RID: 748
	// (Invoke) Token: 0x06002074 RID: 8308
	[ComVisible(true)]
	[Serializable]
	public delegate bool MemberFilter(MemberInfo m, object filterCriteria);
}
