using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.Tasks
{
	// Token: 0x02000939 RID: 2361
	internal abstract class ScoreDecisionBase : HabSchematicDecision
	{
		// Token: 0x17000F34 RID: 3892
		// (get) Token: 0x06005A2B RID: 23083 RVA: 0x002A852F File Offset: 0x002A672F
		public virtual Func<TIFactionState, TIGameState, TIHabModuleTemplate, HabSchematicOrder, float> Score
		{
			get
			{
				return (TIFactionState faction, TIGameState location, TIHabModuleTemplate moduleTemplate, HabSchematicOrder order) => AIEvaluators.EvaluateHabModule_PercentChange(faction, location, moduleTemplate, order.Preferences, order, null, true, moduleTemplate != this.firstChoice);
			}
		}

		// Token: 0x17000F35 RID: 3893
		// (get) Token: 0x06005A2C RID: 23084 RVA: 0x002A853D File Offset: 0x002A673D
		// (set) Token: 0x06005A2D RID: 23085 RVA: 0x002A8545 File Offset: 0x002A6745
		public bool ChooseRandomly { get; protected set; }

		// Token: 0x06005A2E RID: 23086 RVA: 0x002A854E File Offset: 0x002A674E
		public ScoreDecisionBase Randomize()
		{
			this.ChooseRandomly = true;
			return this;
		}

		// Token: 0x06005A2F RID: 23087
		public abstract IEnumerable<TIHabModuleTemplate> GetChoices(TIFactionState faction, TIGameState location, HabSchematicOrder order);

		// Token: 0x06005A30 RID: 23088 RVA: 0x002A8558 File Offset: 0x002A6758
		public override IEnumerable<TIHabModuleTemplate> Decide(TIFactionState faction, TIGameState location, HabSchematicOrder order)
		{
			List<TIHabModuleTemplate> list = (from x in this.GetChoices(faction, location, order).Distinct<TIHabModuleTemplate>()
				where HabSchematicDecision.IsValidModule(faction, location, x, order)
				select x).ToList<TIHabModuleTemplate>();
			if (!list.Any<TIHabModuleTemplate>())
			{
				return HabSchematicDecision.Nothing;
			}
			float unadjustedOrderScore = order.Score(faction, location, null, false, false);
			float currentProductivity = order.Aggregate(1f, (float l, TIHabModuleTemplate r) => l * (1f + r.EfficiencyBonus));
			int currentMissionControlIncome = order.Sum<TIHabModuleTemplate>((TIHabModuleTemplate x) => x.missionControl);
			float currentCombatStrength = order.Sum<TIHabModuleTemplate>((TIHabModuleTemplate x) => x.SpaceCombatValue(faction, null, false));
			float currentAssaultStrength = order.Sum<TIHabModuleTemplate>((TIHabModuleTemplate x) => x.spaceAssaultValue);
			float orderScore = HabSchematicOrder.GetMetaScore(faction, unadjustedOrderScore, currentProductivity, currentMissionControlIncome, currentCombatStrength, currentAssaultStrength);
			this.firstChoice = list.First<TIHabModuleTemplate>();
			Dictionary<TIHabModuleTemplate, float> dictionary = list.ToDictionary<TIHabModuleTemplate, TIHabModuleTemplate, float>((TIHabModuleTemplate x) => x, delegate(TIHabModuleTemplate moduleTemplate)
			{
				float num = this.Score(faction, location, moduleTemplate, order);
				if (moduleTemplate.EfficiencyBonus != 0f || moduleTemplate.missionControl != 0 || moduleTemplate.spaceCombatModule || moduleTemplate.spaceAssaultValue > 0f)
				{
					float metaScore = HabSchematicOrder.GetMetaScore(faction, unadjustedOrderScore, currentProductivity * (1f + moduleTemplate.EfficiencyBonus), currentMissionControlIncome + moduleTemplate.missionControl, currentCombatStrength + moduleTemplate.SpaceCombatValue(faction, null, false), currentAssaultStrength + moduleTemplate.spaceAssaultValue);
					float habModuleSize = AIEvaluators.GetHabModuleSize(faction, location, moduleTemplate, order);
					float num2 = Mathf.Pow(metaScore / orderScore, 1f / habModuleSize) - 1f;
					num = num2 * orderScore + (num2 + 1f) * (orderScore / unadjustedOrderScore) * num;
				}
				else
				{
					num *= orderScore / unadjustedOrderScore;
				}
				return num;
			});
			TIHabModuleTemplate tihabModuleTemplate;
			if (this.ChooseRandomly)
			{
				tihabModuleTemplate = dictionary.SelectRandomWeightedItem<KeyValuePair<TIHabModuleTemplate, float>>((KeyValuePair<TIHabModuleTemplate, float> x) => x.Value, -1f, 1E-37f).Key;
			}
			else
			{
				tihabModuleTemplate = dictionary.MaxBy<KeyValuePair<TIHabModuleTemplate, float>, float>((KeyValuePair<TIHabModuleTemplate, float> x) => x.Value).Key;
			}
			return HabSchematicDecision.Nothing.Append(tihabModuleTemplate);
		}

		// Token: 0x040040BB RID: 16571
		private TIHabModuleTemplate firstChoice;
	}
}
