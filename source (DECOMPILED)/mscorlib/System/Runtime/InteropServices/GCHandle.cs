using System;
using System.Runtime.CompilerServices;
using System.Threading;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000915 RID: 2325
	[MonoTODO("Struct should be [StructLayout(LayoutKind.Sequential)] but will need to be reordered for that.")]
	[ComVisible(true)]
	public struct GCHandle
	{
		// Token: 0x060055DE RID: 21982 RVA: 0x001296EF File Offset: 0x001278EF
		private GCHandle(IntPtr h)
		{
			this.handle = (int)h;
		}

		// Token: 0x060055DF RID: 21983 RVA: 0x001296FD File Offset: 0x001278FD
		private GCHandle(object obj)
		{
			this = new GCHandle(obj, GCHandleType.Normal);
		}

		// Token: 0x060055E0 RID: 21984 RVA: 0x00129707 File Offset: 0x00127907
		internal GCHandle(object value, GCHandleType type)
		{
			if (type < GCHandleType.Weak || type > GCHandleType.Pinned)
			{
				type = GCHandleType.Normal;
			}
			this.handle = GCHandle.GetTargetHandle(value, 0, type);
		}

		// Token: 0x17000F06 RID: 3846
		// (get) Token: 0x060055E1 RID: 21985 RVA: 0x00129722 File Offset: 0x00127922
		public bool IsAllocated
		{
			get
			{
				return this.handle != 0;
			}
		}

		// Token: 0x17000F07 RID: 3847
		// (get) Token: 0x060055E2 RID: 21986 RVA: 0x0012972D File Offset: 0x0012792D
		// (set) Token: 0x060055E3 RID: 21987 RVA: 0x00129752 File Offset: 0x00127952
		public object Target
		{
			get
			{
				if (!this.IsAllocated)
				{
					throw new InvalidOperationException(Locale.GetText("Handle is not allocated"));
				}
				return GCHandle.GetTarget(this.handle);
			}
			set
			{
				this.handle = GCHandle.GetTargetHandle(value, this.handle, (GCHandleType)(-1));
			}
		}

		// Token: 0x060055E4 RID: 21988 RVA: 0x00129767 File Offset: 0x00127967
		public IntPtr AddrOfPinnedObject()
		{
			IntPtr addrOfPinnedObject = GCHandle.GetAddrOfPinnedObject(this.handle);
			if (addrOfPinnedObject == (IntPtr)(-1))
			{
				throw new ArgumentException("Object contains non-primitive or non-blittable data.");
			}
			if (addrOfPinnedObject == (IntPtr)(-2))
			{
				throw new InvalidOperationException("Handle is not pinned.");
			}
			return addrOfPinnedObject;
		}

		// Token: 0x060055E5 RID: 21989 RVA: 0x001297A7 File Offset: 0x001279A7
		public static GCHandle Alloc(object value)
		{
			return new GCHandle(value);
		}

		// Token: 0x060055E6 RID: 21990 RVA: 0x001297AF File Offset: 0x001279AF
		public static GCHandle Alloc(object value, GCHandleType type)
		{
			return new GCHandle(value, type);
		}

		// Token: 0x060055E7 RID: 21991 RVA: 0x001297B8 File Offset: 0x001279B8
		public void Free()
		{
			int num = this.handle;
			if (num != 0 && Interlocked.CompareExchange(ref this.handle, 0, num) == num)
			{
				GCHandle.FreeHandle(num);
				return;
			}
			throw new InvalidOperationException("Handle is not initialized.");
		}

		// Token: 0x060055E8 RID: 21992 RVA: 0x001297F0 File Offset: 0x001279F0
		public static explicit operator IntPtr(GCHandle value)
		{
			return (IntPtr)value.handle;
		}

		// Token: 0x060055E9 RID: 21993 RVA: 0x001297FD File Offset: 0x001279FD
		public static explicit operator GCHandle(IntPtr value)
		{
			if (value == IntPtr.Zero)
			{
				throw new InvalidOperationException("GCHandle value cannot be zero");
			}
			if (!GCHandle.CheckCurrentDomain((int)value))
			{
				throw new ArgumentException("GCHandle value belongs to a different domain");
			}
			return new GCHandle(value);
		}

		// Token: 0x060055EA RID: 21994
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern bool CheckCurrentDomain(int handle);

		// Token: 0x060055EB RID: 21995
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern object GetTarget(int handle);

		// Token: 0x060055EC RID: 21996
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern int GetTargetHandle(object obj, int handle, GCHandleType type);

		// Token: 0x060055ED RID: 21997
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void FreeHandle(int handle);

		// Token: 0x060055EE RID: 21998
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern IntPtr GetAddrOfPinnedObject(int handle);

		// Token: 0x060055EF RID: 21999 RVA: 0x00129835 File Offset: 0x00127A35
		public static bool operator ==(GCHandle a, GCHandle b)
		{
			return a.handle == b.handle;
		}

		// Token: 0x060055F0 RID: 22000 RVA: 0x00129845 File Offset: 0x00127A45
		public static bool operator !=(GCHandle a, GCHandle b)
		{
			return !(a == b);
		}

		// Token: 0x060055F1 RID: 22001 RVA: 0x00129851 File Offset: 0x00127A51
		public override bool Equals(object o)
		{
			return o is GCHandle && this == (GCHandle)o;
		}

		// Token: 0x060055F2 RID: 22002 RVA: 0x0012986E File Offset: 0x00127A6E
		public override int GetHashCode()
		{
			return this.handle.GetHashCode();
		}

		// Token: 0x060055F3 RID: 22003 RVA: 0x0012987B File Offset: 0x00127A7B
		public static GCHandle FromIntPtr(IntPtr value)
		{
			return (GCHandle)value;
		}

		// Token: 0x060055F4 RID: 22004 RVA: 0x00129883 File Offset: 0x00127A83
		public static IntPtr ToIntPtr(GCHandle value)
		{
			return (IntPtr)value;
		}

		// Token: 0x04002DA0 RID: 11680
		private int handle;
	}
}
