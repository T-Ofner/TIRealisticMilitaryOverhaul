using System;
using UnityEngine.EventSystems;

namespace UnityEngine.UI
{
	// Token: 0x02000041 RID: 65
	[ExecuteAlways]
	public abstract class BaseMeshEffect : UIBehaviour, IMeshModifier
	{
		// Token: 0x17000143 RID: 323
		// (get) Token: 0x060004AB RID: 1195 RVA: 0x00016645 File Offset: 0x00014845
		protected Graphic graphic
		{
			get
			{
				if (this.m_Graphic == null)
				{
					this.m_Graphic = base.GetComponent<Graphic>();
				}
				return this.m_Graphic;
			}
		}

		// Token: 0x060004AC RID: 1196 RVA: 0x00016667 File Offset: 0x00014867
		protected override void OnEnable()
		{
			base.OnEnable();
			if (this.graphic != null)
			{
				this.graphic.SetVerticesDirty();
			}
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x00016688 File Offset: 0x00014888
		protected override void OnDisable()
		{
			if (this.graphic != null)
			{
				this.graphic.SetVerticesDirty();
			}
			base.OnDisable();
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x000166A9 File Offset: 0x000148A9
		protected override void OnDidApplyAnimationProperties()
		{
			if (this.graphic != null)
			{
				this.graphic.SetVerticesDirty();
			}
			base.OnDidApplyAnimationProperties();
		}

		// Token: 0x060004AF RID: 1199 RVA: 0x000166CC File Offset: 0x000148CC
		public virtual void ModifyMesh(Mesh mesh)
		{
			using (VertexHelper vertexHelper = new VertexHelper(mesh))
			{
				this.ModifyMesh(vertexHelper);
				vertexHelper.FillMesh(mesh);
			}
		}

		// Token: 0x060004B0 RID: 1200
		public abstract void ModifyMesh(VertexHelper vh);

		// Token: 0x04000194 RID: 404
		[NonSerialized]
		private Graphic m_Graphic;
	}
}
