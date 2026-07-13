using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000353 RID: 851
public class TITimeEventTemplate : TIDataTemplate
{
	// Token: 0x06000EF5 RID: 3829 RVA: 0x0004A8E8 File Offset: 0x00048AE8
	public TITimeEventTemplate(string name)
		: base(name)
	{
	}

	// Token: 0x06000EF6 RID: 3830 RVA: 0x0004A8FC File Offset: 0x00048AFC
	public override TIGameState CreateGameState()
	{
		TIGameState tigameState = base.CreateGameState();
		if (tigameState == null)
		{
			tigameState = GameStateManager.CreateNewGameState<TITimeEvent>();
		}
		return tigameState;
	}

	// Token: 0x04000ED6 RID: 3798
	public TITimeQueueRepeatType eventType;

	// Token: 0x04000ED7 RID: 3799
	public int? timeStep;

	// Token: 0x04000ED8 RID: 3800
	public string eventName;

	// Token: 0x04000ED9 RID: 3801
	public bool stopClock;

	// Token: 0x04000EDA RID: 3802
	public bool pauseTime;

	// Token: 0x04000EDB RID: 3803
	public float priority;

	// Token: 0x04000EDC RID: 3804
	public List<TITimeEventTemplate.RepeatChange> repeatChanges = new List<TITimeEventTemplate.RepeatChange>();

	// Token: 0x02000B94 RID: 2964
	public struct RepeatChange
	{
		// Token: 0x17001116 RID: 4374
		// (get) Token: 0x060068BA RID: 26810 RVA: 0x002F6D5E File Offset: 0x002F4F5E
		public bool ConditionMet
		{
			get
			{
				return this.triggerCondition.PassesCondition(null);
			}
		}

		// Token: 0x04004A6E RID: 19054
		public TIGlobalCondition triggerCondition;

		// Token: 0x04004A6F RID: 19055
		public TITimeQueueRepeatType updateEventType;
	}
}
