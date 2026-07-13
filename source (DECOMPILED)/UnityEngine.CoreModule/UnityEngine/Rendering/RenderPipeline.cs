using System;
using System.Collections.Generic;

namespace UnityEngine.Rendering
{
	// Token: 0x020003C9 RID: 969
	public abstract class RenderPipeline
	{
		// Token: 0x06002090 RID: 8336
		protected abstract void Render(ScriptableRenderContext context, Camera[] cameras);

		// Token: 0x06002091 RID: 8337 RVA: 0x00004097 File Offset: 0x00002297
		protected virtual void ProcessRenderRequests(ScriptableRenderContext context, Camera camera, List<Camera.RenderRequest> renderRequests)
		{
		}

		// Token: 0x06002092 RID: 8338 RVA: 0x00036DC9 File Offset: 0x00034FC9
		protected static void BeginFrameRendering(ScriptableRenderContext context, Camera[] cameras)
		{
			RenderPipelineManager.BeginFrameRendering(context, cameras);
		}

		// Token: 0x06002093 RID: 8339 RVA: 0x00036DD4 File Offset: 0x00034FD4
		protected static void BeginCameraRendering(ScriptableRenderContext context, Camera camera)
		{
			RenderPipelineManager.BeginCameraRendering(context, camera);
		}

		// Token: 0x06002094 RID: 8340 RVA: 0x00036DDF File Offset: 0x00034FDF
		protected static void EndFrameRendering(ScriptableRenderContext context, Camera[] cameras)
		{
			RenderPipelineManager.EndFrameRendering(context, cameras);
		}

		// Token: 0x06002095 RID: 8341 RVA: 0x00036DEA File Offset: 0x00034FEA
		protected static void EndCameraRendering(ScriptableRenderContext context, Camera camera)
		{
			RenderPipelineManager.EndCameraRendering(context, camera);
		}

		// Token: 0x06002096 RID: 8342 RVA: 0x00036DF8 File Offset: 0x00034FF8
		internal void InternalRender(ScriptableRenderContext context, Camera[] cameras)
		{
			bool disposed = this.disposed;
			if (disposed)
			{
				throw new ObjectDisposedException(string.Format("{0} has been disposed. Do not call Render on disposed a RenderPipeline.", this));
			}
			this.Render(context, cameras);
		}

		// Token: 0x06002097 RID: 8343 RVA: 0x00036E2C File Offset: 0x0003502C
		internal void InternalRenderWithRequests(ScriptableRenderContext context, Camera[] cameras, List<Camera.RenderRequest> renderRequests)
		{
			bool disposed = this.disposed;
			if (disposed)
			{
				throw new ObjectDisposedException(string.Format("{0} has been disposed. Do not call Render on disposed a RenderPipeline.", this));
			}
			this.ProcessRenderRequests(context, (cameras == null || cameras.Length == 0) ? null : cameras[0], renderRequests);
		}

		// Token: 0x17000618 RID: 1560
		// (get) Token: 0x06002098 RID: 8344 RVA: 0x00036E6B File Offset: 0x0003506B
		// (set) Token: 0x06002099 RID: 8345 RVA: 0x00036E73 File Offset: 0x00035073
		public bool disposed { get; private set; }

		// Token: 0x0600209A RID: 8346 RVA: 0x00036E7C File Offset: 0x0003507C
		internal void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
			this.disposed = true;
		}

		// Token: 0x0600209B RID: 8347 RVA: 0x00004097 File Offset: 0x00002297
		protected virtual void Dispose(bool disposing)
		{
		}
	}
}
