using System;
using System.Runtime.CompilerServices;

namespace MonoMod.Backports
{
	// Token: 0x02000448 RID: 1096
	internal static class MethodImplOptionsEx
	{
		// Token: 0x04000FE2 RID: 4066
		public const MethodImplOptions Unmanaged = MethodImplOptions.Unmanaged;

		// Token: 0x04000FE3 RID: 4067
		public const MethodImplOptions NoInlining = MethodImplOptions.NoInlining;

		// Token: 0x04000FE4 RID: 4068
		public const MethodImplOptions ForwardRef = MethodImplOptions.ForwardRef;

		// Token: 0x04000FE5 RID: 4069
		public const MethodImplOptions Synchronized = MethodImplOptions.Synchronized;

		// Token: 0x04000FE6 RID: 4070
		public const MethodImplOptions NoOptimization = MethodImplOptions.NoOptimization;

		// Token: 0x04000FE7 RID: 4071
		public const MethodImplOptions PreserveSig = MethodImplOptions.PreserveSig;

		// Token: 0x04000FE8 RID: 4072
		public const MethodImplOptions AggressiveInlining = MethodImplOptions.AggressiveInlining;

		// Token: 0x04000FE9 RID: 4073
		public const MethodImplOptions AggressiveOptimization = (MethodImplOptions)512;

		// Token: 0x04000FEA RID: 4074
		public const MethodImplOptions InternalCall = MethodImplOptions.InternalCall;
	}
}
