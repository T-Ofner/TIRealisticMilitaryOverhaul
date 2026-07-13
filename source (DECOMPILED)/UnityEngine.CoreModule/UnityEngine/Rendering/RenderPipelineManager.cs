using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine.Scripting;

namespace UnityEngine.Rendering
{
	// Token: 0x020003CB RID: 971
	public static class RenderPipelineManager
	{
		// Token: 0x1700062B RID: 1579
		// (get) Token: 0x060020B4 RID: 8372 RVA: 0x00036F5E File Offset: 0x0003515E
		// (set) Token: 0x060020B5 RID: 8373 RVA: 0x00036F65 File Offset: 0x00035165
		public static RenderPipeline currentPipeline { get; private set; }

		// Token: 0x1400002A RID: 42
		// (add) Token: 0x060020B6 RID: 8374 RVA: 0x00036F70 File Offset: 0x00035170
		// (remove) Token: 0x060020B7 RID: 8375 RVA: 0x00036FA4 File Offset: 0x000351A4
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public static event Action<ScriptableRenderContext, Camera[]> beginFrameRendering;

		// Token: 0x1400002B RID: 43
		// (add) Token: 0x060020B8 RID: 8376 RVA: 0x00036FD8 File Offset: 0x000351D8
		// (remove) Token: 0x060020B9 RID: 8377 RVA: 0x0003700C File Offset: 0x0003520C
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public static event Action<ScriptableRenderContext, Camera> beginCameraRendering;

		// Token: 0x1400002C RID: 44
		// (add) Token: 0x060020BA RID: 8378 RVA: 0x00037040 File Offset: 0x00035240
		// (remove) Token: 0x060020BB RID: 8379 RVA: 0x00037074 File Offset: 0x00035274
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public static event Action<ScriptableRenderContext, Camera[]> endFrameRendering;

		// Token: 0x1400002D RID: 45
		// (add) Token: 0x060020BC RID: 8380 RVA: 0x000370A8 File Offset: 0x000352A8
		// (remove) Token: 0x060020BD RID: 8381 RVA: 0x000370DC File Offset: 0x000352DC
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public static event Action<ScriptableRenderContext, Camera> endCameraRendering;

		// Token: 0x060020BE RID: 8382 RVA: 0x0003710F File Offset: 0x0003530F
		internal static void BeginFrameRendering(ScriptableRenderContext context, Camera[] cameras)
		{
			Action<ScriptableRenderContext, Camera[]> action = RenderPipelineManager.beginFrameRendering;
			if (action != null)
			{
				action(context, cameras);
			}
		}

		// Token: 0x060020BF RID: 8383 RVA: 0x00037125 File Offset: 0x00035325
		internal static void BeginCameraRendering(ScriptableRenderContext context, Camera camera)
		{
			Action<ScriptableRenderContext, Camera> action = RenderPipelineManager.beginCameraRendering;
			if (action != null)
			{
				action(context, camera);
			}
		}

		// Token: 0x060020C0 RID: 8384 RVA: 0x0003713B File Offset: 0x0003533B
		internal static void EndFrameRendering(ScriptableRenderContext context, Camera[] cameras)
		{
			Action<ScriptableRenderContext, Camera[]> action = RenderPipelineManager.endFrameRendering;
			if (action != null)
			{
				action(context, cameras);
			}
		}

		// Token: 0x060020C1 RID: 8385 RVA: 0x00037151 File Offset: 0x00035351
		internal static void EndCameraRendering(ScriptableRenderContext context, Camera camera)
		{
			Action<ScriptableRenderContext, Camera> action = RenderPipelineManager.endCameraRendering;
			if (action != null)
			{
				action(context, camera);
			}
		}

		// Token: 0x060020C2 RID: 8386 RVA: 0x00037168 File Offset: 0x00035368
		[RequiredByNativeCode]
		internal static void CleanupRenderPipeline()
		{
			bool flag = RenderPipelineManager.currentPipeline != null && !RenderPipelineManager.currentPipeline.disposed;
			if (flag)
			{
				RenderPipelineManager.currentPipeline.Dispose();
				RenderPipelineManager.s_CurrentPipelineAsset = null;
				RenderPipelineManager.currentPipeline = null;
				SupportedRenderingFeatures.active = new SupportedRenderingFeatures();
			}
		}

		// Token: 0x060020C3 RID: 8387 RVA: 0x000371B8 File Offset: 0x000353B8
		private static void GetCameras(ScriptableRenderContext context)
		{
			int numberOfCameras = context.GetNumberOfCameras();
			bool flag = numberOfCameras != RenderPipelineManager.s_CameraCapacity;
			if (flag)
			{
				Array.Resize<Camera>(ref RenderPipelineManager.s_Cameras, numberOfCameras);
				RenderPipelineManager.s_CameraCapacity = numberOfCameras;
			}
			for (int i = 0; i < numberOfCameras; i++)
			{
				RenderPipelineManager.s_Cameras[i] = context.GetCamera(i);
			}
		}

		// Token: 0x060020C4 RID: 8388 RVA: 0x00037214 File Offset: 0x00035414
		[RequiredByNativeCode]
		private static void DoRenderLoop_Internal(RenderPipelineAsset pipe, IntPtr loopPtr, List<Camera.RenderRequest> renderRequests)
		{
			RenderPipelineManager.PrepareRenderPipeline(pipe);
			bool flag = RenderPipelineManager.currentPipeline == null;
			if (!flag)
			{
				ScriptableRenderContext scriptableRenderContext = new ScriptableRenderContext(loopPtr);
				Array.Clear(RenderPipelineManager.s_Cameras, 0, RenderPipelineManager.s_Cameras.Length);
				RenderPipelineManager.GetCameras(scriptableRenderContext);
				bool flag2 = renderRequests == null;
				if (flag2)
				{
					RenderPipelineManager.currentPipeline.InternalRender(scriptableRenderContext, RenderPipelineManager.s_Cameras);
				}
				else
				{
					RenderPipelineManager.currentPipeline.InternalRenderWithRequests(scriptableRenderContext, RenderPipelineManager.s_Cameras, renderRequests);
				}
				Array.Clear(RenderPipelineManager.s_Cameras, 0, RenderPipelineManager.s_Cameras.Length);
			}
		}

		// Token: 0x060020C5 RID: 8389 RVA: 0x0003729C File Offset: 0x0003549C
		internal static void PrepareRenderPipeline(RenderPipelineAsset pipelineAsset)
		{
			bool flag = RenderPipelineManager.s_CurrentPipelineAsset != pipelineAsset;
			if (flag)
			{
				RenderPipelineManager.CleanupRenderPipeline();
				RenderPipelineManager.s_CurrentPipelineAsset = pipelineAsset;
			}
			bool flag2 = RenderPipelineManager.s_CurrentPipelineAsset != null && (RenderPipelineManager.currentPipeline == null || RenderPipelineManager.currentPipeline.disposed);
			if (flag2)
			{
				RenderPipelineManager.currentPipeline = RenderPipelineManager.s_CurrentPipelineAsset.InternalCreatePipeline();
			}
		}

		// Token: 0x04000C1E RID: 3102
		internal static RenderPipelineAsset s_CurrentPipelineAsset;

		// Token: 0x04000C1F RID: 3103
		private static Camera[] s_Cameras = new Camera[0];

		// Token: 0x04000C20 RID: 3104
		private static int s_CameraCapacity = 0;
	}
}
