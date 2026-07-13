using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting
{
	// Token: 0x02000765 RID: 1893
	[ComVisible(true)]
	public class TypeEntry
	{
		// Token: 0x06004E4A RID: 20042 RVA: 0x00002111 File Offset: 0x00000311
		protected TypeEntry()
		{
		}

		// Token: 0x17000D07 RID: 3335
		// (get) Token: 0x06004E4B RID: 20043 RVA: 0x0011B168 File Offset: 0x00119368
		// (set) Token: 0x06004E4C RID: 20044 RVA: 0x0011B170 File Offset: 0x00119370
		public string AssemblyName
		{
			get
			{
				return this.assembly_name;
			}
			set
			{
				this.assembly_name = value;
			}
		}

		// Token: 0x17000D08 RID: 3336
		// (get) Token: 0x06004E4D RID: 20045 RVA: 0x0011B179 File Offset: 0x00119379
		// (set) Token: 0x06004E4E RID: 20046 RVA: 0x0011B181 File Offset: 0x00119381
		public string TypeName
		{
			get
			{
				return this.type_name;
			}
			set
			{
				this.type_name = value;
			}
		}

		// Token: 0x040029E1 RID: 10721
		private string assembly_name;

		// Token: 0x040029E2 RID: 10722
		private string type_name;
	}
}
