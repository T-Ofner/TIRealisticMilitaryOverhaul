using System;
using UnityEngine.Experimental.Rendering;

namespace UnityEngine.Rendering
{
	// Token: 0x020003B2 RID: 946
	public struct AttachmentDescriptor : IEquatable<AttachmentDescriptor>
	{
		// Token: 0x170005D2 RID: 1490
		// (get) Token: 0x06001FA5 RID: 8101 RVA: 0x00034304 File Offset: 0x00032504
		// (set) Token: 0x06001FA6 RID: 8102 RVA: 0x0003431C File Offset: 0x0003251C
		public RenderBufferLoadAction loadAction
		{
			get
			{
				return this.m_LoadAction;
			}
			set
			{
				this.m_LoadAction = value;
			}
		}

		// Token: 0x170005D3 RID: 1491
		// (get) Token: 0x06001FA7 RID: 8103 RVA: 0x00034328 File Offset: 0x00032528
		// (set) Token: 0x06001FA8 RID: 8104 RVA: 0x00034340 File Offset: 0x00032540
		public RenderBufferStoreAction storeAction
		{
			get
			{
				return this.m_StoreAction;
			}
			set
			{
				this.m_StoreAction = value;
			}
		}

		// Token: 0x170005D4 RID: 1492
		// (get) Token: 0x06001FA9 RID: 8105 RVA: 0x0003434C File Offset: 0x0003254C
		// (set) Token: 0x06001FAA RID: 8106 RVA: 0x00034364 File Offset: 0x00032564
		public GraphicsFormat graphicsFormat
		{
			get
			{
				return this.m_Format;
			}
			set
			{
				this.m_Format = value;
			}
		}

		// Token: 0x170005D5 RID: 1493
		// (get) Token: 0x06001FAB RID: 8107 RVA: 0x00034370 File Offset: 0x00032570
		// (set) Token: 0x06001FAC RID: 8108 RVA: 0x0003438D File Offset: 0x0003258D
		public RenderTextureFormat format
		{
			get
			{
				return GraphicsFormatUtility.GetRenderTextureFormat(this.m_Format);
			}
			set
			{
				this.m_Format = GraphicsFormatUtility.GetGraphicsFormat(value, RenderTextureReadWrite.Default);
			}
		}

		// Token: 0x170005D6 RID: 1494
		// (get) Token: 0x06001FAD RID: 8109 RVA: 0x000343A0 File Offset: 0x000325A0
		// (set) Token: 0x06001FAE RID: 8110 RVA: 0x000343B8 File Offset: 0x000325B8
		public RenderTargetIdentifier loadStoreTarget
		{
			get
			{
				return this.m_LoadStoreTarget;
			}
			set
			{
				this.m_LoadStoreTarget = value;
			}
		}

		// Token: 0x170005D7 RID: 1495
		// (get) Token: 0x06001FAF RID: 8111 RVA: 0x000343C4 File Offset: 0x000325C4
		// (set) Token: 0x06001FB0 RID: 8112 RVA: 0x000343DC File Offset: 0x000325DC
		public RenderTargetIdentifier resolveTarget
		{
			get
			{
				return this.m_ResolveTarget;
			}
			set
			{
				this.m_ResolveTarget = value;
			}
		}

		// Token: 0x170005D8 RID: 1496
		// (get) Token: 0x06001FB1 RID: 8113 RVA: 0x000343E8 File Offset: 0x000325E8
		// (set) Token: 0x06001FB2 RID: 8114 RVA: 0x00034400 File Offset: 0x00032600
		public Color clearColor
		{
			get
			{
				return this.m_ClearColor;
			}
			set
			{
				this.m_ClearColor = value;
			}
		}

		// Token: 0x170005D9 RID: 1497
		// (get) Token: 0x06001FB3 RID: 8115 RVA: 0x0003440C File Offset: 0x0003260C
		// (set) Token: 0x06001FB4 RID: 8116 RVA: 0x00034424 File Offset: 0x00032624
		public float clearDepth
		{
			get
			{
				return this.m_ClearDepth;
			}
			set
			{
				this.m_ClearDepth = value;
			}
		}

		// Token: 0x170005DA RID: 1498
		// (get) Token: 0x06001FB5 RID: 8117 RVA: 0x00034430 File Offset: 0x00032630
		// (set) Token: 0x06001FB6 RID: 8118 RVA: 0x00034448 File Offset: 0x00032648
		public uint clearStencil
		{
			get
			{
				return this.m_ClearStencil;
			}
			set
			{
				this.m_ClearStencil = value;
			}
		}

		// Token: 0x06001FB7 RID: 8119 RVA: 0x00034454 File Offset: 0x00032654
		public void ConfigureTarget(RenderTargetIdentifier target, bool loadExistingContents, bool storeResults)
		{
			this.m_LoadStoreTarget = target;
			bool flag = loadExistingContents && this.m_LoadAction != RenderBufferLoadAction.Clear;
			if (flag)
			{
				this.m_LoadAction = RenderBufferLoadAction.Load;
			}
			if (storeResults)
			{
				bool flag2 = this.m_StoreAction == RenderBufferStoreAction.StoreAndResolve || this.m_StoreAction == RenderBufferStoreAction.Resolve;
				if (flag2)
				{
					this.m_StoreAction = RenderBufferStoreAction.StoreAndResolve;
				}
				else
				{
					this.m_StoreAction = RenderBufferStoreAction.Store;
				}
			}
		}

		// Token: 0x06001FB8 RID: 8120 RVA: 0x000344B8 File Offset: 0x000326B8
		public void ConfigureResolveTarget(RenderTargetIdentifier target)
		{
			this.m_ResolveTarget = target;
			bool flag = this.m_StoreAction == RenderBufferStoreAction.StoreAndResolve || this.m_StoreAction == RenderBufferStoreAction.Store;
			if (flag)
			{
				this.m_StoreAction = RenderBufferStoreAction.StoreAndResolve;
			}
			else
			{
				this.m_StoreAction = RenderBufferStoreAction.Resolve;
			}
		}

		// Token: 0x06001FB9 RID: 8121 RVA: 0x000344F6 File Offset: 0x000326F6
		public void ConfigureClear(Color clearColor, float clearDepth = 1f, uint clearStencil = 0U)
		{
			this.m_ClearColor = clearColor;
			this.m_ClearDepth = clearDepth;
			this.m_ClearStencil = clearStencil;
			this.m_LoadAction = RenderBufferLoadAction.Clear;
		}

		// Token: 0x06001FBA RID: 8122 RVA: 0x00034518 File Offset: 0x00032718
		public AttachmentDescriptor(GraphicsFormat format)
		{
			this = default(AttachmentDescriptor);
			this.m_LoadAction = RenderBufferLoadAction.DontCare;
			this.m_StoreAction = RenderBufferStoreAction.DontCare;
			this.m_Format = format;
			this.m_LoadStoreTarget = new RenderTargetIdentifier(BuiltinRenderTextureType.None);
			this.m_ResolveTarget = new RenderTargetIdentifier(BuiltinRenderTextureType.None);
			this.m_ClearColor = new Color(0f, 0f, 0f, 0f);
			this.m_ClearDepth = 1f;
		}

		// Token: 0x06001FBB RID: 8123 RVA: 0x00034584 File Offset: 0x00032784
		public AttachmentDescriptor(RenderTextureFormat format)
		{
			this = new AttachmentDescriptor(GraphicsFormatUtility.GetGraphicsFormat(format, RenderTextureReadWrite.Default));
		}

		// Token: 0x06001FBC RID: 8124 RVA: 0x00034584 File Offset: 0x00032784
		public AttachmentDescriptor(RenderTextureFormat format, RenderTargetIdentifier target, bool loadExistingContents = false, bool storeResults = false, bool resolve = false)
		{
			this = new AttachmentDescriptor(GraphicsFormatUtility.GetGraphicsFormat(format, RenderTextureReadWrite.Default));
		}

		// Token: 0x06001FBD RID: 8125 RVA: 0x00034598 File Offset: 0x00032798
		public bool Equals(AttachmentDescriptor other)
		{
			return this.m_LoadAction == other.m_LoadAction && this.m_StoreAction == other.m_StoreAction && this.m_Format == other.m_Format && this.m_LoadStoreTarget.Equals(other.m_LoadStoreTarget) && this.m_ResolveTarget.Equals(other.m_ResolveTarget) && this.m_ClearColor.Equals(other.m_ClearColor) && this.m_ClearDepth.Equals(other.m_ClearDepth) && this.m_ClearStencil == other.m_ClearStencil;
		}

		// Token: 0x06001FBE RID: 8126 RVA: 0x00034634 File Offset: 0x00032834
		public override bool Equals(object obj)
		{
			bool flag = obj == null;
			return !flag && obj is AttachmentDescriptor && this.Equals((AttachmentDescriptor)obj);
		}

		// Token: 0x06001FBF RID: 8127 RVA: 0x0003466C File Offset: 0x0003286C
		public override int GetHashCode()
		{
			int num = (int)this.m_LoadAction;
			num = (num * 397) ^ (int)this.m_StoreAction;
			num = (num * 397) ^ (int)this.m_Format;
			num = (num * 397) ^ this.m_LoadStoreTarget.GetHashCode();
			num = (num * 397) ^ this.m_ResolveTarget.GetHashCode();
			num = (num * 397) ^ this.m_ClearColor.GetHashCode();
			num = (num * 397) ^ this.m_ClearDepth.GetHashCode();
			return (num * 397) ^ (int)this.m_ClearStencil;
		}

		// Token: 0x06001FC0 RID: 8128 RVA: 0x00034718 File Offset: 0x00032918
		public static bool operator ==(AttachmentDescriptor left, AttachmentDescriptor right)
		{
			return left.Equals(right);
		}

		// Token: 0x06001FC1 RID: 8129 RVA: 0x00034734 File Offset: 0x00032934
		public static bool operator !=(AttachmentDescriptor left, AttachmentDescriptor right)
		{
			return !left.Equals(right);
		}

		// Token: 0x04000B7D RID: 2941
		private RenderBufferLoadAction m_LoadAction;

		// Token: 0x04000B7E RID: 2942
		private RenderBufferStoreAction m_StoreAction;

		// Token: 0x04000B7F RID: 2943
		private GraphicsFormat m_Format;

		// Token: 0x04000B80 RID: 2944
		private RenderTargetIdentifier m_LoadStoreTarget;

		// Token: 0x04000B81 RID: 2945
		private RenderTargetIdentifier m_ResolveTarget;

		// Token: 0x04000B82 RID: 2946
		private Color m_ClearColor;

		// Token: 0x04000B83 RID: 2947
		private float m_ClearDepth;

		// Token: 0x04000B84 RID: 2948
		private uint m_ClearStencil;
	}
}
