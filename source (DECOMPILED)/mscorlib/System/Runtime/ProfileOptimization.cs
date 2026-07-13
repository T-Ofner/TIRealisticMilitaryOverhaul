using System;
using System.Security;
using Unity;

namespace System.Runtime
{
	// Token: 0x02000B5D RID: 2909
	public static class ProfileOptimization
	{
		// Token: 0x060065FE RID: 26110 RVA: 0x0001FB35 File Offset: 0x0001DD35
		[SecurityCritical]
		public static void SetProfileRoot(string directoryPath)
		{
			ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x060065FF RID: 26111 RVA: 0x0001FB35 File Offset: 0x0001DD35
		[SecurityCritical]
		public static void StartProfile(string profile)
		{
			ThrowStub.ThrowNotSupportedException();
		}
	}
}
