using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting.APIUpdating;

namespace UnityEngine.U2D
{
	// Token: 0x0200024B RID: 587
	[NativeHeader("Runtime/2D/Common/PixelSnapping.h")]
	[MovedFrom("UnityEngine.Experimental.U2D")]
	public static class PixelPerfectRendering
	{
		// Token: 0x17000527 RID: 1319
		// (get) Token: 0x06001945 RID: 6469
		// (set) Token: 0x06001946 RID: 6470
		public static extern float pixelSnapSpacing
		{
			[FreeFunction("GetPixelSnapSpacing")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[FreeFunction("SetPixelSnapSpacing")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}
	}
}
