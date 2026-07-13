using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008CD RID: 2253
	[AttributeUsage(AttributeTargets.Interface, Inherited = false)]
	[ComVisible(true)]
	public sealed class CoClassAttribute : Attribute
	{
		// Token: 0x06005531 RID: 21809 RVA: 0x00128C9C File Offset: 0x00126E9C
		public CoClassAttribute(Type coClass)
		{
			this._CoClass = coClass;
		}

		// Token: 0x17000EE7 RID: 3815
		// (get) Token: 0x06005532 RID: 21810 RVA: 0x00128CAB File Offset: 0x00126EAB
		public Type CoClass
		{
			get
			{
				return this._CoClass;
			}
		}

		// Token: 0x04002CAF RID: 11439
		internal Type _CoClass;
	}
}
