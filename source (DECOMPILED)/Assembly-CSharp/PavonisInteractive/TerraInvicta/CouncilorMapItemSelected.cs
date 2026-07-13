using System;
using System.Collections.Generic;
using System.Linq;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000665 RID: 1637
	public class CouncilorMapItemSelected : GameEvent
	{
		// Token: 0x0600285F RID: 10335 RVA: 0x000D96B0 File Offset: 0x000D78B0
		public CouncilorMapItemSelected(TICouncilorState councilor)
		{
			this.councilor = councilor;
		}

		// Token: 0x06002860 RID: 10336 RVA: 0x000D96C0 File Offset: 0x000D78C0
		public static object[] MakeSourceObjects(TICouncilorState target)
		{
			List<object> list = new List<object> { target.ref_region };
			if (TIMissionPhaseState.InMissionPhase())
			{
				List<object> list2 = list;
				TIGameState preMissionPhaseLocation = target.preMissionPhaseLocation;
				list2.Add((preMissionPhaseLocation != null) ? preMissionPhaseLocation.ref_region : null);
				if (GeneralControlsController.UITargetedState != null)
				{
					TICouncilorState ticouncilorState = GeneralControlsController.UITargetedState as TICouncilorState;
					if (ticouncilorState != null)
					{
						list.Add(ticouncilorState.ref_region);
						List<object> list3 = list;
						TIGameState preMissionPhaseLocation2 = ticouncilorState.preMissionPhaseLocation;
						list3.Add((preMissionPhaseLocation2 != null) ? preMissionPhaseLocation2.ref_region : null);
					}
				}
			}
			return (from x in list.Distinct<object>()
				where x != null
				select x).ToArray<object>();
		}

		// Token: 0x04001E56 RID: 7766
		public TICouncilorState councilor;
	}
}
