using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008CC RID: 2252
	[AttributeUsage(AttributeTargets.Assembly, Inherited = false, AllowMultiple = true)]
	[ComVisible(true)]
	public sealed class PrimaryInteropAssemblyAttribute : Attribute
	{
		// Token: 0x0600552E RID: 21806 RVA: 0x00128C76 File Offset: 0x00126E76
		public PrimaryInteropAssemblyAttribute(int major, int minor)
		{
			this._major = major;
			this._minor = minor;
		}

		// Token: 0x17000EE5 RID: 3813
		// (get) Token: 0x0600552F RID: 21807 RVA: 0x00128C8C File Offset: 0x00126E8C
		public int MajorVersion
		{
			get
			{
				return this._major;
			}
		}

		// Token: 0x17000EE6 RID: 3814
		// (get) Token: 0x06005530 RID: 21808 RVA: 0x00128C94 File Offset: 0x00126E94
		public int MinorVersion
		{
			get
			{
				return this._minor;
			}
		}

		// Token: 0x04002CAD RID: 11437
		internal int _major;

		// Token: 0x04002CAE RID: 11438
		internal int _minor;
	}
}
