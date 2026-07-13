using System;

namespace UnityEngine.Rendering
{
	// Token: 0x0200038A RID: 906
	public struct RenderTargetBinding
	{
		// Token: 0x170005B1 RID: 1457
		// (get) Token: 0x06001D68 RID: 7528 RVA: 0x0002FF54 File Offset: 0x0002E154
		// (set) Token: 0x06001D69 RID: 7529 RVA: 0x0002FF6C File Offset: 0x0002E16C
		public RenderTargetIdentifier[] colorRenderTargets
		{
			get
			{
				return this.m_ColorRenderTargets;
			}
			set
			{
				this.m_ColorRenderTargets = value;
			}
		}

		// Token: 0x170005B2 RID: 1458
		// (get) Token: 0x06001D6A RID: 7530 RVA: 0x0002FF78 File Offset: 0x0002E178
		// (set) Token: 0x06001D6B RID: 7531 RVA: 0x0002FF90 File Offset: 0x0002E190
		public RenderTargetIdentifier depthRenderTarget
		{
			get
			{
				return this.m_DepthRenderTarget;
			}
			set
			{
				this.m_DepthRenderTarget = value;
			}
		}

		// Token: 0x170005B3 RID: 1459
		// (get) Token: 0x06001D6C RID: 7532 RVA: 0x0002FF9C File Offset: 0x0002E19C
		// (set) Token: 0x06001D6D RID: 7533 RVA: 0x0002FFB4 File Offset: 0x0002E1B4
		public RenderBufferLoadAction[] colorLoadActions
		{
			get
			{
				return this.m_ColorLoadActions;
			}
			set
			{
				this.m_ColorLoadActions = value;
			}
		}

		// Token: 0x170005B4 RID: 1460
		// (get) Token: 0x06001D6E RID: 7534 RVA: 0x0002FFC0 File Offset: 0x0002E1C0
		// (set) Token: 0x06001D6F RID: 7535 RVA: 0x0002FFD8 File Offset: 0x0002E1D8
		public RenderBufferStoreAction[] colorStoreActions
		{
			get
			{
				return this.m_ColorStoreActions;
			}
			set
			{
				this.m_ColorStoreActions = value;
			}
		}

		// Token: 0x170005B5 RID: 1461
		// (get) Token: 0x06001D70 RID: 7536 RVA: 0x0002FFE4 File Offset: 0x0002E1E4
		// (set) Token: 0x06001D71 RID: 7537 RVA: 0x0002FFFC File Offset: 0x0002E1FC
		public RenderBufferLoadAction depthLoadAction
		{
			get
			{
				return this.m_DepthLoadAction;
			}
			set
			{
				this.m_DepthLoadAction = value;
			}
		}

		// Token: 0x170005B6 RID: 1462
		// (get) Token: 0x06001D72 RID: 7538 RVA: 0x00030008 File Offset: 0x0002E208
		// (set) Token: 0x06001D73 RID: 7539 RVA: 0x00030020 File Offset: 0x0002E220
		public RenderBufferStoreAction depthStoreAction
		{
			get
			{
				return this.m_DepthStoreAction;
			}
			set
			{
				this.m_DepthStoreAction = value;
			}
		}

		// Token: 0x170005B7 RID: 1463
		// (get) Token: 0x06001D74 RID: 7540 RVA: 0x0003002C File Offset: 0x0002E22C
		// (set) Token: 0x06001D75 RID: 7541 RVA: 0x00030044 File Offset: 0x0002E244
		public RenderTargetFlags flags
		{
			get
			{
				return this.m_Flags;
			}
			set
			{
				this.m_Flags = value;
			}
		}

		// Token: 0x06001D76 RID: 7542 RVA: 0x0003004E File Offset: 0x0002E24E
		public RenderTargetBinding(RenderTargetIdentifier[] colorRenderTargets, RenderBufferLoadAction[] colorLoadActions, RenderBufferStoreAction[] colorStoreActions, RenderTargetIdentifier depthRenderTarget, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction)
		{
			this.m_ColorRenderTargets = colorRenderTargets;
			this.m_DepthRenderTarget = depthRenderTarget;
			this.m_ColorLoadActions = colorLoadActions;
			this.m_ColorStoreActions = colorStoreActions;
			this.m_DepthLoadAction = depthLoadAction;
			this.m_DepthStoreAction = depthStoreAction;
			this.m_Flags = RenderTargetFlags.None;
		}

		// Token: 0x06001D77 RID: 7543 RVA: 0x00030085 File Offset: 0x0002E285
		public RenderTargetBinding(RenderTargetIdentifier colorRenderTarget, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderTargetIdentifier depthRenderTarget, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction)
		{
			this = new RenderTargetBinding(new RenderTargetIdentifier[] { colorRenderTarget }, new RenderBufferLoadAction[] { colorLoadAction }, new RenderBufferStoreAction[] { colorStoreAction }, depthRenderTarget, depthLoadAction, depthStoreAction);
		}

		// Token: 0x06001D78 RID: 7544 RVA: 0x000300B8 File Offset: 0x0002E2B8
		public RenderTargetBinding(RenderTargetSetup setup)
		{
			this.m_ColorRenderTargets = new RenderTargetIdentifier[setup.color.Length];
			for (int i = 0; i < this.m_ColorRenderTargets.Length; i++)
			{
				this.m_ColorRenderTargets[i] = new RenderTargetIdentifier(setup.color[i], setup.mipLevel, setup.cubemapFace, setup.depthSlice);
			}
			this.m_DepthRenderTarget = setup.depth;
			this.m_ColorLoadActions = (RenderBufferLoadAction[])setup.colorLoad.Clone();
			this.m_ColorStoreActions = (RenderBufferStoreAction[])setup.colorStore.Clone();
			this.m_DepthLoadAction = setup.depthLoad;
			this.m_DepthStoreAction = setup.depthStore;
			this.m_Flags = RenderTargetFlags.None;
		}

		// Token: 0x04000AA4 RID: 2724
		private RenderTargetIdentifier[] m_ColorRenderTargets;

		// Token: 0x04000AA5 RID: 2725
		private RenderTargetIdentifier m_DepthRenderTarget;

		// Token: 0x04000AA6 RID: 2726
		private RenderBufferLoadAction[] m_ColorLoadActions;

		// Token: 0x04000AA7 RID: 2727
		private RenderBufferStoreAction[] m_ColorStoreActions;

		// Token: 0x04000AA8 RID: 2728
		private RenderBufferLoadAction m_DepthLoadAction;

		// Token: 0x04000AA9 RID: 2729
		private RenderBufferStoreAction m_DepthStoreAction;

		// Token: 0x04000AAA RID: 2730
		private RenderTargetFlags m_Flags;
	}
}
