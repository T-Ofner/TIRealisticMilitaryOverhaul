using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x020000DC RID: 220
	[NativeHeader("Runtime/Misc/Cache.h")]
	[StaticAccessor("CacheWrapper", StaticAccessorType.DoubleColon)]
	public struct Cache : IEquatable<Cache>
	{
		// Token: 0x170000CC RID: 204
		// (get) Token: 0x060003E4 RID: 996 RVA: 0x00006998 File Offset: 0x00004B98
		internal int handle
		{
			get
			{
				return this.m_Handle;
			}
		}

		// Token: 0x060003E5 RID: 997 RVA: 0x000069B0 File Offset: 0x00004BB0
		public static bool operator ==(Cache lhs, Cache rhs)
		{
			return lhs.handle == rhs.handle;
		}

		// Token: 0x060003E6 RID: 998 RVA: 0x000069D4 File Offset: 0x00004BD4
		public static bool operator !=(Cache lhs, Cache rhs)
		{
			return lhs.handle != rhs.handle;
		}

		// Token: 0x060003E7 RID: 999 RVA: 0x000069FC File Offset: 0x00004BFC
		public override int GetHashCode()
		{
			return this.m_Handle;
		}

		// Token: 0x060003E8 RID: 1000 RVA: 0x00006A14 File Offset: 0x00004C14
		public override bool Equals(object other)
		{
			return other is Cache && this.Equals((Cache)other);
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x00006A40 File Offset: 0x00004C40
		public bool Equals(Cache other)
		{
			return this.handle == other.handle;
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x060003EA RID: 1002 RVA: 0x00006A64 File Offset: 0x00004C64
		public bool valid
		{
			get
			{
				return Cache.Cache_IsValid(this.m_Handle);
			}
		}

		// Token: 0x060003EB RID: 1003
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern bool Cache_IsValid(int handle);

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x060003EC RID: 1004 RVA: 0x00006A84 File Offset: 0x00004C84
		public bool ready
		{
			get
			{
				return Cache.Cache_IsReady(this.m_Handle);
			}
		}

		// Token: 0x060003ED RID: 1005
		[NativeThrows]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern bool Cache_IsReady(int handle);

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x060003EE RID: 1006 RVA: 0x00006AA4 File Offset: 0x00004CA4
		public bool readOnly
		{
			get
			{
				return Cache.Cache_IsReadonly(this.m_Handle);
			}
		}

		// Token: 0x060003EF RID: 1007
		[NativeThrows]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern bool Cache_IsReadonly(int handle);

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x060003F0 RID: 1008 RVA: 0x00006AC4 File Offset: 0x00004CC4
		public string path
		{
			get
			{
				return Cache.Cache_GetPath(this.m_Handle);
			}
		}

		// Token: 0x060003F1 RID: 1009
		[NativeThrows]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern string Cache_GetPath(int handle);

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x060003F2 RID: 1010 RVA: 0x00006AE4 File Offset: 0x00004CE4
		public int index
		{
			get
			{
				return Cache.Cache_GetIndex(this.m_Handle);
			}
		}

		// Token: 0x060003F3 RID: 1011
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern int Cache_GetIndex(int handle);

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x060003F4 RID: 1012 RVA: 0x00006B04 File Offset: 0x00004D04
		public long spaceFree
		{
			get
			{
				return Cache.Cache_GetSpaceFree(this.m_Handle);
			}
		}

		// Token: 0x060003F5 RID: 1013
		[NativeThrows]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern long Cache_GetSpaceFree(int handle);

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x060003F6 RID: 1014 RVA: 0x00006B24 File Offset: 0x00004D24
		// (set) Token: 0x060003F7 RID: 1015 RVA: 0x00006B41 File Offset: 0x00004D41
		public long maximumAvailableStorageSpace
		{
			get
			{
				return Cache.Cache_GetMaximumDiskSpaceAvailable(this.m_Handle);
			}
			set
			{
				Cache.Cache_SetMaximumDiskSpaceAvailable(this.m_Handle, value);
			}
		}

		// Token: 0x060003F8 RID: 1016
		[NativeThrows]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern long Cache_GetMaximumDiskSpaceAvailable(int handle);

		// Token: 0x060003F9 RID: 1017
		[NativeThrows]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern void Cache_SetMaximumDiskSpaceAvailable(int handle, long value);

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x060003FA RID: 1018 RVA: 0x00006B54 File Offset: 0x00004D54
		public long spaceOccupied
		{
			get
			{
				return Cache.Cache_GetCachingDiskSpaceUsed(this.m_Handle);
			}
		}

		// Token: 0x060003FB RID: 1019
		[NativeThrows]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern long Cache_GetCachingDiskSpaceUsed(int handle);

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x060003FC RID: 1020 RVA: 0x00006B74 File Offset: 0x00004D74
		// (set) Token: 0x060003FD RID: 1021 RVA: 0x00006B91 File Offset: 0x00004D91
		public int expirationDelay
		{
			get
			{
				return Cache.Cache_GetExpirationDelay(this.m_Handle);
			}
			set
			{
				Cache.Cache_SetExpirationDelay(this.m_Handle, value);
			}
		}

		// Token: 0x060003FE RID: 1022
		[NativeThrows]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern int Cache_GetExpirationDelay(int handle);

		// Token: 0x060003FF RID: 1023
		[NativeThrows]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern void Cache_SetExpirationDelay(int handle, int value);

		// Token: 0x06000400 RID: 1024 RVA: 0x00006BA4 File Offset: 0x00004DA4
		public bool ClearCache()
		{
			return Cache.Cache_ClearCache(this.m_Handle);
		}

		// Token: 0x06000401 RID: 1025
		[NativeThrows]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern bool Cache_ClearCache(int handle);

		// Token: 0x06000402 RID: 1026 RVA: 0x00006BC4 File Offset: 0x00004DC4
		public bool ClearCache(int expiration)
		{
			return Cache.Cache_ClearCache_Expiration(this.m_Handle, expiration);
		}

		// Token: 0x06000403 RID: 1027
		[NativeThrows]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern bool Cache_ClearCache_Expiration(int handle, int expiration);

		// Token: 0x040002CD RID: 717
		private int m_Handle;
	}
}
