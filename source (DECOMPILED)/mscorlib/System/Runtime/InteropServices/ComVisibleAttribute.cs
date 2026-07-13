using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008AC RID: 2220
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Interface | AttributeTargets.Delegate, Inherited = false)]
	[ComVisible(true)]
	public sealed class ComVisibleAttribute : Attribute
	{
		// Token: 0x060054E9 RID: 21737 RVA: 0x001286CF File Offset: 0x001268CF
		public ComVisibleAttribute(bool visibility)
		{
			this._val = visibility;
		}

		// Token: 0x17000ED4 RID: 3796
		// (get) Token: 0x060054EA RID: 21738 RVA: 0x001286DE File Offset: 0x001268DE
		public bool Value
		{
			get
			{
				return this._val;
			}
		}

		// Token: 0x04002C05 RID: 11269
		internal bool _val;
	}
}
