using System;
using System.Runtime.InteropServices;

namespace System
{
	// Token: 0x02000121 RID: 289
	[ComVisible(true)]
	[Serializable]
	public enum LoaderOptimization
	{
		// Token: 0x04000790 RID: 1936
		NotSpecified,
		// Token: 0x04000791 RID: 1937
		SingleDomain,
		// Token: 0x04000792 RID: 1938
		MultiDomain,
		// Token: 0x04000793 RID: 1939
		MultiDomainHost,
		// Token: 0x04000794 RID: 1940
		[Obsolete("This method has been deprecated. Please use Assembly.Load() instead. http://go.microsoft.com/fwlink/?linkid=14202")]
		DomainMask = 3,
		// Token: 0x04000795 RID: 1941
		[Obsolete("This method has been deprecated. Please use Assembly.Load() instead. http://go.microsoft.com/fwlink/?linkid=14202")]
		DisallowBindings
	}
}
