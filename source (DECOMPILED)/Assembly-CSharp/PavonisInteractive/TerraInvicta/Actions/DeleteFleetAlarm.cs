using System;
using System.Linq;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A63 RID: 2659
	public class DeleteFleetAlarm : PlayerAction
	{
		// Token: 0x060064A8 RID: 25768 RVA: 0x002EFD06 File Offset: 0x002EDF06
		public DeleteFleetAlarm(TIFactionState faction, TIGameState target)
		{
			this.factionID = faction.ID;
			this.targetID = target.ID;
		}

		// Token: 0x060064A9 RID: 25769 RVA: 0x002EFD28 File Offset: 0x002EDF28
		public override void Execute()
		{
			TIFactionState state = this.factionID.GetState<TIFactionState>(false);
			TIGameState state2 = this.targetID.GetState<TIGameState>(true);
			foreach (Alarm alarm in state.alarms.ToList<Alarm>())
			{
				if (alarm.associatedGameState == state2)
				{
					state.alarms.Remove(alarm);
				}
			}
		}

		// Token: 0x040046B6 RID: 18102
		private GameStateID factionID;

		// Token: 0x040046B7 RID: 18103
		private GameStateID targetID;
	}
}
