using System;
using TMPro;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000876 RID: 2166
	public class IntelObjectiveListItemController : MonoBehaviour
	{
		// Token: 0x060050C7 RID: 20679 RVA: 0x0023413C File Offset: 0x0023233C
		public void SetListItem(TIObjectiveTemplate objective, TIFactionState faction, bool victory)
		{
			if (victory)
			{
				this.objectiveTitle.SetText(objective.VictorySummary(faction).Trim());
				return;
			}
			this.objectiveTitle.SetText(objective.displayName(faction).Trim());
		}

		// Token: 0x040034CB RID: 13515
		public TMP_Text objectiveTitle;
	}
}
