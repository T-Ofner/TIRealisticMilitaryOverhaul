using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000671 RID: 1649
	public class TargetOrbits : GameEvent
	{
		// Token: 0x0600286C RID: 10348 RVA: 0x000D9842 File Offset: 0x000D7A42
		public TargetOrbits(TIGameState targetingState, TISpaceObjectState barycenter = null)
		{
			this.targetingState = targetingState;
			this.barycenter = barycenter;
		}

		// Token: 0x04001E69 RID: 7785
		public TIGameState targetingState;

		// Token: 0x04001E6A RID: 7786
		public TISpaceObjectState barycenter;
	}
}
