using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x020001B1 RID: 433
	[NativeHeader("Runtime/Export/Networking/Ping.bindings.h")]
	public sealed class Ping
	{
		// Token: 0x06001405 RID: 5125 RVA: 0x00020BAD File Offset: 0x0001EDAD
		public Ping(string address)
		{
			this.m_Ptr = Ping.Internal_Create(address);
		}

		// Token: 0x06001406 RID: 5126 RVA: 0x00020BC4 File Offset: 0x0001EDC4
		~Ping()
		{
			this.DestroyPing();
		}

		// Token: 0x06001407 RID: 5127 RVA: 0x00020BF4 File Offset: 0x0001EDF4
		[ThreadAndSerializationSafe]
		public void DestroyPing()
		{
			bool flag = this.m_Ptr == IntPtr.Zero;
			if (!flag)
			{
				Ping.Internal_Destroy(this.m_Ptr);
				this.m_Ptr = IntPtr.Zero;
			}
		}

		// Token: 0x06001408 RID: 5128
		[FreeFunction("DestroyPing", IsThreadSafe = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void Internal_Destroy(IntPtr ptr);

		// Token: 0x06001409 RID: 5129
		[FreeFunction("CreatePing")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern IntPtr Internal_Create(string address);

		// Token: 0x1700040F RID: 1039
		// (get) Token: 0x0600140A RID: 5130 RVA: 0x00020C30 File Offset: 0x0001EE30
		public bool isDone
		{
			get
			{
				bool flag = this.m_Ptr == IntPtr.Zero;
				return !flag && this.Internal_IsDone();
			}
		}

		// Token: 0x0600140B RID: 5131
		[NativeName("GetIsDone")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern bool Internal_IsDone();

		// Token: 0x17000410 RID: 1040
		// (get) Token: 0x0600140C RID: 5132
		public extern int time
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x17000411 RID: 1041
		// (get) Token: 0x0600140D RID: 5133
		public extern string ip
		{
			[NativeName("GetIP")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x0400071B RID: 1819
		internal IntPtr m_Ptr;
	}
}
