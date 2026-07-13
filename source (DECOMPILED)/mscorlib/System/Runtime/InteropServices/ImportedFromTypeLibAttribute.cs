using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008B2 RID: 2226
	[ComVisible(true)]
	[AttributeUsage(AttributeTargets.Assembly, Inherited = false)]
	public sealed class ImportedFromTypeLibAttribute : Attribute
	{
		// Token: 0x060054F3 RID: 21747 RVA: 0x00128730 File Offset: 0x00126930
		public ImportedFromTypeLibAttribute(string tlbFile)
		{
			this._val = tlbFile;
		}

		// Token: 0x17000ED8 RID: 3800
		// (get) Token: 0x060054F4 RID: 21748 RVA: 0x0012873F File Offset: 0x0012693F
		public string Value
		{
			get
			{
				return this._val;
			}
		}

		// Token: 0x04002C09 RID: 11273
		internal string _val;
	}
}
