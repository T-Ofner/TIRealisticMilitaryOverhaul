using System;
using System.Collections.Generic;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x02000970 RID: 2416
	[MonoTODO]
	public static class WindowsRuntimeMetadata
	{
		// Token: 0x0600599A RID: 22938 RVA: 0x0002126B File Offset: 0x0001F46B
		public static IEnumerable<string> ResolveNamespace(string namespaceName, IEnumerable<string> packageGraphFilePaths)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600599B RID: 22939 RVA: 0x0002126B File Offset: 0x0001F46B
		public static IEnumerable<string> ResolveNamespace(string namespaceName, string windowsSdkFilePath, IEnumerable<string> packageGraphFilePaths)
		{
			throw new NotImplementedException();
		}

		// Token: 0x1400001C RID: 28
		// (add) Token: 0x0600599C RID: 22940 RVA: 0x0012C30C File Offset: 0x0012A50C
		// (remove) Token: 0x0600599D RID: 22941 RVA: 0x0012C340 File Offset: 0x0012A540
		public static event EventHandler<DesignerNamespaceResolveEventArgs> DesignerNamespaceResolve;

		// Token: 0x1400001D RID: 29
		// (add) Token: 0x0600599E RID: 22942 RVA: 0x0012C374 File Offset: 0x0012A574
		// (remove) Token: 0x0600599F RID: 22943 RVA: 0x0012C3A8 File Offset: 0x0012A5A8
		public static event EventHandler<NamespaceResolveEventArgs> ReflectionOnlyNamespaceResolve;
	}
}
