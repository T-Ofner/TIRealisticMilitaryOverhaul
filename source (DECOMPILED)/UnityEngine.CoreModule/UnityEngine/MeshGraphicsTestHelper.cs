using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x02000181 RID: 385
	[NativeHeader("Runtime/Graphics/Mesh/MeshScriptBindings.h")]
	internal struct MeshGraphicsTestHelper
	{
		// Token: 0x06000F12 RID: 3858
		[FreeFunction("MeshGraphicsTestHelper::InternalEnableComputeBufferBindings")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern void InternalEnableComputeBufferBindings([NotNull("ArgumentNullException")] Mesh mesh);

		// Token: 0x06000F13 RID: 3859
		[FreeFunction("MeshGraphicsTestHelper::InternalEnableComputeBufferBindingsSkinned")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern void InternalEnableComputeBufferBindingsSkinned([NotNull("ArgumentNullException")] SkinnedMeshRenderer mesh);

		// Token: 0x06000F14 RID: 3860
		[FreeFunction("MeshGraphicsTestHelper::InternalAssignComputeBuffer")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern bool InternalAssignComputeBuffer([NotNull("ArgumentNullException")] Mesh mesh, [NotNull("ArgumentNullException")] ComputeShader shader, int kernelIndex, int iboTargetID, int vboTargetID);

		// Token: 0x06000F15 RID: 3861
		[FreeFunction("MeshGraphicsTestHelper::InternalAssignComputeBufferSkinned")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern bool InternalAssignComputeBufferSkinned([NotNull("ArgumentNullException")] SkinnedMeshRenderer mesh, [NotNull("ArgumentNullException")] ComputeShader shader, int kernelIndex, int vboTargetID);

		// Token: 0x06000F16 RID: 3862
		[FreeFunction("MeshGraphicsTestHelper::InternalSetChannelInfo")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern bool InternalSetChannelInfo([NotNull("ArgumentNullException")] Mesh mesh, [NotNull("ArgumentNullException")] ComputeShader shader, int kernelIndex, int vertexStrideID, int positionOffsetID, int normalOffsetID, int uvOffsetID, int colorOffsetID);
	}
}
