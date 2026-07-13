using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.Rendering
{
	// Token: 0x020003B0 RID: 944
	[NativeHeader("Runtime/Math/Matrix4x4.h")]
	[NativeHeader("Runtime/Camera/BatchRendererGroup.h")]
	[RequiredByNativeCode]
	[StructLayout(LayoutKind.Sequential)]
	public class BatchRendererGroup : IDisposable
	{
		// Token: 0x06001F7D RID: 8061 RVA: 0x00033F6F File Offset: 0x0003216F
		public BatchRendererGroup(BatchRendererGroup.OnPerformCulling cullingCallback)
		{
			this.m_PerformCulling = cullingCallback;
			this.m_GroupHandle = BatchRendererGroup.Create(this);
		}

		// Token: 0x06001F7E RID: 8062 RVA: 0x00033F97 File Offset: 0x00032197
		public void Dispose()
		{
			BatchRendererGroup.Destroy(this.m_GroupHandle);
			this.m_GroupHandle = IntPtr.Zero;
		}

		// Token: 0x06001F7F RID: 8063 RVA: 0x00033FB4 File Offset: 0x000321B4
		public int AddBatch(Mesh mesh, int subMeshIndex, Material material, int layer, ShadowCastingMode castShadows, bool receiveShadows, bool invertCulling, Bounds bounds, int instanceCount, MaterialPropertyBlock customProps, GameObject associatedSceneObject)
		{
			return this.AddBatch(mesh, subMeshIndex, material, layer, castShadows, receiveShadows, invertCulling, bounds, instanceCount, customProps, associatedSceneObject, 9223372036854775808UL, uint.MaxValue);
		}

		// Token: 0x06001F80 RID: 8064 RVA: 0x00033FEC File Offset: 0x000321EC
		public int AddBatch(Mesh mesh, int subMeshIndex, Material material, int layer, ShadowCastingMode castShadows, bool receiveShadows, bool invertCulling, Bounds bounds, int instanceCount, MaterialPropertyBlock customProps, GameObject associatedSceneObject, ulong sceneCullingMask)
		{
			return this.AddBatch(mesh, subMeshIndex, material, layer, castShadows, receiveShadows, invertCulling, bounds, instanceCount, customProps, associatedSceneObject, sceneCullingMask, uint.MaxValue);
		}

		// Token: 0x06001F81 RID: 8065 RVA: 0x0003401C File Offset: 0x0003221C
		public int AddBatch(Mesh mesh, int subMeshIndex, Material material, int layer, ShadowCastingMode castShadows, bool receiveShadows, bool invertCulling, Bounds bounds, int instanceCount, MaterialPropertyBlock customProps, GameObject associatedSceneObject, ulong sceneCullingMask, uint renderingLayerMask)
		{
			return this.AddBatch_Injected(mesh, subMeshIndex, material, layer, castShadows, receiveShadows, invertCulling, ref bounds, instanceCount, customProps, associatedSceneObject, sceneCullingMask, renderingLayerMask);
		}

		// Token: 0x06001F82 RID: 8066
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern void SetBatchFlags(int batchIndex, ulong flags);

		// Token: 0x06001F83 RID: 8067 RVA: 0x00034046 File Offset: 0x00032246
		public void SetBatchPropertyMetadata(int batchIndex, NativeArray<int> cbufferLengths, NativeArray<int> cbufferMetadata)
		{
			this.InternalSetBatchPropertyMetadata(batchIndex, (IntPtr)cbufferLengths.GetUnsafeReadOnlyPtr<int>(), cbufferLengths.Length, (IntPtr)cbufferMetadata.GetUnsafeReadOnlyPtr<int>(), cbufferMetadata.Length);
		}

		// Token: 0x06001F84 RID: 8068
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void InternalSetBatchPropertyMetadata(int batchIndex, IntPtr cbufferLengths, int cbufferLengthsCount, IntPtr cbufferMetadata, int cbufferMetadataCount);

		// Token: 0x06001F85 RID: 8069
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern void SetInstancingData(int batchIndex, int instanceCount, MaterialPropertyBlock customProps);

		// Token: 0x06001F86 RID: 8070 RVA: 0x00034078 File Offset: 0x00032278
		public unsafe NativeArray<Matrix4x4> GetBatchMatrices(int batchIndex)
		{
			int num = 0;
			void* batchMatrices = this.GetBatchMatrices(batchIndex, out num);
			return NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<Matrix4x4>(batchMatrices, num, Allocator.Invalid);
		}

		// Token: 0x06001F87 RID: 8071 RVA: 0x000340A0 File Offset: 0x000322A0
		public unsafe NativeArray<int> GetBatchScalarArrayInt(int batchIndex, string propertyName)
		{
			int num = 0;
			void* batchScalarArray = this.GetBatchScalarArray(batchIndex, propertyName, out num);
			return NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<int>(batchScalarArray, num, Allocator.Invalid);
		}

		// Token: 0x06001F88 RID: 8072 RVA: 0x000340CC File Offset: 0x000322CC
		public unsafe NativeArray<float> GetBatchScalarArray(int batchIndex, string propertyName)
		{
			int num = 0;
			void* batchScalarArray = this.GetBatchScalarArray(batchIndex, propertyName, out num);
			return NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<float>(batchScalarArray, num, Allocator.Invalid);
		}

		// Token: 0x06001F89 RID: 8073 RVA: 0x000340F8 File Offset: 0x000322F8
		public unsafe NativeArray<int> GetBatchVectorArrayInt(int batchIndex, string propertyName)
		{
			int num = 0;
			void* batchVectorArray = this.GetBatchVectorArray(batchIndex, propertyName, out num);
			return NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<int>(batchVectorArray, num, Allocator.Invalid);
		}

		// Token: 0x06001F8A RID: 8074 RVA: 0x00034124 File Offset: 0x00032324
		public unsafe NativeArray<Vector4> GetBatchVectorArray(int batchIndex, string propertyName)
		{
			int num = 0;
			void* batchVectorArray = this.GetBatchVectorArray(batchIndex, propertyName, out num);
			return NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<Vector4>(batchVectorArray, num, Allocator.Invalid);
		}

		// Token: 0x06001F8B RID: 8075 RVA: 0x00034150 File Offset: 0x00032350
		public unsafe NativeArray<Matrix4x4> GetBatchMatrixArray(int batchIndex, string propertyName)
		{
			int num = 0;
			void* batchMatrixArray = this.GetBatchMatrixArray(batchIndex, propertyName, out num);
			return NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<Matrix4x4>(batchMatrixArray, num, Allocator.Invalid);
		}

		// Token: 0x06001F8C RID: 8076 RVA: 0x0003417C File Offset: 0x0003237C
		public unsafe NativeArray<int> GetBatchScalarArrayInt(int batchIndex, int propertyName)
		{
			int num = 0;
			void* batchScalarArray_Internal = this.GetBatchScalarArray_Internal(batchIndex, propertyName, out num);
			return NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<int>(batchScalarArray_Internal, num, Allocator.Invalid);
		}

		// Token: 0x06001F8D RID: 8077 RVA: 0x000341A8 File Offset: 0x000323A8
		public unsafe NativeArray<float> GetBatchScalarArray(int batchIndex, int propertyName)
		{
			int num = 0;
			void* batchScalarArray_Internal = this.GetBatchScalarArray_Internal(batchIndex, propertyName, out num);
			return NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<float>(batchScalarArray_Internal, num, Allocator.Invalid);
		}

		// Token: 0x06001F8E RID: 8078 RVA: 0x000341D4 File Offset: 0x000323D4
		public unsafe NativeArray<int> GetBatchVectorArrayInt(int batchIndex, int propertyName)
		{
			int num = 0;
			void* batchVectorArray_Internal = this.GetBatchVectorArray_Internal(batchIndex, propertyName, out num);
			return NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<int>(batchVectorArray_Internal, num, Allocator.Invalid);
		}

		// Token: 0x06001F8F RID: 8079 RVA: 0x00034200 File Offset: 0x00032400
		public unsafe NativeArray<Vector4> GetBatchVectorArray(int batchIndex, int propertyName)
		{
			int num = 0;
			void* batchVectorArray_Internal = this.GetBatchVectorArray_Internal(batchIndex, propertyName, out num);
			return NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<Vector4>(batchVectorArray_Internal, num, Allocator.Invalid);
		}

		// Token: 0x06001F90 RID: 8080 RVA: 0x0003422C File Offset: 0x0003242C
		public unsafe NativeArray<Matrix4x4> GetBatchMatrixArray(int batchIndex, int propertyName)
		{
			int num = 0;
			void* batchMatrixArray_Internal = this.GetBatchMatrixArray_Internal(batchIndex, propertyName, out num);
			return NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<Matrix4x4>(batchMatrixArray_Internal, num, Allocator.Invalid);
		}

		// Token: 0x06001F91 RID: 8081 RVA: 0x00034255 File Offset: 0x00032455
		public void SetBatchBounds(int batchIndex, Bounds bounds)
		{
			this.SetBatchBounds_Injected(batchIndex, ref bounds);
		}

		// Token: 0x06001F92 RID: 8082
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern int GetNumBatches();

		// Token: 0x06001F93 RID: 8083
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern void RemoveBatch(int index);

		// Token: 0x06001F94 RID: 8084
		[MethodImpl(MethodImplOptions.InternalCall)]
		private unsafe extern void* GetBatchMatrices(int batchIndex, out int matrixCount);

		// Token: 0x06001F95 RID: 8085
		[MethodImpl(MethodImplOptions.InternalCall)]
		private unsafe extern void* GetBatchScalarArray(int batchIndex, string propertyName, out int elementCount);

		// Token: 0x06001F96 RID: 8086
		[MethodImpl(MethodImplOptions.InternalCall)]
		private unsafe extern void* GetBatchVectorArray(int batchIndex, string propertyName, out int elementCount);

		// Token: 0x06001F97 RID: 8087
		[MethodImpl(MethodImplOptions.InternalCall)]
		private unsafe extern void* GetBatchMatrixArray(int batchIndex, string propertyName, out int elementCount);

		// Token: 0x06001F98 RID: 8088
		[NativeName("GetBatchScalarArray")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private unsafe extern void* GetBatchScalarArray_Internal(int batchIndex, int propertyName, out int elementCount);

		// Token: 0x06001F99 RID: 8089
		[NativeName("GetBatchVectorArray")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private unsafe extern void* GetBatchVectorArray_Internal(int batchIndex, int propertyName, out int elementCount);

		// Token: 0x06001F9A RID: 8090
		[NativeName("GetBatchMatrixArray")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private unsafe extern void* GetBatchMatrixArray_Internal(int batchIndex, int propertyName, out int elementCount);

		// Token: 0x06001F9B RID: 8091
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern void EnableVisibleIndicesYArray(bool enabled);

		// Token: 0x06001F9C RID: 8092
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern IntPtr Create(BatchRendererGroup group);

		// Token: 0x06001F9D RID: 8093
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void Destroy(IntPtr groupHandle);

		// Token: 0x06001F9E RID: 8094 RVA: 0x00034260 File Offset: 0x00032460
		[RequiredByNativeCode]
		private unsafe static void InvokeOnPerformCulling(BatchRendererGroup group, ref BatchRendererCullingOutput context, ref LODParameters lodParameters)
		{
			NativeArray<Plane> nativeArray = NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<Plane>((void*)context.cullingPlanes, context.cullingPlanesCount, Allocator.Invalid);
			NativeArray<BatchVisibility> nativeArray2 = NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<BatchVisibility>((void*)context.batchVisibility, context.batchVisibilityCount, Allocator.Invalid);
			NativeArray<int> nativeArray3 = NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<int>((void*)context.visibleIndices, context.visibleIndicesCount, Allocator.Invalid);
			NativeArray<int> nativeArray4 = NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<int>((void*)context.visibleIndicesY, context.visibleIndicesCount, Allocator.Invalid);
			try
			{
				context.cullingJobsFence = group.m_PerformCulling(group, new BatchCullingContext(nativeArray, nativeArray2, nativeArray3, nativeArray4, lodParameters, context.cullingMatrix, context.nearPlane));
			}
			finally
			{
				JobHandle.ScheduleBatchedJobs();
			}
		}

		// Token: 0x06001F9F RID: 8095
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern int AddBatch_Injected(Mesh mesh, int subMeshIndex, Material material, int layer, ShadowCastingMode castShadows, bool receiveShadows, bool invertCulling, ref Bounds bounds, int instanceCount, MaterialPropertyBlock customProps, GameObject associatedSceneObject, ulong sceneCullingMask, uint renderingLayerMask);

		// Token: 0x06001FA0 RID: 8096
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void SetBatchBounds_Injected(int batchIndex, ref Bounds bounds);

		// Token: 0x04000B7B RID: 2939
		private IntPtr m_GroupHandle = IntPtr.Zero;

		// Token: 0x04000B7C RID: 2940
		private BatchRendererGroup.OnPerformCulling m_PerformCulling;

		// Token: 0x020003B1 RID: 945
		// (Invoke) Token: 0x06001FA2 RID: 8098
		public delegate JobHandle OnPerformCulling(BatchRendererGroup rendererGroup, BatchCullingContext cullingContext);
	}
}
