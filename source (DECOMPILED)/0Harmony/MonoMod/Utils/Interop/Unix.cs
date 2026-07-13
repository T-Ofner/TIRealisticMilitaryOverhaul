using System;
using System.Buffers;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace MonoMod.Utils.Interop
{
	// Token: 0x020008BE RID: 2238
	internal static class Unix
	{
		// Token: 0x06002DF9 RID: 11769
		[DllImport("libc", CallingConvention = CallingConvention.Cdecl, EntryPoint = "uname", SetLastError = true)]
		public unsafe static extern int Uname(byte* buf);

		// Token: 0x06002DFA RID: 11770
		[DllImport("dl", CallingConvention = CallingConvention.Cdecl, EntryPoint = "dlopen")]
		private unsafe static extern IntPtr DL1dlopen(byte* filename, Unix.DlopenFlags flags);

		// Token: 0x06002DFB RID: 11771
		[DllImport("dl", CallingConvention = CallingConvention.Cdecl, EntryPoint = "dlclose")]
		private static extern int DL1dlclose(IntPtr handle);

		// Token: 0x06002DFC RID: 11772
		[DllImport("dl", CallingConvention = CallingConvention.Cdecl, EntryPoint = "dlsym")]
		private unsafe static extern IntPtr DL1dlsym(IntPtr handle, byte* symbol);

		// Token: 0x06002DFD RID: 11773
		[DllImport("dl", CallingConvention = CallingConvention.Cdecl, EntryPoint = "dlerror")]
		private static extern IntPtr DL1dlerror();

		// Token: 0x06002DFE RID: 11774
		[DllImport("libdl.so.2", CallingConvention = CallingConvention.Cdecl, EntryPoint = "dlopen")]
		private unsafe static extern IntPtr DL2dlopen(byte* filename, Unix.DlopenFlags flags);

		// Token: 0x06002DFF RID: 11775
		[DllImport("libdl.so.2", CallingConvention = CallingConvention.Cdecl, EntryPoint = "dlclose")]
		private static extern int DL2dlclose(IntPtr handle);

		// Token: 0x06002E00 RID: 11776
		[DllImport("libdl.so.2", CallingConvention = CallingConvention.Cdecl, EntryPoint = "dlsym")]
		private unsafe static extern IntPtr DL2dlsym(IntPtr handle, byte* symbol);

		// Token: 0x06002E01 RID: 11777
		[DllImport("libdl.so.2", CallingConvention = CallingConvention.Cdecl, EntryPoint = "dlerror")]
		private static extern IntPtr DL2dlerror();

		// Token: 0x06002E02 RID: 11778 RVA: 0x000A0790 File Offset: 0x0009E990
		[NullableContext(2)]
		internal static byte[] MarshalToUtf8(string str)
		{
			if (str == null)
			{
				return null;
			}
			int byteCount = Encoding.UTF8.GetByteCount(str);
			byte[] array = ArrayPool<byte>.Shared.Rent(byteCount + 1);
			array.AsSpan<byte>().Clear();
			Encoding.UTF8.GetBytes(str, 0, str.Length, array, 0);
			return array;
		}

		// Token: 0x06002E03 RID: 11779 RVA: 0x000A07E0 File Offset: 0x0009E9E0
		[NullableContext(2)]
		internal static void FreeMarshalledArray(byte[] arr)
		{
			if (arr == null)
			{
				return;
			}
			ArrayPool<byte>.Shared.Return(arr, false);
		}

		// Token: 0x06002E04 RID: 11780 RVA: 0x000A07F4 File Offset: 0x0009E9F4
		[NullableContext(2)]
		public unsafe static IntPtr DlOpen(string filename, Unix.DlopenFlags flags)
		{
			byte[] array = Unix.MarshalToUtf8(filename);
			IntPtr intPtr;
			try
			{
				for (;;)
				{
					try
					{
						try
						{
							byte[] array2;
							byte* ptr;
							if ((array2 = array) == null || array2.Length == 0)
							{
								ptr = null;
							}
							else
							{
								ptr = &array2[0];
							}
							int num = Unix.dlVersion;
							if (num != 0 && num == 1)
							{
								intPtr = Unix.DL2dlopen(ptr, flags);
								break;
							}
							intPtr = Unix.DL1dlopen(ptr, flags);
							break;
						}
						finally
						{
							byte[] array2 = null;
						}
					}
					catch (DllNotFoundException obj) when (Unix.dlVersion > 0)
					{
						Unix.dlVersion--;
					}
				}
			}
			finally
			{
				Unix.FreeMarshalledArray(array);
			}
			return intPtr;
		}

		// Token: 0x06002E05 RID: 11781 RVA: 0x000A08A4 File Offset: 0x0009EAA4
		public static bool DlClose(IntPtr handle)
		{
			bool flag;
			for (;;)
			{
				try
				{
					int num = Unix.dlVersion;
					if (num != 0 && num == 1)
					{
						flag = Unix.DL2dlclose(handle) == 0;
					}
					else
					{
						flag = Unix.DL1dlclose(handle) == 0;
					}
				}
				catch (DllNotFoundException obj) when (Unix.dlVersion > 0)
				{
					Unix.dlVersion--;
					continue;
				}
				break;
			}
			return flag;
		}

		// Token: 0x06002E06 RID: 11782 RVA: 0x000A0914 File Offset: 0x0009EB14
		[NullableContext(1)]
		public unsafe static IntPtr DlSym(IntPtr handle, string symbol)
		{
			byte[] array = Unix.MarshalToUtf8(symbol);
			IntPtr intPtr;
			try
			{
				for (;;)
				{
					try
					{
						try
						{
							byte[] array2;
							byte* ptr;
							if ((array2 = array) == null || array2.Length == 0)
							{
								ptr = null;
							}
							else
							{
								ptr = &array2[0];
							}
							int num = Unix.dlVersion;
							if (num != 0 && num == 1)
							{
								intPtr = Unix.DL2dlsym(handle, ptr);
								break;
							}
							intPtr = Unix.DL1dlsym(handle, ptr);
							break;
						}
						finally
						{
							byte[] array2 = null;
						}
					}
					catch (DllNotFoundException obj) when (Unix.dlVersion > 0)
					{
						Unix.dlVersion--;
					}
				}
			}
			finally
			{
				Unix.FreeMarshalledArray(array);
			}
			return intPtr;
		}

		// Token: 0x06002E07 RID: 11783 RVA: 0x000A09C4 File Offset: 0x0009EBC4
		public static IntPtr DlError()
		{
			IntPtr intPtr;
			for (;;)
			{
				try
				{
					int num = Unix.dlVersion;
					if (num != 0 && num == 1)
					{
						intPtr = Unix.DL2dlerror();
					}
					else
					{
						intPtr = Unix.DL1dlerror();
					}
				}
				catch (DllNotFoundException obj) when (Unix.dlVersion > 0)
				{
					Unix.dlVersion--;
					continue;
				}
				break;
			}
			return intPtr;
		}

		// Token: 0x04003ADB RID: 15067
		[Nullable(1)]
		public const string LibC = "libc";

		// Token: 0x04003ADC RID: 15068
		[Nullable(1)]
		public const string DL1 = "dl";

		// Token: 0x04003ADD RID: 15069
		[Nullable(1)]
		public const string DL2 = "libdl.so.2";

		// Token: 0x04003ADE RID: 15070
		public const int AT_PLATFORM = 15;

		// Token: 0x04003ADF RID: 15071
		private static int dlVersion = 1;

		// Token: 0x020008BF RID: 2239
		public struct LinuxAuxvEntry
		{
			// Token: 0x04003AE0 RID: 15072
			[NativeInteger]
			public IntPtr Key;

			// Token: 0x04003AE1 RID: 15073
			[NativeInteger]
			public IntPtr Value;
		}

		// Token: 0x020008C0 RID: 2240
		public enum DlopenFlags
		{
			// Token: 0x04003AE3 RID: 15075
			RTLD_LAZY = 1,
			// Token: 0x04003AE4 RID: 15076
			RTLD_NOW,
			// Token: 0x04003AE5 RID: 15077
			RTLD_LOCAL = 0,
			// Token: 0x04003AE6 RID: 15078
			RTLD_GLOBAL = 256
		}
	}
}
