using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace MonoMod.Utils.Interop
{
	// Token: 0x020008BD RID: 2237
	internal static class OSX
	{
		// Token: 0x06002DF8 RID: 11768
		[DllImport("libSystem", CallingConvention = CallingConvention.Cdecl, EntryPoint = "uname", SetLastError = true)]
		public unsafe static extern int Uname(byte* buf);

		// Token: 0x04003ADA RID: 15066
		[Nullable(1)]
		public const string LibSystem = "libSystem";
	}
}
