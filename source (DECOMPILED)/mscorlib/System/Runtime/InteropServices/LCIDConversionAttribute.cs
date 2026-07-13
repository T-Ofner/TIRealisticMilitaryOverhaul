using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008AE RID: 2222
	[AttributeUsage(AttributeTargets.Method, Inherited = false)]
	[ComVisible(true)]
	public sealed class LCIDConversionAttribute : Attribute
	{
		// Token: 0x060054ED RID: 21741 RVA: 0x00128702 File Offset: 0x00126902
		public LCIDConversionAttribute(int lcid)
		{
			this._val = lcid;
		}

		// Token: 0x17000ED6 RID: 3798
		// (get) Token: 0x060054EE RID: 21742 RVA: 0x00128711 File Offset: 0x00126911
		public int Value
		{
			get
			{
				return this._val;
			}
		}

		// Token: 0x04002C07 RID: 11271
		internal int _val;
	}
}
