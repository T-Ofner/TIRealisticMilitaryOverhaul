using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008D2 RID: 2258
	[ComVisible(true)]
	[AttributeUsage(AttributeTargets.Module, Inherited = false)]
	public sealed class DefaultCharSetAttribute : Attribute
	{
		// Token: 0x06005540 RID: 21824 RVA: 0x00128D5B File Offset: 0x00126F5B
		public DefaultCharSetAttribute(CharSet charSet)
		{
			this._CharSet = charSet;
		}

		// Token: 0x17000EF1 RID: 3825
		// (get) Token: 0x06005541 RID: 21825 RVA: 0x00128D6A File Offset: 0x00126F6A
		public CharSet CharSet
		{
			get
			{
				return this._CharSet;
			}
		}

		// Token: 0x04002CBA RID: 11450
		internal CharSet _CharSet;
	}
}
