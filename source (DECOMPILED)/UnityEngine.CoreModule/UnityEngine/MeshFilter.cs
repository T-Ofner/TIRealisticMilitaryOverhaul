using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200013D RID: 317
	[NativeHeader("Runtime/Graphics/Mesh/MeshFilter.h")]
	[RequireComponent(typeof(Transform))]
	public sealed class MeshFilter : Component
	{
		// Token: 0x06000D35 RID: 3381 RVA: 0x00004097 File Offset: 0x00002297
		[RequiredByNativeCode]
		private void DontStripMeshFilter()
		{
		}

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x06000D36 RID: 3382
		// (set) Token: 0x06000D37 RID: 3383
		public extern Mesh sharedMesh
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x06000D38 RID: 3384
		// (set) Token: 0x06000D39 RID: 3385
		public extern Mesh mesh
		{
			[NativeName("GetInstantiatedMeshFromScript")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[NativeName("SetInstantiatedMesh")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}
	}
}
