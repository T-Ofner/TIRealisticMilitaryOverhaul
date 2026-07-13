using System;
using System.Runtime.CompilerServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.Rendering
{
	// Token: 0x02000360 RID: 864
	[UsedByNativeCode]
	[NativeHeader("Runtime/Graphics/AsyncGPUReadbackManaged.h")]
	[NativeHeader("Runtime/Graphics/Texture.h")]
	[NativeHeader("Runtime/Shaders/ComputeShader.h")]
	public struct AsyncGPUReadbackRequest
	{
		// Token: 0x06001CE0 RID: 7392 RVA: 0x0002EDD7 File Offset: 0x0002CFD7
		public void Update()
		{
			AsyncGPUReadbackRequest.Update_Injected(ref this);
		}

		// Token: 0x06001CE1 RID: 7393 RVA: 0x0002EDDF File Offset: 0x0002CFDF
		public void WaitForCompletion()
		{
			AsyncGPUReadbackRequest.WaitForCompletion_Injected(ref this);
		}

		// Token: 0x06001CE2 RID: 7394 RVA: 0x0002EDE8 File Offset: 0x0002CFE8
		public unsafe NativeArray<T> GetData<T>(int layer = 0) where T : struct
		{
			bool flag = !this.done || this.hasError;
			if (flag)
			{
				throw new InvalidOperationException("Cannot access the data as it is not available");
			}
			bool flag2 = layer < 0 || layer >= this.layerCount;
			if (flag2)
			{
				throw new ArgumentException(string.Format("Layer index is out of range {0} / {1}", layer, this.layerCount));
			}
			int num = UnsafeUtility.SizeOf<T>();
			return NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<T>((void*)this.GetDataRaw(layer), this.layerDataSize / num, Allocator.None);
		}

		// Token: 0x1700059E RID: 1438
		// (get) Token: 0x06001CE3 RID: 7395 RVA: 0x0002EE78 File Offset: 0x0002D078
		public bool done
		{
			get
			{
				return this.IsDone();
			}
		}

		// Token: 0x1700059F RID: 1439
		// (get) Token: 0x06001CE4 RID: 7396 RVA: 0x0002EE90 File Offset: 0x0002D090
		public bool hasError
		{
			get
			{
				return this.HasError();
			}
		}

		// Token: 0x170005A0 RID: 1440
		// (get) Token: 0x06001CE5 RID: 7397 RVA: 0x0002EEA8 File Offset: 0x0002D0A8
		public int layerCount
		{
			get
			{
				return this.GetLayerCount();
			}
		}

		// Token: 0x170005A1 RID: 1441
		// (get) Token: 0x06001CE6 RID: 7398 RVA: 0x0002EEC0 File Offset: 0x0002D0C0
		public int layerDataSize
		{
			get
			{
				return this.GetLayerDataSize();
			}
		}

		// Token: 0x170005A2 RID: 1442
		// (get) Token: 0x06001CE7 RID: 7399 RVA: 0x0002EED8 File Offset: 0x0002D0D8
		public int width
		{
			get
			{
				return this.GetWidth();
			}
		}

		// Token: 0x170005A3 RID: 1443
		// (get) Token: 0x06001CE8 RID: 7400 RVA: 0x0002EEF0 File Offset: 0x0002D0F0
		public int height
		{
			get
			{
				return this.GetHeight();
			}
		}

		// Token: 0x170005A4 RID: 1444
		// (get) Token: 0x06001CE9 RID: 7401 RVA: 0x0002EF08 File Offset: 0x0002D108
		public int depth
		{
			get
			{
				return this.GetDepth();
			}
		}

		// Token: 0x06001CEA RID: 7402 RVA: 0x0002EF20 File Offset: 0x0002D120
		private bool IsDone()
		{
			return AsyncGPUReadbackRequest.IsDone_Injected(ref this);
		}

		// Token: 0x06001CEB RID: 7403 RVA: 0x0002EF28 File Offset: 0x0002D128
		private bool HasError()
		{
			return AsyncGPUReadbackRequest.HasError_Injected(ref this);
		}

		// Token: 0x06001CEC RID: 7404 RVA: 0x0002EF30 File Offset: 0x0002D130
		private int GetLayerCount()
		{
			return AsyncGPUReadbackRequest.GetLayerCount_Injected(ref this);
		}

		// Token: 0x06001CED RID: 7405 RVA: 0x0002EF38 File Offset: 0x0002D138
		private int GetLayerDataSize()
		{
			return AsyncGPUReadbackRequest.GetLayerDataSize_Injected(ref this);
		}

		// Token: 0x06001CEE RID: 7406 RVA: 0x0002EF40 File Offset: 0x0002D140
		private int GetWidth()
		{
			return AsyncGPUReadbackRequest.GetWidth_Injected(ref this);
		}

		// Token: 0x06001CEF RID: 7407 RVA: 0x0002EF48 File Offset: 0x0002D148
		private int GetHeight()
		{
			return AsyncGPUReadbackRequest.GetHeight_Injected(ref this);
		}

		// Token: 0x06001CF0 RID: 7408 RVA: 0x0002EF50 File Offset: 0x0002D150
		private int GetDepth()
		{
			return AsyncGPUReadbackRequest.GetDepth_Injected(ref this);
		}

		// Token: 0x06001CF1 RID: 7409 RVA: 0x0002EF58 File Offset: 0x0002D158
		internal void SetScriptingCallback(Action<AsyncGPUReadbackRequest> callback)
		{
			AsyncGPUReadbackRequest.SetScriptingCallback_Injected(ref this, callback);
		}

		// Token: 0x06001CF2 RID: 7410 RVA: 0x0002EF61 File Offset: 0x0002D161
		private IntPtr GetDataRaw(int layer)
		{
			return AsyncGPUReadbackRequest.GetDataRaw_Injected(ref this, layer);
		}

		// Token: 0x06001CF3 RID: 7411
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void Update_Injected(ref AsyncGPUReadbackRequest _unity_self);

		// Token: 0x06001CF4 RID: 7412
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void WaitForCompletion_Injected(ref AsyncGPUReadbackRequest _unity_self);

		// Token: 0x06001CF5 RID: 7413
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern bool IsDone_Injected(ref AsyncGPUReadbackRequest _unity_self);

		// Token: 0x06001CF6 RID: 7414
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern bool HasError_Injected(ref AsyncGPUReadbackRequest _unity_self);

		// Token: 0x06001CF7 RID: 7415
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern int GetLayerCount_Injected(ref AsyncGPUReadbackRequest _unity_self);

		// Token: 0x06001CF8 RID: 7416
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern int GetLayerDataSize_Injected(ref AsyncGPUReadbackRequest _unity_self);

		// Token: 0x06001CF9 RID: 7417
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern int GetWidth_Injected(ref AsyncGPUReadbackRequest _unity_self);

		// Token: 0x06001CFA RID: 7418
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern int GetHeight_Injected(ref AsyncGPUReadbackRequest _unity_self);

		// Token: 0x06001CFB RID: 7419
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern int GetDepth_Injected(ref AsyncGPUReadbackRequest _unity_self);

		// Token: 0x06001CFC RID: 7420
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void SetScriptingCallback_Injected(ref AsyncGPUReadbackRequest _unity_self, Action<AsyncGPUReadbackRequest> callback);

		// Token: 0x06001CFD RID: 7421
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern IntPtr GetDataRaw_Injected(ref AsyncGPUReadbackRequest _unity_self, int layer);

		// Token: 0x04000957 RID: 2391
		internal IntPtr m_Ptr;

		// Token: 0x04000958 RID: 2392
		internal int m_Version;
	}
}
