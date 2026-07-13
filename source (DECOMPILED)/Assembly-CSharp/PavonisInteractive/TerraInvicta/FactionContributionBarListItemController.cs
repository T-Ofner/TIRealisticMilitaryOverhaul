using System;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008B9 RID: 2233
	public class FactionContributionBarListItemController : MonoBehaviour
	{
		// Token: 0x06005529 RID: 21801 RVA: 0x0026A590 File Offset: 0x00268790
		public void UpdateListItem(TIFactionState factionState, TechProgress currentTechProgress, int spacers)
		{
			this.factionColor.color = factionState.template.color;
			float num = currentTechProgress.factionContributions[factionState] / (currentTechProgress.techTemplate.GetResearchCost(GameControl.control.activePlayer) - ((currentTechProgress.remainingResearch < 0f) ? currentTechProgress.remainingResearch : 0f));
			float num2 = (float)(540 - spacers * 2);
			this.thisRT.sizeDelta = new Vector2((float)((int)Mathf.Clamp(num * num2, 1f, 540f)), this.thisRT.sizeDelta.y);
		}

		// Token: 0x0600552A RID: 21802 RVA: 0x0026A630 File Offset: 0x00268830
		public void UpdateListItem(TIFactionState factionState, ProjectProgress currentProjectProgress, int spacers)
		{
			this.factionColor.color = factionState.template.color;
			float num = currentProjectProgress.accumulatedResearch / currentProjectProgress.projectTemplate.GetResearchCost(factionState);
			float num2 = (float)(540 - spacers * 2);
			this.thisRT.sizeDelta = new Vector2((float)((int)Mathf.Clamp(num * num2, 1f, 540f)), this.thisRT.sizeDelta.y);
		}

		// Token: 0x04003B83 RID: 15235
		public Image factionColor;

		// Token: 0x04003B84 RID: 15236
		public RectTransform thisRT;
	}
}
