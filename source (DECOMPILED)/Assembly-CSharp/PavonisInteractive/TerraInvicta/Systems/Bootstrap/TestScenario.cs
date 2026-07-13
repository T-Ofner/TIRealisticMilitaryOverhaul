using System;

namespace PavonisInteractive.TerraInvicta.Systems.Bootstrap
{
	// Token: 0x020009AC RID: 2476
	public class TestScenario : BaseScenario
	{
		// Token: 0x06005D46 RID: 23878 RVA: 0x002BEB57 File Offset: 0x002BCD57
		public override bool Initialize()
		{
			base.OnStartScene();
			base.activePlayerFaction = TemplateManager.Find<TIFactionTemplate>("ResistCouncil", false);
			TIMetaTemplate.LoadMetaTemplates(this.scenarioTemplate.templateNames);
			return true;
		}
	}
}
