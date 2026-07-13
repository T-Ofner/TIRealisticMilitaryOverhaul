using System;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200059E RID: 1438
	public class SpaceObjectSymbolMarkerPanelGridItemController : MonoBehaviour
	{
		// Token: 0x06002722 RID: 10018 RVA: 0x000D6626 File Offset: 0x000D4826
		public void UpdateFleetGridItem(TIFactionState faction)
		{
			this.typedFactionIcon.sprite = faction.fleetIcon;
		}

		// Token: 0x06002723 RID: 10019 RVA: 0x000D6639 File Offset: 0x000D4839
		public void UpdateBaseGridItem(TIFactionState faction)
		{
			this.typedFactionIcon.sprite = faction.baseIcon;
		}

		// Token: 0x06002724 RID: 10020 RVA: 0x000D664C File Offset: 0x000D484C
		public void UpdateStationGridItem(TIFactionState faction)
		{
			this.typedFactionIcon.sprite = faction.stationIcon;
		}

		// Token: 0x06002725 RID: 10021 RVA: 0x000D665F File Offset: 0x000D485F
		public void UpdateCouncilorGridItem(TIFactionState faction)
		{
			this.typedFactionIcon.sprite = faction.factionIcon128;
		}

		// Token: 0x04001CC9 RID: 7369
		public Image typedFactionIcon;
	}
}
