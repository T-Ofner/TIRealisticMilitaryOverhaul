using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020000DA RID: 218
	[NativeHeader("Runtime/Export/Bootstrap/BootConfig.bindings.h")]
	internal class BootConfigData
	{
		// Token: 0x060003D7 RID: 983 RVA: 0x000068AB File Offset: 0x00004AAB
		public void AddKey(string key)
		{
			this.Append(key, null);
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x000068B8 File Offset: 0x00004AB8
		public string Get(string key)
		{
			return this.GetValue(key, 0);
		}

		// Token: 0x060003D9 RID: 985 RVA: 0x000068D4 File Offset: 0x00004AD4
		public string Get(string key, int index)
		{
			return this.GetValue(key, index);
		}

		// Token: 0x060003DA RID: 986
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern void Append(string key, string value);

		// Token: 0x060003DB RID: 987
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern void Set(string key, string value);

		// Token: 0x060003DC RID: 988
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern string GetValue(string key, int index);

		// Token: 0x060003DD RID: 989 RVA: 0x000068F0 File Offset: 0x00004AF0
		[RequiredByNativeCode]
		private static BootConfigData WrapBootConfigData(IntPtr nativeHandle)
		{
			return new BootConfigData(nativeHandle);
		}

		// Token: 0x060003DE RID: 990 RVA: 0x00006908 File Offset: 0x00004B08
		private BootConfigData(IntPtr nativeHandle)
		{
			bool flag = nativeHandle == IntPtr.Zero;
			if (flag)
			{
				throw new ArgumentException("native handle can not be null");
			}
			this.m_Ptr = nativeHandle;
		}

		// Token: 0x040002CA RID: 714
		private IntPtr m_Ptr;
	}
}
