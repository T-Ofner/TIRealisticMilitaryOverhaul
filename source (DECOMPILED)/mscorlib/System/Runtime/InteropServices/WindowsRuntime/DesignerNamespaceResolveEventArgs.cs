using System;
using System.Collections.ObjectModel;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x0200096D RID: 2413
	[ComVisible(false)]
	public class DesignerNamespaceResolveEventArgs : EventArgs
	{
		// Token: 0x06005988 RID: 22920 RVA: 0x0012C27C File Offset: 0x0012A47C
		public DesignerNamespaceResolveEventArgs(string namespaceName)
		{
			this.NamespaceName = namespaceName;
			this.ResolvedAssemblyFiles = new Collection<string>();
		}

		// Token: 0x17000FB6 RID: 4022
		// (get) Token: 0x06005989 RID: 22921 RVA: 0x0012C296 File Offset: 0x0012A496
		// (set) Token: 0x0600598A RID: 22922 RVA: 0x0012C29E File Offset: 0x0012A49E
		public string NamespaceName { get; private set; }

		// Token: 0x17000FB7 RID: 4023
		// (get) Token: 0x0600598B RID: 22923 RVA: 0x0012C2A7 File Offset: 0x0012A4A7
		// (set) Token: 0x0600598C RID: 22924 RVA: 0x0012C2AF File Offset: 0x0012A4AF
		public Collection<string> ResolvedAssemblyFiles { get; private set; }
	}
}
