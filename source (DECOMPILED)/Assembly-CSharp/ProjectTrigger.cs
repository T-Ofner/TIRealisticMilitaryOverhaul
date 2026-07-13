using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000149 RID: 329
public class ProjectTrigger
{
	// Token: 0x1700009A RID: 154
	// (get) Token: 0x0600050A RID: 1290 RVA: 0x00016334 File Offset: 0x00014534
	public TIProjectTemplate projectTemplate
	{
		get
		{
			return TemplateManager.Find<TIProjectTemplate>(this.projectTemplateName, false);
		}
	}

	// Token: 0x04000235 RID: 565
	public string projectTemplateName;

	// Token: 0x04000236 RID: 566
	public float monthlyTriggerValue;
}
