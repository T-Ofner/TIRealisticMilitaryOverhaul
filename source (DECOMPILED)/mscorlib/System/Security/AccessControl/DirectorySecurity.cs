using System;

namespace System.Security.AccessControl
{
	// Token: 0x020005E4 RID: 1508
	public sealed class DirectorySecurity : FileSystemSecurity
	{
		// Token: 0x0600423F RID: 16959 RVA: 0x000EAEC8 File Offset: 0x000E90C8
		public DirectorySecurity()
			: base(true)
		{
		}

		// Token: 0x06004240 RID: 16960 RVA: 0x000EAED1 File Offset: 0x000E90D1
		public DirectorySecurity(string name, AccessControlSections includeSections)
			: base(true, name, includeSections)
		{
		}
	}
}
