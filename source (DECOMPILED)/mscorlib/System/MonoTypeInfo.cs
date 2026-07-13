using System;
using System.Reflection;
using System.Runtime.InteropServices;

namespace System
{
	// Token: 0x020001FD RID: 509
	[StructLayout(LayoutKind.Sequential)]
	internal class MonoTypeInfo
	{
		// Token: 0x04000C59 RID: 3161
		public string full_name;

		// Token: 0x04000C5A RID: 3162
		public MonoCMethod default_ctor;
	}
}
