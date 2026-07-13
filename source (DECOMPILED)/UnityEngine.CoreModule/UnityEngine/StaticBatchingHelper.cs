using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x02000180 RID: 384
	[NativeHeader("Runtime/Graphics/Mesh/MeshCombiner.h")]
	[NativeHeader("Runtime/Graphics/Mesh/MeshScriptBindings.h")]
	internal struct StaticBatchingHelper
	{
		// Token: 0x06000F0F RID: 3855
		[FreeFunction("MeshScripting::CombineMeshVerticesForStaticBatching")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern Mesh InternalCombineVertices(MeshSubsetCombineUtility.MeshInstance[] meshes, string meshName);

		// Token: 0x06000F10 RID: 3856
		[FreeFunction("MeshScripting::CombineMeshIndicesForStaticBatching")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern void InternalCombineIndices(MeshSubsetCombineUtility.SubMeshInstance[] submeshes, Mesh combinedMesh);

		// Token: 0x06000F11 RID: 3857
		[FreeFunction("IsMeshBatchable")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern bool IsMeshBatchable(Mesh mesh);
	}
}
