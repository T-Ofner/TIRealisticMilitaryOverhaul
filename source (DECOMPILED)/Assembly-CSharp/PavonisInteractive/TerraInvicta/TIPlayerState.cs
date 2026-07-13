using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020007CF RID: 1999
	public class TIPlayerState : TIGameState
	{
		// Token: 0x17000E4E RID: 3662
		// (get) Token: 0x06004817 RID: 18455 RVA: 0x001D985E File Offset: 0x001D7A5E
		public TIPlayerTemplate template
		{
			get
			{
				return this.GetMyTemplate<TIPlayerTemplate>();
			}
		}

		// Token: 0x17000E4F RID: 3663
		// (get) Token: 0x06004818 RID: 18456 RVA: 0x001D9866 File Offset: 0x001D7A66
		// (set) Token: 0x06004819 RID: 18457 RVA: 0x001D986E File Offset: 0x001D7A6E
		public bool isAI { get; private set; }

		// Token: 0x0600481A RID: 18458 RVA: 0x001D9878 File Offset: 0x001D7A78
		public override void InitWithTemplate(TIDataTemplate template)
		{
			TIPlayerTemplate tiplayerTemplate = template as TIPlayerTemplate;
			if (tiplayerTemplate == null)
			{
				return;
			}
			this.templateName = tiplayerTemplate.dataName;
			this.name = template.dataName;
			base.InitWithTemplate(template);
		}

		// Token: 0x0600481B RID: 18459 RVA: 0x001D98B0 File Offset: 0x001D7AB0
		public override void PostGameStateCreateInit_OnCreationOnly_1()
		{
			if (this.template != null)
			{
				bool flag = false;
				foreach (TIFactionState tifactionState in GameStateManager.IterateByClass<TIFactionState>(false))
				{
					if (tifactionState.templateName == this.template.council)
					{
						this.faction = tifactionState;
						tifactionState.player = this;
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					Debug.LogWarning("Could not find council " + this.template.council + " when loading player " + this.templateName);
				}
			}
		}

		// Token: 0x0600481C RID: 18460 RVA: 0x001D9954 File Offset: 0x001D7B54
		public override void PostGlobalGameStateCreateInit_2()
		{
			base.PostGlobalGameStateCreateInit_2();
			this.bugReportMessage = "";
		}

		// Token: 0x0600481D RID: 18461 RVA: 0x001D9967 File Offset: 0x001D7B67
		public void AssignAIStatus(bool isAI)
		{
			this.isAI = isAI;
		}

		// Token: 0x0400292F RID: 10543
		public TIFactionState faction;

		// Token: 0x04002930 RID: 10544
		public string name;

		// Token: 0x04002932 RID: 10546
		public string bugReportMessage = "";
	}
}
