using System;

namespace UnityEngine.Rendering
{
	// Token: 0x020003CA RID: 970
	public abstract class RenderPipelineAsset : ScriptableObject
	{
		// Token: 0x0600209D RID: 8349 RVA: 0x00036E98 File Offset: 0x00035098
		internal RenderPipeline InternalCreatePipeline()
		{
			RenderPipeline renderPipeline = null;
			try
			{
				renderPipeline = this.CreatePipeline();
			}
			catch (Exception ex)
			{
				bool flag = !ex.Data.Contains("InvalidImport") || !(ex.Data["InvalidImport"] is int) || (int)ex.Data["InvalidImport"] != 1;
				if (flag)
				{
					Debug.LogException(ex);
				}
			}
			return renderPipeline;
		}

		// Token: 0x17000619 RID: 1561
		// (get) Token: 0x0600209E RID: 8350 RVA: 0x0002DCCA File Offset: 0x0002BECA
		public virtual string[] renderingLayerMaskNames
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700061A RID: 1562
		// (get) Token: 0x0600209F RID: 8351 RVA: 0x0002DCCA File Offset: 0x0002BECA
		public virtual Material defaultMaterial
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700061B RID: 1563
		// (get) Token: 0x060020A0 RID: 8352 RVA: 0x0002DCCA File Offset: 0x0002BECA
		public virtual Shader autodeskInteractiveShader
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700061C RID: 1564
		// (get) Token: 0x060020A1 RID: 8353 RVA: 0x0002DCCA File Offset: 0x0002BECA
		public virtual Shader autodeskInteractiveTransparentShader
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700061D RID: 1565
		// (get) Token: 0x060020A2 RID: 8354 RVA: 0x0002DCCA File Offset: 0x0002BECA
		public virtual Shader autodeskInteractiveMaskedShader
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700061E RID: 1566
		// (get) Token: 0x060020A3 RID: 8355 RVA: 0x0002DCCA File Offset: 0x0002BECA
		public virtual Shader terrainDetailLitShader
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700061F RID: 1567
		// (get) Token: 0x060020A4 RID: 8356 RVA: 0x0002DCCA File Offset: 0x0002BECA
		public virtual Shader terrainDetailGrassShader
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000620 RID: 1568
		// (get) Token: 0x060020A5 RID: 8357 RVA: 0x0002DCCA File Offset: 0x0002BECA
		public virtual Shader terrainDetailGrassBillboardShader
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000621 RID: 1569
		// (get) Token: 0x060020A6 RID: 8358 RVA: 0x0002DCCA File Offset: 0x0002BECA
		public virtual Material defaultParticleMaterial
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000622 RID: 1570
		// (get) Token: 0x060020A7 RID: 8359 RVA: 0x0002DCCA File Offset: 0x0002BECA
		public virtual Material defaultLineMaterial
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000623 RID: 1571
		// (get) Token: 0x060020A8 RID: 8360 RVA: 0x0002DCCA File Offset: 0x0002BECA
		public virtual Material defaultTerrainMaterial
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000624 RID: 1572
		// (get) Token: 0x060020A9 RID: 8361 RVA: 0x0002DCCA File Offset: 0x0002BECA
		public virtual Material defaultUIMaterial
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000625 RID: 1573
		// (get) Token: 0x060020AA RID: 8362 RVA: 0x0002DCCA File Offset: 0x0002BECA
		public virtual Material defaultUIOverdrawMaterial
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000626 RID: 1574
		// (get) Token: 0x060020AB RID: 8363 RVA: 0x0002DCCA File Offset: 0x0002BECA
		public virtual Material defaultUIETC1SupportedMaterial
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000627 RID: 1575
		// (get) Token: 0x060020AC RID: 8364 RVA: 0x0002DCCA File Offset: 0x0002BECA
		public virtual Material default2DMaterial
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000628 RID: 1576
		// (get) Token: 0x060020AD RID: 8365 RVA: 0x0002DCCA File Offset: 0x0002BECA
		public virtual Shader defaultShader
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000629 RID: 1577
		// (get) Token: 0x060020AE RID: 8366 RVA: 0x0002DCCA File Offset: 0x0002BECA
		public virtual Shader defaultSpeedTree7Shader
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700062A RID: 1578
		// (get) Token: 0x060020AF RID: 8367 RVA: 0x0002DCCA File Offset: 0x0002BECA
		public virtual Shader defaultSpeedTree8Shader
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060020B0 RID: 8368
		protected abstract RenderPipeline CreatePipeline();

		// Token: 0x060020B1 RID: 8369 RVA: 0x00036F20 File Offset: 0x00035120
		protected virtual void OnValidate()
		{
			bool flag = RenderPipelineManager.s_CurrentPipelineAsset == this;
			if (flag)
			{
				RenderPipelineManager.CleanupRenderPipeline();
				RenderPipelineManager.PrepareRenderPipeline(this);
			}
		}

		// Token: 0x060020B2 RID: 8370 RVA: 0x00036F4C File Offset: 0x0003514C
		protected virtual void OnDisable()
		{
			RenderPipelineManager.CleanupRenderPipeline();
		}
	}
}
