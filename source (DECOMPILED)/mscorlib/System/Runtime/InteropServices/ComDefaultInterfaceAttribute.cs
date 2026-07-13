using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008A9 RID: 2217
	[AttributeUsage(AttributeTargets.Class, Inherited = false)]
	[ComVisible(true)]
	public sealed class ComDefaultInterfaceAttribute : Attribute
	{
		// Token: 0x060054E4 RID: 21732 RVA: 0x001286A1 File Offset: 0x001268A1
		public ComDefaultInterfaceAttribute(Type defaultInterface)
		{
			this._val = defaultInterface;
		}

		// Token: 0x17000ED2 RID: 3794
		// (get) Token: 0x060054E5 RID: 21733 RVA: 0x001286B0 File Offset: 0x001268B0
		public Type Value
		{
			get
			{
				return this._val;
			}
		}

		// Token: 0x04002BFF RID: 11263
		internal Type _val;
	}
}
