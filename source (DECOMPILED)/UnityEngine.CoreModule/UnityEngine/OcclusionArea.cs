using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x02000135 RID: 309
	[NativeHeader("Runtime/Camera/OcclusionArea.h")]
	public sealed class OcclusionArea : Component
	{
		// Token: 0x17000298 RID: 664
		// (get) Token: 0x06000CAB RID: 3243 RVA: 0x00011098 File Offset: 0x0000F298
		// (set) Token: 0x06000CAC RID: 3244 RVA: 0x000110AE File Offset: 0x0000F2AE
		public Vector3 center
		{
			get
			{
				Vector3 vector;
				this.get_center_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_center_Injected(ref value);
			}
		}

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x06000CAD RID: 3245 RVA: 0x000110B8 File Offset: 0x0000F2B8
		// (set) Token: 0x06000CAE RID: 3246 RVA: 0x000110CE File Offset: 0x0000F2CE
		public Vector3 size
		{
			get
			{
				Vector3 vector;
				this.get_size_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_size_Injected(ref value);
			}
		}

		// Token: 0x06000CB0 RID: 3248
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_center_Injected(out Vector3 ret);

		// Token: 0x06000CB1 RID: 3249
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void set_center_Injected(ref Vector3 value);

		// Token: 0x06000CB2 RID: 3250
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_size_Injected(out Vector3 ret);

		// Token: 0x06000CB3 RID: 3251
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void set_size_Injected(ref Vector3 value);
	}
}
