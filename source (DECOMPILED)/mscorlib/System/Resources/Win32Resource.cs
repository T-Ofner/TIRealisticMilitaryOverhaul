using System;
using System.IO;

namespace System.Resources
{
	// Token: 0x020002B6 RID: 694
	internal abstract class Win32Resource
	{
		// Token: 0x06001FB7 RID: 8119 RVA: 0x0007CE68 File Offset: 0x0007B068
		internal Win32Resource(NameOrId type, NameOrId name, int language)
		{
			this.type = type;
			this.name = name;
			this.language = language;
		}

		// Token: 0x06001FB8 RID: 8120 RVA: 0x0007CE85 File Offset: 0x0007B085
		internal Win32Resource(Win32ResourceType type, int name, int language)
		{
			this.type = new NameOrId((int)type);
			this.name = new NameOrId(name);
			this.language = language;
		}

		// Token: 0x17000459 RID: 1113
		// (get) Token: 0x06001FB9 RID: 8121 RVA: 0x0007CEAC File Offset: 0x0007B0AC
		public Win32ResourceType ResourceType
		{
			get
			{
				if (this.type.IsName)
				{
					return (Win32ResourceType)(-1);
				}
				return (Win32ResourceType)this.type.Id;
			}
		}

		// Token: 0x1700045A RID: 1114
		// (get) Token: 0x06001FBA RID: 8122 RVA: 0x0007CEC8 File Offset: 0x0007B0C8
		public NameOrId Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x1700045B RID: 1115
		// (get) Token: 0x06001FBB RID: 8123 RVA: 0x0007CED0 File Offset: 0x0007B0D0
		public NameOrId Type
		{
			get
			{
				return this.type;
			}
		}

		// Token: 0x1700045C RID: 1116
		// (get) Token: 0x06001FBC RID: 8124 RVA: 0x0007CED8 File Offset: 0x0007B0D8
		public int Language
		{
			get
			{
				return this.language;
			}
		}

		// Token: 0x06001FBD RID: 8125
		public abstract void WriteTo(Stream s);

		// Token: 0x06001FBE RID: 8126 RVA: 0x0007CEE0 File Offset: 0x0007B0E0
		public override string ToString()
		{
			return string.Concat(new object[] { "Win32Resource (Kind=", this.ResourceType, ", Name=", this.name, ")" });
		}

		// Token: 0x04001144 RID: 4420
		private NameOrId type;

		// Token: 0x04001145 RID: 4421
		private NameOrId name;

		// Token: 0x04001146 RID: 4422
		private int language;
	}
}
