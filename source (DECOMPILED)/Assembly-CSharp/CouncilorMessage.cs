using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000168 RID: 360
public struct CouncilorMessage
{
	// Token: 0x06000538 RID: 1336 RVA: 0x0001758E File Offset: 0x0001578E
	public CouncilorMessage(TIGameState speaker, string message)
	{
		this.speaker = speaker;
		this.message = message;
	}

	// Token: 0x0400049A RID: 1178
	public TIGameState speaker;

	// Token: 0x0400049B RID: 1179
	public string message;
}
