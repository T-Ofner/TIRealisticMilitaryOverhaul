using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000636 RID: 1590
	public class STOFireMission_Region : GameEvent
	{
		// Token: 0x0600282E RID: 10286 RVA: 0x000D9379 File Offset: 0x000D7579
		public STOFireMission_Region(TIRegionSpaceFacilityState shooter, TISpaceShipState target, TIDateTime time, int gameTimeSpeedIndex)
		{
			this.shooter = shooter;
			this.target = target;
			this.currentTime = time;
			this.gameTimeSpeedIndex = gameTimeSpeedIndex;
		}

		// Token: 0x04001E1A RID: 7706
		public TIRegionSpaceFacilityState shooter;

		// Token: 0x04001E1B RID: 7707
		public TISpaceShipState target;

		// Token: 0x04001E1C RID: 7708
		public TIDateTime currentTime;

		// Token: 0x04001E1D RID: 7709
		public int gameTimeSpeedIndex;
	}
}
