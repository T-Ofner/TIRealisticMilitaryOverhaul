using System;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000337 RID: 823
public abstract class TISpaceBodyOperationTemplate : TIOperationTemplate
{
	// Token: 0x06000E2C RID: 3628 RVA: 0x000473F4 File Offset: 0x000455F4
	public override bool IsBlockingOperation()
	{
		return false;
	}

	// Token: 0x06000E2D RID: 3629 RVA: 0x000473F8 File Offset: 0x000455F8
	public override bool OperationConfirmed(TIGameState actor, TIGameState target, TIDateTime opCompleteDate)
	{
		if (actor.isFactionState)
		{
			string factionOperationCompleteName = actor.ref_faction.factionOperationCompleteName;
			TITimeEvent.CreateNewTimeEvent(opCompleteDate, actor.ref_faction, target, this, factionOperationCompleteName, true, false, TITimeQueueRepeatType.None, 1, true, false);
			GameControl.eventManager.TriggerEvent(new StartFactionOperation(actor, this, target), null, (from x in new object[] { actor, target }.Distinct<object>()
				where x != null
				select x).ToArray<object>());
			return true;
		}
		return false;
	}
}
