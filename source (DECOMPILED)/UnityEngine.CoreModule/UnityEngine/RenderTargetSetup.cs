using System;
using UnityEngine.Rendering;

namespace UnityEngine
{
	// Token: 0x02000121 RID: 289
	public struct RenderTargetSetup
	{
		// Token: 0x06000936 RID: 2358 RVA: 0x0000DF50 File Offset: 0x0000C150
		public RenderTargetSetup(RenderBuffer[] color, RenderBuffer depth, int mip, CubemapFace face, RenderBufferLoadAction[] colorLoad, RenderBufferStoreAction[] colorStore, RenderBufferLoadAction depthLoad, RenderBufferStoreAction depthStore)
		{
			this.color = color;
			this.depth = depth;
			this.mipLevel = mip;
			this.cubemapFace = face;
			this.depthSlice = 0;
			this.colorLoad = colorLoad;
			this.colorStore = colorStore;
			this.depthLoad = depthLoad;
			this.depthStore = depthStore;
		}

		// Token: 0x06000937 RID: 2359 RVA: 0x0000DFA4 File Offset: 0x0000C1A4
		internal static RenderBufferLoadAction[] LoadActions(RenderBuffer[] buf)
		{
			RenderBufferLoadAction[] array = new RenderBufferLoadAction[buf.Length];
			for (int i = 0; i < buf.Length; i++)
			{
				array[i] = buf[i].loadAction;
				buf[i].loadAction = RenderBufferLoadAction.Load;
			}
			return array;
		}

		// Token: 0x06000938 RID: 2360 RVA: 0x0000DFF4 File Offset: 0x0000C1F4
		internal static RenderBufferStoreAction[] StoreActions(RenderBuffer[] buf)
		{
			RenderBufferStoreAction[] array = new RenderBufferStoreAction[buf.Length];
			for (int i = 0; i < buf.Length; i++)
			{
				array[i] = buf[i].storeAction;
				buf[i].storeAction = RenderBufferStoreAction.Store;
			}
			return array;
		}

		// Token: 0x06000939 RID: 2361 RVA: 0x0000E041 File Offset: 0x0000C241
		public RenderTargetSetup(RenderBuffer color, RenderBuffer depth)
		{
			this = new RenderTargetSetup(new RenderBuffer[] { color }, depth);
		}

		// Token: 0x0600093A RID: 2362 RVA: 0x0000E05A File Offset: 0x0000C25A
		public RenderTargetSetup(RenderBuffer color, RenderBuffer depth, int mipLevel)
		{
			this = new RenderTargetSetup(new RenderBuffer[] { color }, depth, mipLevel);
		}

		// Token: 0x0600093B RID: 2363 RVA: 0x0000E074 File Offset: 0x0000C274
		public RenderTargetSetup(RenderBuffer color, RenderBuffer depth, int mipLevel, CubemapFace face)
		{
			this = new RenderTargetSetup(new RenderBuffer[] { color }, depth, mipLevel, face);
		}

		// Token: 0x0600093C RID: 2364 RVA: 0x0000E090 File Offset: 0x0000C290
		public RenderTargetSetup(RenderBuffer color, RenderBuffer depth, int mipLevel, CubemapFace face, int depthSlice)
		{
			this = new RenderTargetSetup(new RenderBuffer[] { color }, depth, mipLevel, face);
			this.depthSlice = depthSlice;
		}

		// Token: 0x0600093D RID: 2365 RVA: 0x0000E0B4 File Offset: 0x0000C2B4
		public RenderTargetSetup(RenderBuffer[] color, RenderBuffer depth)
		{
			this = new RenderTargetSetup(color, depth, 0, CubemapFace.Unknown);
		}

		// Token: 0x0600093E RID: 2366 RVA: 0x0000E0C2 File Offset: 0x0000C2C2
		public RenderTargetSetup(RenderBuffer[] color, RenderBuffer depth, int mipLevel)
		{
			this = new RenderTargetSetup(color, depth, mipLevel, CubemapFace.Unknown);
		}

		// Token: 0x0600093F RID: 2367 RVA: 0x0000E0D0 File Offset: 0x0000C2D0
		public RenderTargetSetup(RenderBuffer[] color, RenderBuffer depth, int mip, CubemapFace face)
		{
			this = new RenderTargetSetup(color, depth, mip, face, RenderTargetSetup.LoadActions(color), RenderTargetSetup.StoreActions(color), depth.loadAction, depth.storeAction);
		}

		// Token: 0x04000385 RID: 901
		public RenderBuffer[] color;

		// Token: 0x04000386 RID: 902
		public RenderBuffer depth;

		// Token: 0x04000387 RID: 903
		public int mipLevel;

		// Token: 0x04000388 RID: 904
		public CubemapFace cubemapFace;

		// Token: 0x04000389 RID: 905
		public int depthSlice;

		// Token: 0x0400038A RID: 906
		public RenderBufferLoadAction[] colorLoad;

		// Token: 0x0400038B RID: 907
		public RenderBufferStoreAction[] colorStore;

		// Token: 0x0400038C RID: 908
		public RenderBufferLoadAction depthLoad;

		// Token: 0x0400038D RID: 909
		public RenderBufferStoreAction depthStore;
	}
}
