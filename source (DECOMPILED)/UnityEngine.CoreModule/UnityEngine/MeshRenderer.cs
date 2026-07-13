using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000177 RID: 375
	[NativeHeader("Runtime/Graphics/Mesh/MeshRenderer.h")]
	public class MeshRenderer : Renderer
	{
		// Token: 0x06000D77 RID: 3447 RVA: 0x00004097 File Offset: 0x00002297
		[RequiredByNativeCode]
		private void DontStripMeshRenderer()
		{
		}

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x06000D78 RID: 3448
		// (set) Token: 0x06000D79 RID: 3449
		public extern Mesh additionalVertexStreams
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x06000D7A RID: 3450
		// (set) Token: 0x06000D7B RID: 3451
		public extern Mesh enlightenVertexStream
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x06000D7C RID: 3452
		public extern int subMeshStartIndex
		{
			[NativeName("GetSubMeshStartIndex")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}
	}
}
