using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008C0 RID: 2240
	[ComVisible(true)]
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Interface | AttributeTargets.Delegate, Inherited = false)]
	public sealed class GuidAttribute : Attribute
	{
		// Token: 0x0600550B RID: 21771 RVA: 0x001288CE File Offset: 0x00126ACE
		public GuidAttribute(string guid)
		{
			this._val = guid;
		}

		// Token: 0x17000EDE RID: 3806
		// (get) Token: 0x0600550C RID: 21772 RVA: 0x001288DD File Offset: 0x00126ADD
		public string Value
		{
			get
			{
				return this._val;
			}
		}

		// Token: 0x04002C92 RID: 11410
		internal string _val;
	}
}
