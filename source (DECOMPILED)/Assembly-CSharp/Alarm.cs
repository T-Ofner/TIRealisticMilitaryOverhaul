using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000151 RID: 337
public struct Alarm
{
	// Token: 0x04000269 RID: 617
	public TIGameState associatedGameState;

	// Token: 0x0400026A RID: 618
	public TIDateTime time;

	// Token: 0x0400026B RID: 619
	public AlarmType alarmType;

	// Token: 0x0400026C RID: 620
	public TITimeEvent alarmEvent;

	// Token: 0x0400026D RID: 621
	public string customPlayerString;
}
