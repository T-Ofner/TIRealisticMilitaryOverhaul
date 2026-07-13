using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008A6 RID: 2214
	[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Event, Inherited = false)]
	[ComVisible(true)]
	public sealed class DispIdAttribute : Attribute
	{
		// Token: 0x060054DF RID: 21727 RVA: 0x00128673 File Offset: 0x00126873
		public DispIdAttribute(int dispId)
		{
			this._val = dispId;
		}

		// Token: 0x17000ED0 RID: 3792
		// (get) Token: 0x060054E0 RID: 21728 RVA: 0x00128682 File Offset: 0x00126882
		public int Value
		{
			get
			{
				return this._val;
			}
		}

		// Token: 0x04002BF8 RID: 11256
		internal int _val;
	}
}
