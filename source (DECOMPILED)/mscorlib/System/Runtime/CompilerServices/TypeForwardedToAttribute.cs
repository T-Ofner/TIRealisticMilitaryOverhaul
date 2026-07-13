using System;

namespace System.Runtime.CompilerServices
{
	// Token: 0x0200085B RID: 2139
	[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true, Inherited = false)]
	public sealed class TypeForwardedToAttribute : Attribute
	{
		// Token: 0x06005430 RID: 21552 RVA: 0x001274D1 File Offset: 0x001256D1
		public TypeForwardedToAttribute(Type destination)
		{
			this._destination = destination;
		}

		// Token: 0x17000EB5 RID: 3765
		// (get) Token: 0x06005431 RID: 21553 RVA: 0x001274E0 File Offset: 0x001256E0
		public Type Destination
		{
			get
			{
				return this._destination;
			}
		}

		// Token: 0x04002BB2 RID: 11186
		private Type _destination;
	}
}
