using System;
using System.Collections.Generic;

namespace PavonisInteractive.TerraInvicta.Actions
{
	// Token: 0x02000A7F RID: 2687
	public class SelectNarrativeEventOption : PlayerAction
	{
		// Token: 0x060064E6 RID: 25830 RVA: 0x002F1150 File Offset: 0x002EF350
		public SelectNarrativeEventOption(TIFactionState faction, TIGameState eventTarget, TIGameState secondaryTarget, TINarrativeEventTemplate eventTemplate, int optionSelected, Dictionary<TIGameState, TIGameState> allTargets, Prompt prompt)
		{
			this.factionID = ((faction != null) ? faction.ID : default(GameStateID));
			this.eventTargetID = eventTarget.ID;
			this.secondaryTargetID = ((secondaryTarget != null) ? secondaryTarget.ID : default(GameStateID));
			this.optionSelected = optionSelected;
			this.eventTemplate = eventTemplate;
			this.prompt = prompt;
			this.allTargetIDs = new Dictionary<GameStateID, GameStateID>();
			if (allTargets != null)
			{
				foreach (KeyValuePair<TIGameState, TIGameState> keyValuePair in allTargets)
				{
					this.allTargetIDs.Add(keyValuePair.Key.ID, (keyValuePair.Value != null) ? keyValuePair.Value.ID : default(GameStateID));
				}
			}
		}

		// Token: 0x060064E7 RID: 25831 RVA: 0x002F1250 File Offset: 0x002EF450
		public override void Execute()
		{
			TIFactionState tifactionState;
			this.factionID.TryGetState<TIFactionState>(out tifactionState, false);
			TIGameState state = this.eventTargetID.GetState<TIGameState>(true);
			TIGameState tigameState;
			this.secondaryTargetID.TryGetState<TIGameState>(out tigameState, true);
			Dictionary<TIGameState, TIGameState> dictionary = new Dictionary<TIGameState, TIGameState>();
			foreach (GameStateID gameStateID in this.allTargetIDs.Keys)
			{
				dictionary.Add(gameStateID.GetState<TIGameState>(true), (this.allTargetIDs[gameStateID] != default(GameStateID)) ? this.allTargetIDs[gameStateID].GetState<TIGameState>(true) : null);
			}
			GameStateManager.FindGameState<TIGlobalValuesState>().ExecuteNarrativeEventOption(this.eventTemplate, tifactionState, state, tigameState, this.optionSelected, dictionary, this.prompt);
			TIPromptQueueState.RemovePromptStatic(tifactionState, state, tigameState, "PromptAddressNarrativeEvent", 0);
		}

		// Token: 0x04004705 RID: 18181
		private GameStateID factionID;

		// Token: 0x04004706 RID: 18182
		private GameStateID eventTargetID;

		// Token: 0x04004707 RID: 18183
		private GameStateID secondaryTargetID;

		// Token: 0x04004708 RID: 18184
		private int optionSelected;

		// Token: 0x04004709 RID: 18185
		private TINarrativeEventTemplate eventTemplate;

		// Token: 0x0400470A RID: 18186
		private Dictionary<GameStateID, GameStateID> allTargetIDs;

		// Token: 0x0400470B RID: 18187
		private Prompt prompt;
	}
}
