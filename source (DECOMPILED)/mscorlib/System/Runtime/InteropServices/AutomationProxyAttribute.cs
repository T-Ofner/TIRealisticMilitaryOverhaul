using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008CB RID: 2251
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Interface, Inherited = false)]
	[ComVisible(true)]
	public sealed class AutomationProxyAttribute : Attribute
	{
		// Token: 0x0600552C RID: 21804 RVA: 0x00128C5F File Offset: 0x00126E5F
		public AutomationProxyAttribute(bool val)
		{
			this._val = val;
		}

		// Token: 0x17000EE4 RID: 3812
		// (get) Token: 0x0600552D RID: 21805 RVA: 0x00128C6E File Offset: 0x00126E6E
		public bool Value
		{
			get
			{
				return this._val;
			}
		}

		// Token: 0x04002CAC RID: 11436
		internal bool _val;
	}
}
