using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using MonoMod.Utils.Interop;

namespace MonoMod.Utils
{
	// Token: 0x02000880 RID: 2176
	[NullableContext(1)]
	[Nullable(0)]
	internal static class DynDll
	{
		// Token: 0x06002C2B RID: 11307 RVA: 0x00094FE8 File Offset: 0x000931E8
		private static DynDll.BackendImpl CreateCrossplatBackend()
		{
			OSKind os = PlatformDetection.OS;
			if (os.Is(OSKind.Windows))
			{
				return new DynDll.WindowsBackend();
			}
			if (os.Is(OSKind.Linux) || os.Is(OSKind.OSX))
			{
				return new DynDll.LinuxOSXBackend(os.Is(OSKind.Linux));
			}
			bool flag;
			MMDbgLog.DebugLogWarningStringHandler debugLogWarningStringHandler = new MMDbgLog.DebugLogWarningStringHandler(55, 1, out flag);
			if (flag)
			{
				debugLogWarningStringHandler.AppendLiteral("Unknown OS ");
				debugLogWarningStringHandler.AppendFormatted<OSKind>(os);
				debugLogWarningStringHandler.AppendLiteral(" when setting up DynDll; assuming posix-like");
			}
			MMDbgLog.Warning(ref debugLogWarningStringHandler);
			return new DynDll.UnknownPosixBackend();
		}

		// Token: 0x06002C2C RID: 11308 RVA: 0x00095065 File Offset: 0x00093265
		[NullableContext(2)]
		public static IntPtr OpenLibrary(string name)
		{
			return DynDll.Backend.OpenLibrary(name, Assembly.GetCallingAssembly());
		}

		// Token: 0x06002C2D RID: 11309 RVA: 0x00095077 File Offset: 0x00093277
		[NullableContext(2)]
		public static bool TryOpenLibrary(string name, out IntPtr libraryPtr)
		{
			return DynDll.Backend.TryOpenLibrary(name, Assembly.GetCallingAssembly(), out libraryPtr);
		}

		// Token: 0x06002C2E RID: 11310 RVA: 0x0009508A File Offset: 0x0009328A
		public static void CloseLibrary(IntPtr lib)
		{
			DynDll.Backend.CloseLibrary(lib);
		}

		// Token: 0x06002C2F RID: 11311 RVA: 0x00095097 File Offset: 0x00093297
		public static bool TryCloseLibrary(IntPtr lib)
		{
			return DynDll.Backend.TryCloseLibrary(lib);
		}

		// Token: 0x06002C30 RID: 11312 RVA: 0x000950A4 File Offset: 0x000932A4
		public static IntPtr GetExport(this IntPtr libraryPtr, string name)
		{
			return DynDll.Backend.GetExport(libraryPtr, name);
		}

		// Token: 0x06002C31 RID: 11313 RVA: 0x000950B2 File Offset: 0x000932B2
		public static bool TryGetExport(this IntPtr libraryPtr, string name, out IntPtr functionPtr)
		{
			return DynDll.Backend.TryGetExport(libraryPtr, name, out functionPtr);
		}

		// Token: 0x04003A19 RID: 14873
		private static readonly DynDll.BackendImpl Backend = DynDll.CreateCrossplatBackend();

		// Token: 0x02000881 RID: 2177
		[Nullable(0)]
		private abstract class BackendImpl
		{
			// Token: 0x06002C34 RID: 11316
			protected abstract bool TryOpenLibraryCore([Nullable(2)] string name, Assembly assembly, out IntPtr handle);

			// Token: 0x06002C35 RID: 11317
			public abstract bool TryCloseLibrary(IntPtr handle);

			// Token: 0x06002C36 RID: 11318
			public abstract bool TryGetExport(IntPtr handle, string name, out IntPtr ptr);

			// Token: 0x06002C37 RID: 11319
			protected abstract void CheckAndThrowError();

			// Token: 0x06002C38 RID: 11320 RVA: 0x000950D0 File Offset: 0x000932D0
			public virtual bool TryOpenLibrary([Nullable(2)] string name, Assembly assembly, out IntPtr handle)
			{
				if (name != null)
				{
					foreach (string text in this.GetLibrarySearchOrder(name))
					{
						if (this.TryOpenLibraryCore(text, assembly, out handle))
						{
							return true;
						}
					}
					handle = IntPtr.Zero;
					return false;
				}
				return this.TryOpenLibraryCore(null, assembly, out handle);
			}

			// Token: 0x06002C39 RID: 11321 RVA: 0x00095140 File Offset: 0x00093340
			protected virtual IEnumerable<string> GetLibrarySearchOrder(string name)
			{
				yield return name;
				yield break;
			}

			// Token: 0x06002C3A RID: 11322 RVA: 0x00095150 File Offset: 0x00093350
			public virtual IntPtr OpenLibrary([Nullable(2)] string name, Assembly assembly)
			{
				IntPtr intPtr;
				if (!this.TryOpenLibrary(name, assembly, out intPtr))
				{
					this.CheckAndThrowError();
				}
				return intPtr;
			}

			// Token: 0x06002C3B RID: 11323 RVA: 0x00095170 File Offset: 0x00093370
			public virtual void CloseLibrary(IntPtr handle)
			{
				if (!this.TryCloseLibrary(handle))
				{
					this.CheckAndThrowError();
				}
			}

			// Token: 0x06002C3C RID: 11324 RVA: 0x00095184 File Offset: 0x00093384
			public virtual IntPtr GetExport(IntPtr handle, string name)
			{
				IntPtr intPtr;
				if (!this.TryGetExport(handle, name, out intPtr))
				{
					this.CheckAndThrowError();
				}
				return intPtr;
			}
		}

		// Token: 0x02000883 RID: 2179
		[Nullable(0)]
		private sealed class WindowsBackend : DynDll.BackendImpl
		{
			// Token: 0x06002C45 RID: 11333 RVA: 0x00095258 File Offset: 0x00093458
			protected override void CheckAndThrowError()
			{
				uint lastError = Windows.GetLastError();
				if (lastError != 0U)
				{
					throw new Win32Exception((int)lastError);
				}
			}

			// Token: 0x06002C46 RID: 11334 RVA: 0x00095278 File Offset: 0x00093478
			protected unsafe override bool TryOpenLibraryCore([Nullable(2)] string name, Assembly assembly, out IntPtr handle)
			{
				IntPtr intPtr;
				if (name == null)
				{
					intPtr = (handle = Windows.GetModuleHandleW(null));
				}
				else
				{
					fixed (char* pinnableReference = name.AsSpan().GetPinnableReference())
					{
						char* ptr = pinnableReference;
						intPtr = (handle = Windows.LoadLibraryW((ushort*)ptr));
					}
				}
				return intPtr != IntPtr.Zero;
			}

			// Token: 0x06002C47 RID: 11335 RVA: 0x000952C9 File Offset: 0x000934C9
			public unsafe override bool TryCloseLibrary(IntPtr handle)
			{
				return Windows.FreeLibrary(new Windows.HMODULE((void*)handle));
			}

			// Token: 0x06002C48 RID: 11336 RVA: 0x000952E0 File Offset: 0x000934E0
			public unsafe override bool TryGetExport(IntPtr handle, string name, out IntPtr ptr)
			{
				byte[] array2;
				byte[] array = (array2 = Unix.MarshalToUtf8(name));
				byte* ptr2;
				if (array == null || array2.Length == 0)
				{
					ptr2 = null;
				}
				else
				{
					ptr2 = &array2[0];
				}
				IntPtr intPtr = (ptr = Windows.GetProcAddress(new Windows.HMODULE((void*)handle), (sbyte*)ptr2));
				array2 = null;
				Unix.FreeMarshalledArray(array);
				return intPtr != IntPtr.Zero;
			}

			// Token: 0x06002C49 RID: 11337 RVA: 0x00095332 File Offset: 0x00093532
			protected override IEnumerable<string> GetLibrarySearchOrder(string name)
			{
				yield return name;
				if (!name.EndsWith(".dll", StringComparison.OrdinalIgnoreCase) && !name.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
				{
					yield return name + ".dll";
				}
				yield break;
			}
		}

		// Token: 0x02000885 RID: 2181
		[Nullable(0)]
		private abstract class LibdlBackend : DynDll.BackendImpl
		{
			// Token: 0x06002C53 RID: 11347 RVA: 0x0009544F File Offset: 0x0009364F
			protected LibdlBackend()
			{
				Unix.DlError();
			}

			// Token: 0x06002C54 RID: 11348 RVA: 0x0009545D File Offset: 0x0009365D
			[DoesNotReturn]
			private static void ThrowError(IntPtr dlerr)
			{
				throw new Win32Exception(Marshal.PtrToStringAnsi(dlerr));
			}

			// Token: 0x06002C55 RID: 11349 RVA: 0x0009546C File Offset: 0x0009366C
			protected override void CheckAndThrowError()
			{
				IntPtr intPtr = DynDll.LibdlBackend.lastDlErrorReturn;
				IntPtr intPtr2;
				if (intPtr == IntPtr.Zero)
				{
					intPtr2 = Unix.DlError();
				}
				else
				{
					intPtr2 = intPtr;
					DynDll.LibdlBackend.lastDlErrorReturn = IntPtr.Zero;
				}
				if (intPtr2 != IntPtr.Zero)
				{
					DynDll.LibdlBackend.ThrowError(intPtr2);
				}
			}

			// Token: 0x06002C56 RID: 11350 RVA: 0x000954B4 File Offset: 0x000936B4
			protected override bool TryOpenLibraryCore([Nullable(2)] string name, Assembly assembly, out IntPtr handle)
			{
				Unix.DlopenFlags dlopenFlags = (Unix.DlopenFlags)258;
				return (handle = Unix.DlOpen(name, dlopenFlags)) != IntPtr.Zero;
			}

			// Token: 0x06002C57 RID: 11351 RVA: 0x000954DD File Offset: 0x000936DD
			public override bool TryCloseLibrary(IntPtr handle)
			{
				return Unix.DlClose(handle);
			}

			// Token: 0x06002C58 RID: 11352 RVA: 0x000954E5 File Offset: 0x000936E5
			public override bool TryGetExport(IntPtr handle, string name, out IntPtr ptr)
			{
				Unix.DlError();
				ptr = Unix.DlSym(handle, name);
				return (DynDll.LibdlBackend.lastDlErrorReturn = Unix.DlError()) == IntPtr.Zero;
			}

			// Token: 0x06002C59 RID: 11353 RVA: 0x0009550C File Offset: 0x0009370C
			public override IntPtr GetExport(IntPtr handle, string name)
			{
				Unix.DlError();
				IntPtr intPtr = Unix.DlSym(handle, name);
				IntPtr intPtr2 = Unix.DlError();
				if (intPtr2 != IntPtr.Zero)
				{
					DynDll.LibdlBackend.ThrowError(intPtr2);
				}
				return intPtr;
			}

			// Token: 0x04003A24 RID: 14884
			[ThreadStatic]
			private static IntPtr lastDlErrorReturn;
		}

		// Token: 0x02000886 RID: 2182
		[NullableContext(0)]
		private sealed class LinuxOSXBackend : DynDll.LibdlBackend
		{
			// Token: 0x06002C5A RID: 11354 RVA: 0x0009553F File Offset: 0x0009373F
			public LinuxOSXBackend(bool isLinux)
			{
				this.isLinux = isLinux;
			}

			// Token: 0x06002C5B RID: 11355 RVA: 0x0009554E File Offset: 0x0009374E
			[NullableContext(1)]
			protected override IEnumerable<string> GetLibrarySearchOrder(string name)
			{
				bool hasSlash = name.Contains('/', StringComparison.Ordinal);
				string suffix = ".dylib";
				if (this.isLinux)
				{
					if (name.EndsWith(".so", StringComparison.Ordinal) || name.Contains(".so.", StringComparison.Ordinal))
					{
						yield return name;
						if (!hasSlash)
						{
							yield return "lib" + name;
						}
						yield return name + ".so";
						if (!hasSlash)
						{
							yield return "lib" + name + ".so";
						}
						yield break;
					}
					suffix = ".so";
				}
				yield return name + suffix;
				if (!hasSlash)
				{
					yield return "lib" + name + suffix;
				}
				yield return name;
				if (!hasSlash)
				{
					yield return "lib" + name;
				}
				bool flag = this.isLinux;
				if (flag)
				{
					bool flag2 = name == "c" || name == "libc";
					flag = flag2;
				}
				if (flag)
				{
					foreach (string text in this.GetLibrarySearchOrder("c.so.6"))
					{
						yield return text;
					}
					IEnumerator<string> enumerator = null;
					foreach (string text2 in this.GetLibrarySearchOrder("glibc"))
					{
						yield return text2;
					}
					enumerator = null;
					foreach (string text3 in this.GetLibrarySearchOrder("glibc.so.6"))
					{
						yield return text3;
					}
					enumerator = null;
				}
				yield break;
				yield break;
			}

			// Token: 0x04003A25 RID: 14885
			private readonly bool isLinux;
		}

		// Token: 0x02000888 RID: 2184
		[NullableContext(0)]
		private sealed class UnknownPosixBackend : DynDll.LibdlBackend
		{
		}
	}
}
