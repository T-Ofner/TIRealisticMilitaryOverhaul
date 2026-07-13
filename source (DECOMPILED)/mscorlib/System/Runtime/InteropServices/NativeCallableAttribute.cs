using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008A1 RID: 2209
	[AttributeUsage(AttributeTargets.Method)]
	internal sealed class NativeCallableAttribute : Attribute
	{
		// Token: 0x04002BEC RID: 11244
		public string EntryPoint;

		// Token: 0x04002BED RID: 11245
		public CallingConvention CallingConvention;
	}
}
