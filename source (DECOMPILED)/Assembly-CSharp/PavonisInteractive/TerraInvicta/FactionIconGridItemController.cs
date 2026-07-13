using System;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200082D RID: 2093
	internal class FactionIconGridItemController : MonoBehaviour
	{
		// Token: 0x06004BAE RID: 19374 RVA: 0x001FC389 File Offset: 0x001FA589
		public void SetListItem(TIFactionState faction)
		{
			this.factionIcon.sprite = faction.factionIcon64UI;
		}

		// Token: 0x04002D4E RID: 11598
		public Image factionIcon;
	}
}
