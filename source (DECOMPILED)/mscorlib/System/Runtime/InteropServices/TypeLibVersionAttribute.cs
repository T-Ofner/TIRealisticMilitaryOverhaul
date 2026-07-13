using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008CF RID: 2255
	[AttributeUsage(AttributeTargets.Assembly, Inherited = false)]
	[ComVisible(true)]
	public sealed class TypeLibVersionAttribute : Attribute
	{
		// Token: 0x06005536 RID: 21814 RVA: 0x00128CD9 File Offset: 0x00126ED9
		public TypeLibVersionAttribute(int major, int minor)
		{
			this._major = major;
			this._minor = minor;
		}

		// Token: 0x17000EEA RID: 3818
		// (get) Token: 0x06005537 RID: 21815 RVA: 0x00128CEF File Offset: 0x00126EEF
		public int MajorVersion
		{
			get
			{
				return this._major;
			}
		}

		// Token: 0x17000EEB RID: 3819
		// (get) Token: 0x06005538 RID: 21816 RVA: 0x00128CF7 File Offset: 0x00126EF7
		public int MinorVersion
		{
			get
			{
				return this._minor;
			}
		}

		// Token: 0x04002CB2 RID: 11442
		internal int _major;

		// Token: 0x04002CB3 RID: 11443
		internal int _minor;
	}
}
