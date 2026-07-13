using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.Experimental.Rendering
{
	// Token: 0x02000436 RID: 1078
	[UsedByNativeCode]
	[NativeHeader("Runtime/Export/Graphics/RayTracingAccelerationStructure.bindings.h")]
	[NativeHeader("Runtime/Shaders/RayTracingAccelerationStructure.h")]
	public sealed class RayTracingAccelerationStructure : IDisposable
	{
		// Token: 0x060024BC RID: 9404 RVA: 0x0003D7E8 File Offset: 0x0003B9E8
		~RayTracingAccelerationStructure()
		{
			this.Dispose(false);
		}

		// Token: 0x060024BD RID: 9405 RVA: 0x0003D81C File Offset: 0x0003BA1C
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x060024BE RID: 9406 RVA: 0x0003D830 File Offset: 0x0003BA30
		private void Dispose(bool disposing)
		{
			if (disposing)
			{
				RayTracingAccelerationStructure.Destroy(this);
			}
			this.m_Ptr = IntPtr.Zero;
		}

		// Token: 0x060024BF RID: 9407 RVA: 0x0003D857 File Offset: 0x0003BA57
		public RayTracingAccelerationStructure(RayTracingAccelerationStructure.RASSettings settings)
		{
			this.m_Ptr = RayTracingAccelerationStructure.Create(settings);
		}

		// Token: 0x060024C0 RID: 9408 RVA: 0x0003D870 File Offset: 0x0003BA70
		public RayTracingAccelerationStructure()
		{
			this.m_Ptr = RayTracingAccelerationStructure.Create(new RayTracingAccelerationStructure.RASSettings
			{
				rayTracingModeMask = RayTracingAccelerationStructure.RayTracingModeMask.Everything,
				managementMode = RayTracingAccelerationStructure.ManagementMode.Manual,
				layerMask = -1
			});
		}

		// Token: 0x060024C1 RID: 9409 RVA: 0x0003D8B2 File Offset: 0x0003BAB2
		[FreeFunction("RayTracingAccelerationStructure_Bindings::Create")]
		private static IntPtr Create(RayTracingAccelerationStructure.RASSettings desc)
		{
			return RayTracingAccelerationStructure.Create_Injected(ref desc);
		}

		// Token: 0x060024C2 RID: 9410
		[FreeFunction("RayTracingAccelerationStructure_Bindings::Destroy")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void Destroy(RayTracingAccelerationStructure accelStruct);

		// Token: 0x060024C3 RID: 9411 RVA: 0x0003D8BB File Offset: 0x0003BABB
		public void Release()
		{
			this.Dispose();
		}

		// Token: 0x060024C4 RID: 9412 RVA: 0x0003D8C5 File Offset: 0x0003BAC5
		public void Build()
		{
			this.Build(Vector3.zero);
		}

		// Token: 0x060024C5 RID: 9413 RVA: 0x0003D8C5 File Offset: 0x0003BAC5
		[Obsolete("Method Update has been deprecated. Use Build instead (UnityUpgradable) -> Build()", true)]
		public void Update()
		{
			this.Build(Vector3.zero);
		}

		// Token: 0x060024C6 RID: 9414 RVA: 0x0003D8D4 File Offset: 0x0003BAD4
		[FreeFunction(Name = "RayTracingAccelerationStructure_Bindings::Build", HasExplicitThis = true)]
		public void Build(Vector3 relativeOrigin)
		{
			this.Build_Injected(ref relativeOrigin);
		}

		// Token: 0x060024C7 RID: 9415 RVA: 0x0003D8DE File Offset: 0x0003BADE
		[FreeFunction(Name = "RayTracingAccelerationStructure_Bindings::Update", HasExplicitThis = true)]
		[Obsolete("Method Update has been deprecated. Use Build instead (UnityUpgradable) -> Build(*)", true)]
		public void Update(Vector3 relativeOrigin)
		{
			this.Update_Injected(ref relativeOrigin);
		}

		// Token: 0x060024C8 RID: 9416
		[FreeFunction(Name = "RayTracingAccelerationStructure_Bindings::AddInstance", HasExplicitThis = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern void AddInstance([NotNull("ArgumentNullException")] Renderer targetRenderer, bool[] subMeshMask = null, bool[] subMeshTransparencyFlags = null, bool enableTriangleCulling = true, bool frontTriangleCounterClockwise = false, uint mask = 255U);

		// Token: 0x060024C9 RID: 9417 RVA: 0x0003D8E8 File Offset: 0x0003BAE8
		public void AddInstance(GraphicsBuffer aabbBuffer, uint numElements, Material material, bool isCutOff, bool enableTriangleCulling = true, bool frontTriangleCounterClockwise = false, uint mask = 255U, bool reuseBounds = false)
		{
			this.AddInstance_Procedural(aabbBuffer, numElements, material, Matrix4x4.identity, isCutOff, enableTriangleCulling, frontTriangleCounterClockwise, mask, reuseBounds);
		}

		// Token: 0x060024CA RID: 9418 RVA: 0x0003D910 File Offset: 0x0003BB10
		public void AddInstance(GraphicsBuffer aabbBuffer, uint numElements, Material material, Matrix4x4 instanceTransform, bool isCutOff, bool enableTriangleCulling = true, bool frontTriangleCounterClockwise = false, uint mask = 255U, bool reuseBounds = false)
		{
			this.AddInstance_Procedural(aabbBuffer, numElements, material, instanceTransform, isCutOff, enableTriangleCulling, frontTriangleCounterClockwise, mask, reuseBounds);
		}

		// Token: 0x060024CB RID: 9419 RVA: 0x0003D934 File Offset: 0x0003BB34
		[FreeFunction(Name = "RayTracingAccelerationStructure_Bindings::AddInstance", HasExplicitThis = true)]
		private void AddInstance_Procedural([NotNull("ArgumentNullException")] GraphicsBuffer aabbBuffer, uint numElements, [NotNull("ArgumentNullException")] Material material, Matrix4x4 instanceTransform, bool isCutOff, bool enableTriangleCulling = true, bool frontTriangleCounterClockwise = false, uint mask = 255U, bool reuseBounds = false)
		{
			this.AddInstance_Procedural_Injected(aabbBuffer, numElements, material, ref instanceTransform, isCutOff, enableTriangleCulling, frontTriangleCounterClockwise, mask, reuseBounds);
		}

		// Token: 0x060024CC RID: 9420
		[FreeFunction(Name = "RayTracingAccelerationStructure_Bindings::UpdateInstanceTransform", HasExplicitThis = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern void UpdateInstanceTransform([NotNull("ArgumentNullException")] Renderer renderer);

		// Token: 0x060024CD RID: 9421
		[FreeFunction(Name = "RayTracingAccelerationStructure_Bindings::GetSize", HasExplicitThis = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern ulong GetSize();

		// Token: 0x060024CE RID: 9422
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern IntPtr Create_Injected(ref RayTracingAccelerationStructure.RASSettings desc);

		// Token: 0x060024CF RID: 9423
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void Build_Injected(ref Vector3 relativeOrigin);

		// Token: 0x060024D0 RID: 9424
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void Update_Injected(ref Vector3 relativeOrigin);

		// Token: 0x060024D1 RID: 9425
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void AddInstance_Procedural_Injected(GraphicsBuffer aabbBuffer, uint numElements, Material material, ref Matrix4x4 instanceTransform, bool isCutOff, bool enableTriangleCulling = true, bool frontTriangleCounterClockwise = false, uint mask = 255U, bool reuseBounds = false);

		// Token: 0x04000E50 RID: 3664
		internal IntPtr m_Ptr;

		// Token: 0x02000437 RID: 1079
		[Flags]
		public enum RayTracingModeMask
		{
			// Token: 0x04000E52 RID: 3666
			Nothing = 0,
			// Token: 0x04000E53 RID: 3667
			Static = 2,
			// Token: 0x04000E54 RID: 3668
			DynamicTransform = 4,
			// Token: 0x04000E55 RID: 3669
			DynamicGeometry = 8,
			// Token: 0x04000E56 RID: 3670
			Everything = 14
		}

		// Token: 0x02000438 RID: 1080
		public enum ManagementMode
		{
			// Token: 0x04000E58 RID: 3672
			Manual,
			// Token: 0x04000E59 RID: 3673
			Automatic
		}

		// Token: 0x02000439 RID: 1081
		public struct RASSettings
		{
			// Token: 0x060024D2 RID: 9426 RVA: 0x0003D956 File Offset: 0x0003BB56
			public RASSettings(RayTracingAccelerationStructure.ManagementMode sceneManagementMode, RayTracingAccelerationStructure.RayTracingModeMask rayTracingModeMask, int layerMask)
			{
				this.managementMode = sceneManagementMode;
				this.rayTracingModeMask = rayTracingModeMask;
				this.layerMask = layerMask;
			}

			// Token: 0x04000E5A RID: 3674
			public RayTracingAccelerationStructure.ManagementMode managementMode;

			// Token: 0x04000E5B RID: 3675
			public RayTracingAccelerationStructure.RayTracingModeMask rayTracingModeMask;

			// Token: 0x04000E5C RID: 3676
			public int layerMask;
		}
	}
}
