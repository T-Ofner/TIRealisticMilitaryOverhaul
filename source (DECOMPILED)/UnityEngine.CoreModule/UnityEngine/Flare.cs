using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x02000136 RID: 310
	[NativeHeader("Runtime/Camera/Flare.h")]
	public sealed class Flare : Object
	{
		// Token: 0x06000CB4 RID: 3252 RVA: 0x000110D8 File Offset: 0x0000F2D8
		public Flare()
		{
			Flare.Internal_Create(this);
		}

		// Token: 0x06000CB5 RID: 3253
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void Internal_Create([Writable] Flare self);
	}
}
