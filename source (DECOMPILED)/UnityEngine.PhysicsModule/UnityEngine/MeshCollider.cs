using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200001E RID: 30
	[RequiredByNativeCode]
	[NativeHeader("Runtime/Graphics/Mesh/Mesh.h")]
	[NativeHeader("Modules/Physics/MeshCollider.h")]
	public class MeshCollider : Collider
	{
		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000130 RID: 304
		// (set) Token: 0x06000131 RID: 305
		public extern Mesh sharedMesh
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000132 RID: 306
		// (set) Token: 0x06000133 RID: 307
		public extern bool convex
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000134 RID: 308 RVA: 0x000030BC File Offset: 0x000012BC
		// (set) Token: 0x06000135 RID: 309 RVA: 0x0000214B File Offset: 0x0000034B
		[Obsolete("MeshCollider.inflateMesh is no longer supported. The new cooking algorithm doesn't need inflation to be used.")]
		public bool inflateMesh
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000136 RID: 310
		// (set) Token: 0x06000137 RID: 311
		public extern MeshColliderCookingOptions cookingOptions
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000138 RID: 312 RVA: 0x000030D0 File Offset: 0x000012D0
		// (set) Token: 0x06000139 RID: 313 RVA: 0x0000214B File Offset: 0x0000034B
		[Obsolete("MeshCollider.skinWidth is no longer used.")]
		public float skinWidth
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x0600013A RID: 314 RVA: 0x000030E8 File Offset: 0x000012E8
		// (set) Token: 0x0600013B RID: 315 RVA: 0x0000214B File Offset: 0x0000034B
		[Obsolete("Configuring smooth sphere collisions is no longer needed.")]
		public bool smoothSphereCollisions
		{
			get
			{
				return true;
			}
			set
			{
			}
		}
	}
}
