using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000775 RID: 1909
	public class TechProgress
	{
		// Token: 0x06003B65 RID: 15205 RVA: 0x001659D4 File Offset: 0x00163BD4
		public TechProgress(string templateName)
		{
			this.factionContributions = GameStateManager.AllHumanFactions().ToDictionary<TIFactionState, TIFactionState, float>((TIFactionState x) => x, (TIFactionState x) => 0f);
			this.techTemplateName = templateName;
			this.accumulatedResearch = 0f;
		}

		// Token: 0x06003B66 RID: 15206 RVA: 0x00165A47 File Offset: 0x00163C47
		public TechProgress(TITechTemplate template)
			: this(template.dataName)
		{
		}

		// Token: 0x17000A81 RID: 2689
		// (get) Token: 0x06003B67 RID: 15207 RVA: 0x00165A55 File Offset: 0x00163C55
		public TITechTemplate techTemplate
		{
			get
			{
				return TemplateManager.Find<TITechTemplate>(this.techTemplateName, false);
			}
		}

		// Token: 0x17000A82 RID: 2690
		// (get) Token: 0x06003B68 RID: 15208 RVA: 0x00165A63 File Offset: 0x00163C63
		public TechCategory TechCategory
		{
			get
			{
				return this.techTemplate.techCategory;
			}
		}

		// Token: 0x17000A83 RID: 2691
		// (get) Token: 0x06003B69 RID: 15209 RVA: 0x00165A70 File Offset: 0x00163C70
		public float progressFrac
		{
			get
			{
				return this.accumulatedResearch / this.techTemplate.GetResearchCost(null);
			}
		}

		// Token: 0x17000A84 RID: 2692
		// (get) Token: 0x06003B6A RID: 15210 RVA: 0x00165A85 File Offset: 0x00163C85
		public float remainingResearch
		{
			get
			{
				return this.techTemplate.GetResearchCost(null) - this.accumulatedResearch;
			}
		}

		// Token: 0x17000A85 RID: 2693
		// (get) Token: 0x06003B6B RID: 15211 RVA: 0x00165A9A File Offset: 0x00163C9A
		public int slot
		{
			get
			{
				return GameStateManager.GlobalResearch().GetSlotForTech(this.techTemplate);
			}
		}

		// Token: 0x06003B6C RID: 15212 RVA: 0x00165AAC File Offset: 0x00163CAC
		public TIFactionState GetExpectedWinner(bool fast = false)
		{
			Dictionary<TIFactionState, float> dictionary = (from x in GameStateManager.AllHumanFactions()
				where x.IsActiveHumanFaction
				select x).ToDictionary<TIFactionState, TIFactionState, float>((TIFactionState x) => x, (TIFactionState x) => x.FractionWeightInSlot(this.slot) * x.GetEffectiveResearchPerDay(this.TechCategory, false, fast));
			float daysToCompletion = (this.techTemplate.GetResearchCost(null) - this.accumulatedResearch) / dictionary.Values.Sum();
			if (float.IsInfinity(daysToCompletion) || float.IsNaN(daysToCompletion))
			{
				daysToCompletion = 0f;
			}
			if (this.factionContributions.Count > 1)
			{
				List<KeyValuePair<TIFactionState, float>> list = this.factionContributions.OrderByDescending<KeyValuePair<TIFactionState, float>, float>((KeyValuePair<TIFactionState, float> x) => x.Value).Take<KeyValuePair<TIFactionState, float>>(2).ToList<KeyValuePair<TIFactionState, float>>();
				float num = list[0].Value - list[1].Value;
				float num2 = this.techTemplate.GetResearchCost(null) - this.accumulatedResearch;
				if (num > num2)
				{
					return list[0].Key;
				}
			}
			return dictionary.Where<KeyValuePair<TIFactionState, float>>((KeyValuePair<TIFactionState, float> x) => this.factionContributions[x.Key] > 0f).MaxBy<KeyValuePair<TIFactionState, float>, float>((KeyValuePair<TIFactionState, float> x) => this.factionContributions[x.Key] + Mathf.Abs(daysToCompletion) * x.Value).Key;
		}

		// Token: 0x06003B6D RID: 15213 RVA: 0x00165C2C File Offset: 0x00163E2C
		public bool CantWin(TIFactionState faction)
		{
			if (faction.IsActiveHumanFaction)
			{
				float maxContribution = this.factionContributions[faction] + this.remainingResearch;
				return GameStateManager.AllHumanFactions().Any<TIFactionState>((TIFactionState x) => x != faction && this.factionContributions[x] >= maxContribution);
			}
			return true;
		}

		// Token: 0x06003B6E RID: 15214 RVA: 0x00165C90 File Offset: 0x00163E90
		public bool CantLose(TIFactionState faction)
		{
			return faction.IsActiveHumanFaction && GameStateManager.AllHumanFactions().All<TIFactionState>((TIFactionState otherFaction) => otherFaction == faction || this.factionContributions[otherFaction] + this.remainingResearch < this.factionContributions[faction]);
		}

		// Token: 0x04002564 RID: 9572
		public string techTemplateName;

		// Token: 0x04002565 RID: 9573
		public float accumulatedResearch;

		// Token: 0x04002566 RID: 9574
		public Dictionary<TIFactionState, float> factionContributions;

		// Token: 0x04002567 RID: 9575
		public TIFactionState selector;
	}
}
