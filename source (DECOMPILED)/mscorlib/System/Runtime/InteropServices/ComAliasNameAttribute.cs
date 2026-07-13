using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008CA RID: 2250
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter | AttributeTargets.ReturnValue, Inherited = false)]
	[ComVisible(true)]
	public sealed class ComAliasNameAttribute : Attribute
	{
		// Token: 0x0600552A RID: 21802 RVA: 0x00128C48 File Offset: 0x00126E48
		public ComAliasNameAttribute(string alias)
		{
			this._val = alias;
		}

		// Token: 0x17000EE3 RID: 3811
		// (get) Token: 0x0600552B RID: 21803 RVA: 0x00128C57 File Offset: 0x00126E57
		public string Value
		{
			get
			{
				return this._val;
			}
		}

		// Token: 0x04002CAB RID: 11435
		internal string _val;
	}
}
