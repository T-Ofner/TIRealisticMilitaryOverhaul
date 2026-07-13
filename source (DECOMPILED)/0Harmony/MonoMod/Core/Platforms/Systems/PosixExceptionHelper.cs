using System;
using System.Runtime.CompilerServices;
using MonoMod.Utils;

namespace MonoMod.Core.Platforms.Systems
{
	// Token: 0x020004FF RID: 1279
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class PosixExceptionHelper : INativeExceptionHelper
	{
		// Token: 0x06001C3C RID: 7228 RVA: 0x0005BB2E File Offset: 0x00059D2E
		private PosixExceptionHelper(IArchitecture arch, IntPtr getExPtr, IntPtr m2n, IntPtr n2m)
		{
			this.arch = arch;
			this.eh_get_exception_ptr = getExPtr;
			this.eh_managed_to_native = m2n;
			this.eh_native_to_managed = n2m;
		}

		// Token: 0x06001C3D RID: 7229 RVA: 0x0005BB54 File Offset: 0x00059D54
		public static PosixExceptionHelper CreateHelper(IArchitecture arch, string filename)
		{
			IntPtr intPtr = DynDll.OpenLibrary(filename);
			IntPtr export;
			IntPtr export2;
			IntPtr export3;
			try
			{
				export = intPtr.GetExport("eh_get_exception_ptr");
				export2 = intPtr.GetExport("eh_managed_to_native");
				export3 = intPtr.GetExport("eh_native_to_managed");
				Helpers.Assert(export != IntPtr.Zero, null, "eh_get_exception_ptr != IntPtr.Zero");
				Helpers.Assert(export2 != IntPtr.Zero, null, "eh_managed_to_native != IntPtr.Zero");
				Helpers.Assert(export3 != IntPtr.Zero, null, "eh_native_to_managed != IntPtr.Zero");
			}
			catch
			{
				DynDll.CloseLibrary(intPtr);
				throw;
			}
			return new PosixExceptionHelper(arch, export, export2, export3);
		}

		// Token: 0x17000636 RID: 1590
		// (get) Token: 0x06001C3E RID: 7230 RVA: 0x0005BBF4 File Offset: 0x00059DF4
		// (set) Token: 0x06001C3F RID: 7231 RVA: 0x0005BC07 File Offset: 0x00059E07
		public unsafe IntPtr NativeException
		{
			get
			{
				return *calli(System.IntPtr*(), (void*)this.eh_get_exception_ptr);
			}
			set
			{
				*calli(System.IntPtr*(), (void*)this.eh_get_exception_ptr) = value;
			}
		}

		// Token: 0x17000637 RID: 1591
		// (get) Token: 0x06001C40 RID: 7232 RVA: 0x0005BC1B File Offset: 0x00059E1B
		public unsafe GetExceptionSlot GetExceptionSlot
		{
			get
			{
				return () => calli(System.IntPtr*(), (void*)this.eh_get_exception_ptr);
			}
		}

		// Token: 0x06001C41 RID: 7233 RVA: 0x0005BC2C File Offset: 0x00059E2C
		[NullableContext(2)]
		public IntPtr CreateManagedToNativeHelper(IntPtr target, out IDisposable handle)
		{
			IAllocatedMemory allocatedMemory = this.arch.CreateSpecialEntryStub(this.eh_managed_to_native, target);
			handle = allocatedMemory;
			return allocatedMemory.BaseAddress;
		}

		// Token: 0x06001C42 RID: 7234 RVA: 0x0005BC58 File Offset: 0x00059E58
		[NullableContext(2)]
		public IntPtr CreateNativeToManagedHelper(IntPtr target, out IDisposable handle)
		{
			IAllocatedMemory allocatedMemory = this.arch.CreateSpecialEntryStub(this.eh_native_to_managed, target);
			handle = allocatedMemory;
			return allocatedMemory.BaseAddress;
		}

		// Token: 0x0400117F RID: 4479
		private readonly IArchitecture arch;

		// Token: 0x04001180 RID: 4480
		private readonly IntPtr eh_get_exception_ptr;

		// Token: 0x04001181 RID: 4481
		private readonly IntPtr eh_managed_to_native;

		// Token: 0x04001182 RID: 4482
		private readonly IntPtr eh_native_to_managed;
	}
}
