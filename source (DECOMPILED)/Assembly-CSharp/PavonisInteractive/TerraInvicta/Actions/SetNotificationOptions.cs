using System;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A8D RID: 2701
	public class SetNotificationOptions : PlayerAction
	{
		// Token: 0x06006503 RID: 25859 RVA: 0x002F1812 File Offset: 0x002EFA12
		public SetNotificationOptions(TIFactionState faction, string templateDataName, int type, NotificationOverrideBehavior behavior)
		{
			this.factionID = faction.ID;
			this.templateDataName = templateDataName;
			this.notificationType = type;
			this.overrideBehavior = behavior;
		}

		// Token: 0x06006504 RID: 25860 RVA: 0x002F183C File Offset: 0x002EFA3C
		public override void Execute()
		{
			this.factionID.GetState<TIFactionState>(false).SetNotificationPreference(this.templateDataName, this.notificationType, this.overrideBehavior);
		}

		// Token: 0x0400472D RID: 18221
		private GameStateID factionID;

		// Token: 0x0400472E RID: 18222
		private string templateDataName;

		// Token: 0x0400472F RID: 18223
		private int notificationType;

		// Token: 0x04004730 RID: 18224
		private NotificationOverrideBehavior overrideBehavior;
	}
}
