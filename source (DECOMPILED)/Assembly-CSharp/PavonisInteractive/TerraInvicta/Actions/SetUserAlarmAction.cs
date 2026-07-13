using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A92 RID: 2706
	public class SetUserAlarmAction : PlayerAction
	{
		// Token: 0x0600650D RID: 25869 RVA: 0x002F19FA File Offset: 0x002EFBFA
		public SetUserAlarmAction(TIFactionState faction, TIGameState targetState, AlarmType alarm, TIDateTime dateTime, string userString)
		{
			this.factionID = faction.ID;
			this.targetID = targetState.ID;
			this.alarm = alarm;
			this.dateTime = dateTime;
			this.userString = userString;
		}

		// Token: 0x0600650E RID: 25870 RVA: 0x002F1A34 File Offset: 0x002EFC34
		public override void Execute()
		{
			TIFactionState state = this.factionID.GetState<TIFactionState>(false);
			TIGameState state2 = this.targetID.GetState<TIGameState>(true);
			state.SetAlarm(state2, null, this.dateTime, this.alarm, this.userString);
		}

		// Token: 0x0400473F RID: 18239
		private GameStateID factionID;

		// Token: 0x04004740 RID: 18240
		private GameStateID targetID;

		// Token: 0x04004741 RID: 18241
		private TIDateTime dateTime;

		// Token: 0x04004742 RID: 18242
		private AlarmType alarm;

		// Token: 0x04004743 RID: 18243
		private string userString;
	}
}
