using System;

namespace System.Resources
{
	// Token: 0x020002B5 RID: 693
	internal class NameOrId
	{
		// Token: 0x06001FB1 RID: 8113 RVA: 0x0007CDF5 File Offset: 0x0007AFF5
		public NameOrId(string name)
		{
			this.name = name;
		}

		// Token: 0x06001FB2 RID: 8114 RVA: 0x0007CE04 File Offset: 0x0007B004
		public NameOrId(int id)
		{
			this.id = id;
		}

		// Token: 0x17000456 RID: 1110
		// (get) Token: 0x06001FB3 RID: 8115 RVA: 0x0007CE13 File Offset: 0x0007B013
		public bool IsName
		{
			get
			{
				return this.name != null;
			}
		}

		// Token: 0x17000457 RID: 1111
		// (get) Token: 0x06001FB4 RID: 8116 RVA: 0x0007CE1E File Offset: 0x0007B01E
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x17000458 RID: 1112
		// (get) Token: 0x06001FB5 RID: 8117 RVA: 0x0007CE26 File Offset: 0x0007B026
		public int Id
		{
			get
			{
				return this.id;
			}
		}

		// Token: 0x06001FB6 RID: 8118 RVA: 0x0007CE2E File Offset: 0x0007B02E
		public override string ToString()
		{
			if (this.name != null)
			{
				return "Name(" + this.name + ")";
			}
			return "Id(" + this.id + ")";
		}

		// Token: 0x04001142 RID: 4418
		private string name;

		// Token: 0x04001143 RID: 4419
		private int id;
	}
}
