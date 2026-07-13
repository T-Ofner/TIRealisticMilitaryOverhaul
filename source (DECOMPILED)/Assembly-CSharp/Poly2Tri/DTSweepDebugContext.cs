using System;

namespace Poly2Tri
{
	// Token: 0x020004C1 RID: 1217
	public class DTSweepDebugContext : TriangulationDebugContext
	{
		// Token: 0x170003C4 RID: 964
		// (get) Token: 0x06001BBE RID: 7102 RVA: 0x0009570F File Offset: 0x0009390F
		// (set) Token: 0x06001BBF RID: 7103 RVA: 0x00095717 File Offset: 0x00093917
		public DelaunayTriangle PrimaryTriangle
		{
			get
			{
				return this._primaryTriangle;
			}
			set
			{
				this._primaryTriangle = value;
				this._tcx.Update("set PrimaryTriangle");
			}
		}

		// Token: 0x170003C5 RID: 965
		// (get) Token: 0x06001BC0 RID: 7104 RVA: 0x00095730 File Offset: 0x00093930
		// (set) Token: 0x06001BC1 RID: 7105 RVA: 0x00095738 File Offset: 0x00093938
		public DelaunayTriangle SecondaryTriangle
		{
			get
			{
				return this._secondaryTriangle;
			}
			set
			{
				this._secondaryTriangle = value;
				this._tcx.Update("set SecondaryTriangle");
			}
		}

		// Token: 0x170003C6 RID: 966
		// (get) Token: 0x06001BC2 RID: 7106 RVA: 0x00095751 File Offset: 0x00093951
		// (set) Token: 0x06001BC3 RID: 7107 RVA: 0x00095759 File Offset: 0x00093959
		public TriangulationPoint ActivePoint
		{
			get
			{
				return this._activePoint;
			}
			set
			{
				this._activePoint = value;
				this._tcx.Update("set ActivePoint");
			}
		}

		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x06001BC4 RID: 7108 RVA: 0x00095772 File Offset: 0x00093972
		// (set) Token: 0x06001BC5 RID: 7109 RVA: 0x0009577A File Offset: 0x0009397A
		public AdvancingFrontNode ActiveNode
		{
			get
			{
				return this._activeNode;
			}
			set
			{
				this._activeNode = value;
				this._tcx.Update("set ActiveNode");
			}
		}

		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x06001BC6 RID: 7110 RVA: 0x00095793 File Offset: 0x00093993
		// (set) Token: 0x06001BC7 RID: 7111 RVA: 0x0009579B File Offset: 0x0009399B
		public DTSweepConstraint ActiveConstraint
		{
			get
			{
				return this._activeConstraint;
			}
			set
			{
				this._activeConstraint = value;
				this._tcx.Update("set ActiveConstraint");
			}
		}

		// Token: 0x06001BC8 RID: 7112 RVA: 0x000957B4 File Offset: 0x000939B4
		public DTSweepDebugContext(DTSweepContext tcx)
			: base(tcx)
		{
		}

		// Token: 0x170003C9 RID: 969
		// (get) Token: 0x06001BC9 RID: 7113 RVA: 0x000957BD File Offset: 0x000939BD
		public bool IsDebugContext
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06001BCA RID: 7114 RVA: 0x000957C0 File Offset: 0x000939C0
		public override void Clear()
		{
			this.PrimaryTriangle = null;
			this.SecondaryTriangle = null;
			this.ActivePoint = null;
			this.ActiveNode = null;
			this.ActiveConstraint = null;
		}

		// Token: 0x04001702 RID: 5890
		private DelaunayTriangle _primaryTriangle;

		// Token: 0x04001703 RID: 5891
		private DelaunayTriangle _secondaryTriangle;

		// Token: 0x04001704 RID: 5892
		private TriangulationPoint _activePoint;

		// Token: 0x04001705 RID: 5893
		private AdvancingFrontNode _activeNode;

		// Token: 0x04001706 RID: 5894
		private DTSweepConstraint _activeConstraint;
	}
}
