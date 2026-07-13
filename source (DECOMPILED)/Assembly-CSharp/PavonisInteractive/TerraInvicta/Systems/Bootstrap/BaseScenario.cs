using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.Systems.Bootstrap
{
	// Token: 0x020009A9 RID: 2473
	public abstract class BaseScenario : IScenario
	{
		// Token: 0x17000FFD RID: 4093
		// (get) Token: 0x06005D3B RID: 23867 RVA: 0x002BEA8C File Offset: 0x002BCC8C
		public virtual string scenarioTemplateName
		{
			get
			{
				return base.GetType().Name;
			}
		}

		// Token: 0x17000FFE RID: 4094
		// (get) Token: 0x06005D3C RID: 23868 RVA: 0x002BEA99 File Offset: 0x002BCC99
		// (set) Token: 0x06005D3D RID: 23869 RVA: 0x002BEAA1 File Offset: 0x002BCCA1
		public virtual TIMetaTemplate scenarioTemplate { get; protected set; }

		// Token: 0x17000FFF RID: 4095
		// (get) Token: 0x06005D3E RID: 23870 RVA: 0x002BEAAA File Offset: 0x002BCCAA
		// (set) Token: 0x06005D3F RID: 23871 RVA: 0x002BEAB2 File Offset: 0x002BCCB2
		public TIFactionTemplate activePlayerFaction { get; protected set; }

		// Token: 0x06005D40 RID: 23872 RVA: 0x002BEABC File Offset: 0x002BCCBC
		public bool OnStartScene()
		{
			if (string.IsNullOrEmpty(this.scenarioTemplateName))
			{
				Debug.LogError("No ScenarioTemplate provided to load.");
				return false;
			}
			if (this.scenarioTemplate == null)
			{
				this.scenarioTemplate = TemplateManager.Find<TIMetaTemplate>(this.scenarioTemplateName, false);
				if (this.scenarioTemplate == null)
				{
					Debug.LogError("No ScenarioTemplate found for " + this.scenarioTemplateName);
					return false;
				}
			}
			return true;
		}

		// Token: 0x06005D41 RID: 23873 RVA: 0x002BEB1C File Offset: 0x002BCD1C
		public virtual bool Initialize()
		{
			this.OnStartScene();
			TIMetaTemplate.LoadMetaTemplates(this.scenarioTemplate.templateNames);
			return true;
		}

		// Token: 0x06005D42 RID: 23874 RVA: 0x002BEB36 File Offset: 0x002BCD36
		public void SetActivePlayerFaction(TIFactionTemplate faction)
		{
			this.activePlayerFaction = faction;
		}
	}
}
