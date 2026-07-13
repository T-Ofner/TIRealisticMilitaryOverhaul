using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000146 RID: 326
public class ProjectProgress
{
	// Token: 0x06000500 RID: 1280 RVA: 0x00016225 File Offset: 0x00014425
	public ProjectProgress()
	{
	}

	// Token: 0x06000501 RID: 1281 RVA: 0x0001622D File Offset: 0x0001442D
	public ProjectProgress(TIProjectTemplate projectTemplate, int slot, float accumulatedResearch = 0f)
	{
		this.projectTemplateName = projectTemplate.dataName;
		this.slot = slot;
		this.accumulatedResearch = accumulatedResearch;
	}

	// Token: 0x06000502 RID: 1282 RVA: 0x0001624F File Offset: 0x0001444F
	public ProjectProgress(string name, int slot, float accumulatedResearch = 0f)
	{
		this.projectTemplateName = name;
		this.slot = slot;
		this.accumulatedResearch = accumulatedResearch;
	}

	// Token: 0x17000097 RID: 151
	// (get) Token: 0x06000503 RID: 1283 RVA: 0x0001626C File Offset: 0x0001446C
	public TIProjectTemplate projectTemplate
	{
		get
		{
			return TemplateManager.Find<TIProjectTemplate>(this.projectTemplateName, false);
		}
	}

	// Token: 0x17000098 RID: 152
	// (get) Token: 0x06000504 RID: 1284 RVA: 0x0001627A File Offset: 0x0001447A
	public TechCategory projectCategory
	{
		get
		{
			return this.projectTemplate.techCategory;
		}
	}

	// Token: 0x06000505 RID: 1285 RVA: 0x00016287 File Offset: 0x00014487
	public bool SufficientResearchAccumulated(TIFactionState faction)
	{
		return this.accumulatedResearch >= this.projectTemplate.GetResearchCost(faction);
	}

	// Token: 0x06000506 RID: 1286 RVA: 0x000162A0 File Offset: 0x000144A0
	public float progressFrac(TIFactionState faction)
	{
		return this.accumulatedResearch / this.projectTemplate.GetResearchCost(faction);
	}

	// Token: 0x0400022B RID: 555
	public string projectTemplateName;

	// Token: 0x0400022C RID: 556
	public float accumulatedResearch;

	// Token: 0x0400022D RID: 557
	public int slot;

	// Token: 0x0400022E RID: 558
	public bool completed;
}
