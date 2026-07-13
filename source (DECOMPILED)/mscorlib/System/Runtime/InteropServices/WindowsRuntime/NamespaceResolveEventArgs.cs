using System;
using System.Collections.ObjectModel;
using System.Reflection;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x0200096E RID: 2414
	[ComVisible(false)]
	public class NamespaceResolveEventArgs : EventArgs
	{
		// Token: 0x0600598D RID: 22925 RVA: 0x0012C2B8 File Offset: 0x0012A4B8
		public NamespaceResolveEventArgs(string namespaceName, Assembly requestingAssembly)
		{
			this.NamespaceName = namespaceName;
			this.RequestingAssembly = requestingAssembly;
			this.ResolvedAssemblies = new Collection<Assembly>();
		}

		// Token: 0x17000FB8 RID: 4024
		// (get) Token: 0x0600598E RID: 22926 RVA: 0x0012C2D9 File Offset: 0x0012A4D9
		// (set) Token: 0x0600598F RID: 22927 RVA: 0x0012C2E1 File Offset: 0x0012A4E1
		public string NamespaceName { get; private set; }

		// Token: 0x17000FB9 RID: 4025
		// (get) Token: 0x06005990 RID: 22928 RVA: 0x0012C2EA File Offset: 0x0012A4EA
		// (set) Token: 0x06005991 RID: 22929 RVA: 0x0012C2F2 File Offset: 0x0012A4F2
		public Assembly RequestingAssembly { get; private set; }

		// Token: 0x17000FBA RID: 4026
		// (get) Token: 0x06005992 RID: 22930 RVA: 0x0012C2FB File Offset: 0x0012A4FB
		// (set) Token: 0x06005993 RID: 22931 RVA: 0x0012C303 File Offset: 0x0012A503
		public Collection<Assembly> ResolvedAssemblies { get; private set; }
	}
}
