using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008D4 RID: 2260
	[AttributeUsage(AttributeTargets.Method, Inherited = false, AllowMultiple = false)]
	[ComVisible(false)]
	public sealed class ManagedToNativeComInteropStubAttribute : Attribute
	{
		// Token: 0x06005543 RID: 21827 RVA: 0x00128D72 File Offset: 0x00126F72
		public ManagedToNativeComInteropStubAttribute(Type classType, string methodName)
		{
			this._classType = classType;
			this._methodName = methodName;
		}

		// Token: 0x17000EF2 RID: 3826
		// (get) Token: 0x06005544 RID: 21828 RVA: 0x00128D88 File Offset: 0x00126F88
		public Type ClassType
		{
			get
			{
				return this._classType;
			}
		}

		// Token: 0x17000EF3 RID: 3827
		// (get) Token: 0x06005545 RID: 21829 RVA: 0x00128D90 File Offset: 0x00126F90
		public string MethodName
		{
			get
			{
				return this._methodName;
			}
		}

		// Token: 0x04002CBB RID: 11451
		internal Type _classType;

		// Token: 0x04002CBC RID: 11452
		internal string _methodName;
	}
}
