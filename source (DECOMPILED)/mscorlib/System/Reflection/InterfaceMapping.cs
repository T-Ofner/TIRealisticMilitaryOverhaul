using System;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x020002E0 RID: 736
	[ComVisible(true)]
	public struct InterfaceMapping
	{
		// Token: 0x040011C7 RID: 4551
		[ComVisible(true)]
		public Type TargetType;

		// Token: 0x040011C8 RID: 4552
		[ComVisible(true)]
		public Type InterfaceType;

		// Token: 0x040011C9 RID: 4553
		[ComVisible(true)]
		public MethodInfo[] TargetMethods;

		// Token: 0x040011CA RID: 4554
		[ComVisible(true)]
		public MethodInfo[] InterfaceMethods;
	}
}
