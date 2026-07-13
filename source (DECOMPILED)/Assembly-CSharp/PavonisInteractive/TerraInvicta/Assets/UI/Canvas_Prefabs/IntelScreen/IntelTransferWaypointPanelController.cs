using System;
using TMPro;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta.Assets.UI.Canvas_Prefabs.IntelScreen
{
	// Token: 0x020009B9 RID: 2489
	internal class IntelTransferWaypointPanelController
	{
		// Token: 0x06005DA3 RID: 23971 RVA: 0x002C0838 File Offset: 0x002BEA38
		public void SetListItem(IPatchedTransferSegment segment)
		{
			this.spaceObjectIcon.sprite = segment.barycenter.icon;
			this.spaceObjectName.SetText(segment.barycenter.displayName);
			this.transferSegmentTrajectoryType.SetText("TODO");
			this.DVBurn.SetText(Loc.T("UI.Fleets.SingleDV", new object[] { TIUtilities.FormatBigOrSmallNumber(segment.DV_mps * 1000.0, 1, 7, 0, false, false) }));
			this.duration.SetText((segment.endTime - segment.startTime).ToString());
		}

		// Token: 0x040042A8 RID: 17064
		public Image spaceObjectIcon;

		// Token: 0x040042A9 RID: 17065
		public TMP_Text spaceObjectName;

		// Token: 0x040042AA RID: 17066
		public TMP_Text transferSegmentTrajectoryType;

		// Token: 0x040042AB RID: 17067
		public TMP_Text DVBurn;

		// Token: 0x040042AC RID: 17068
		public TMP_Text duration;
	}
}
