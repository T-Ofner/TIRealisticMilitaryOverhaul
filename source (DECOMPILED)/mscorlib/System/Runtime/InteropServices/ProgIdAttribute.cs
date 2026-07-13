using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008B1 RID: 2225
	[ComVisible(true)]
	[AttributeUsage(AttributeTargets.Class, Inherited = false)]
	public sealed class ProgIdAttribute : Attribute
	{
		// Token: 0x060054F1 RID: 21745 RVA: 0x00128719 File Offset: 0x00126919
		public ProgIdAttribute(string progId)
		{
			this._val = progId;
		}

		// Token: 0x17000ED7 RID: 3799
		// (get) Token: 0x060054F2 RID: 21746 RVA: 0x00128728 File Offset: 0x00126928
		public string Value
		{
			get
			{
				return this._val;
			}
		}

		// Token: 0x04002C08 RID: 11272
		internal string _val;
	}
}
