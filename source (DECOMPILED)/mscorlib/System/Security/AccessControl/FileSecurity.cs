using System;
using System.Runtime.InteropServices;

namespace System.Security.AccessControl
{
	// Token: 0x020005EA RID: 1514
	public sealed class FileSecurity : FileSystemSecurity
	{
		// Token: 0x0600426C RID: 17004 RVA: 0x000EB1CC File Offset: 0x000E93CC
		public FileSecurity()
			: base(false)
		{
		}

		// Token: 0x0600426D RID: 17005 RVA: 0x000EB1D5 File Offset: 0x000E93D5
		public FileSecurity(string fileName, AccessControlSections includeSections)
			: base(false, fileName, includeSections)
		{
		}

		// Token: 0x0600426E RID: 17006 RVA: 0x000EB1E0 File Offset: 0x000E93E0
		internal FileSecurity(SafeHandle handle, AccessControlSections includeSections)
			: base(false, handle, includeSections)
		{
		}
	}
}
