using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Reflection.Emit
{
	// Token: 0x0200036B RID: 875
	[ClassInterface(ClassInterfaceType.None)]
	[ComDefaultInterface(typeof(_MethodRental))]
	[ComVisible(true)]
	public sealed class MethodRental : _MethodRental
	{
		// Token: 0x060027C4 RID: 10180 RVA: 0x00002111 File Offset: 0x00000311
		private MethodRental()
		{
		}

		// Token: 0x060027C5 RID: 10181 RVA: 0x0008CEFC File Offset: 0x0008B0FC
		[MonoTODO]
		[SecurityPermission(SecurityAction.Demand, UnmanagedCode = true)]
		public static void SwapMethodBody(Type cls, int methodtoken, IntPtr rgIL, int methodSize, int flags)
		{
			if (methodSize <= 0 || methodSize >= 4128768)
			{
				throw new ArgumentException("Data size must be > 0 and < 0x3f0000", "methodSize");
			}
			if (cls == null)
			{
				throw new ArgumentNullException("cls");
			}
			if (cls is TypeBuilder && !((TypeBuilder)cls).is_created)
			{
				throw new NotSupportedException("Type '" + cls + "' is not yet created.");
			}
			throw new NotImplementedException();
		}

		// Token: 0x060027C6 RID: 10182 RVA: 0x0002126B File Offset: 0x0001F46B
		void _MethodRental.GetIDsOfNames([In] ref Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060027C7 RID: 10183 RVA: 0x0002126B File Offset: 0x0001F46B
		void _MethodRental.GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060027C8 RID: 10184 RVA: 0x0002126B File Offset: 0x0001F46B
		void _MethodRental.GetTypeInfoCount(out uint pcTInfo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060027C9 RID: 10185 RVA: 0x0002126B File Offset: 0x0001F46B
		void _MethodRental.Invoke(uint dispIdMember, [In] ref Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr)
		{
			throw new NotImplementedException();
		}

		// Token: 0x04001484 RID: 5252
		public const int JitImmediate = 1;

		// Token: 0x04001485 RID: 5253
		public const int JitOnDemand = 0;
	}
}
