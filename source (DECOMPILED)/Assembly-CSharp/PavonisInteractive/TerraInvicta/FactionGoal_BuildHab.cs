using System;
using System.Collections.Generic;
using System.Linq;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200073A RID: 1850
	public abstract class FactionGoal_BuildHab : TIFactionGoalState
	{
		// Token: 0x17000708 RID: 1800
		// (get) Token: 0x06002F35 RID: 12085 RVA: 0x001022BE File Offset: 0x001004BE
		public override TIHabState ref_hab
		{
			get
			{
				return this.hab;
			}
		}

		// Token: 0x17000709 RID: 1801
		// (get) Token: 0x06002F36 RID: 12086 RVA: 0x001022C6 File Offset: 0x001004C6
		// (set) Token: 0x06002F37 RID: 12087 RVA: 0x001022CE File Offset: 0x001004CE
		public TIHabState hab { get; protected set; }

		// Token: 0x06002F38 RID: 12088 RVA: 0x001022D7 File Offset: 0x001004D7
		public override TIGameState actor()
		{
			return this.faction;
		}

		// Token: 0x06002F39 RID: 12089 RVA: 0x001022DF File Offset: 0x001004DF
		public override TIGameState target()
		{
			return this.hab;
		}

		// Token: 0x06002F3A RID: 12090 RVA: 0x001022E7 File Offset: 0x001004E7
		public override TIGameState location()
		{
			return this.hab.location;
		}

		// Token: 0x06002F3B RID: 12091 RVA: 0x001022F4 File Offset: 0x001004F4
		public override TIGameState goalProduct()
		{
			return this.hab;
		}

		// Token: 0x06002F3C RID: 12092 RVA: 0x001022FC File Offset: 0x001004FC
		public override bool InProgress()
		{
			return this.hab != null;
		}

		// Token: 0x06002F3D RID: 12093 RVA: 0x0010230A File Offset: 0x0010050A
		public override bool BuildHabGoal()
		{
			return true;
		}

		// Token: 0x1700070A RID: 1802
		// (get) Token: 0x06002F3E RID: 12094 RVA: 0x0010230D File Offset: 0x0010050D
		public override bool GrantMissionControlIndulgence
		{
			get
			{
				return base.objectiveGoal;
			}
		}

		// Token: 0x06002F3F RID: 12095 RVA: 0x00102315 File Offset: 0x00100515
		public override void ChangeTarget(TIGameState newTarget)
		{
			this.hab = ((newTarget != null) ? newTarget.ref_hab : null);
		}

		// Token: 0x06002F40 RID: 12096 RVA: 0x00102329 File Offset: 0x00100529
		public override List<TIFactionGoalState> BuildSubsequentGoals()
		{
			return null;
		}

		// Token: 0x06002F41 RID: 12097 RVA: 0x0010232C File Offset: 0x0010052C
		public virtual List<TIHabModuleTemplate> RequiredModules()
		{
			return new List<TIHabModuleTemplate>();
		}

		// Token: 0x06002F42 RID: 12098 RVA: 0x00102333 File Offset: 0x00100533
		public virtual List<TIHabModuleTemplate> allowedModules()
		{
			return new List<TIHabModuleTemplate>();
		}

		// Token: 0x1700070B RID: 1803
		// (get) Token: 0x06002F43 RID: 12099 RVA: 0x0010233C File Offset: 0x0010053C
		protected List<TIHabModuleTemplate> specialModules
		{
			get
			{
				List<TIHabModuleTemplate> list = new List<TIHabModuleTemplate>();
				foreach (string text in this.specialtyModuleDataNames)
				{
					TIHabModuleTemplate tihabModuleTemplate = TemplateManager.Find<TIHabModuleTemplate>(text, false);
					if (tihabModuleTemplate != null)
					{
						list.Add(tihabModuleTemplate);
					}
				}
				return list;
			}
		}

		// Token: 0x06002F44 RID: 12100 RVA: 0x001023A0 File Offset: 0x001005A0
		public override TIDataTemplate SavingForTemplate(TIFactionState faction, out bool alreadyOrdered, out TIHabModuleState shipyard)
		{
			FactionGoal_BuildHab.<>c__DisplayClass21_0 CS$<>8__locals1 = new FactionGoal_BuildHab.<>c__DisplayClass21_0();
			CS$<>8__locals1.faction = faction;
			alreadyOrdered = false;
			shipyard = null;
			if (!(this.hab != null))
			{
				return null;
			}
			List<TIHabModuleState> list = this.hab.AvailableSlots();
			List<TIHabModuleTemplate> upgradeableModuleTemplates = (from x in this.hab.OkayModules()
				where x.CanUpgrade(CS$<>8__locals1.faction)
				select x.moduleTemplate).Distinct<TIHabModuleTemplate>().ToList<TIHabModuleTemplate>();
			if (list.Count<TIHabModuleState>() <= 1)
			{
				return null;
			}
			List<TIHabModuleTemplate> existingHabModuleTemplates = (from x in this.hab.AllModules()
				select x.moduleTemplate).ToList<TIHabModuleTemplate>();
			List<TIHabModuleTemplate> allowedHabModules = this.hab.AllowedModules(CS$<>8__locals1.faction).Where<TIHabModuleTemplate>(new Func<TIHabModuleTemplate, bool>(CS$<>8__locals1.<SavingForTemplate>g__ShouldSaveFor|1)).ToList<TIHabModuleTemplate>();
			if (list.Count<TIHabModuleState>() == 0)
			{
				allowedHabModules = allowedHabModules.Where<TIHabModuleTemplate>((TIHabModuleTemplate x) => upgradeableModuleTemplates.Contains(x.UpgradesFrom)).ToList<TIHabModuleTemplate>();
			}
			IEnumerable<TIHabModuleTemplate> enumerable = from x in this.RequiredModules()
				where !existingHabModuleTemplates.Contains(x) && allowedHabModules.Contains(x)
				select x;
			TIHabModuleTemplate tihabModuleTemplate;
			if (enumerable == null)
			{
				tihabModuleTemplate = null;
			}
			else
			{
				tihabModuleTemplate = enumerable.MaxBy<TIHabModuleTemplate, int>((TIHabModuleTemplate x) => x.tier);
			}
			TIHabModuleTemplate tihabModuleTemplate2 = tihabModuleTemplate;
			if (tihabModuleTemplate2 == null && this.specialtyModuleDataNames != null)
			{
				List<TIHabModuleTemplate> specialModules = this.specialModules;
				TIHabModuleTemplate tihabModuleTemplate3;
				if (specialModules == null)
				{
					tihabModuleTemplate3 = null;
				}
				else
				{
					IEnumerable<TIHabModuleTemplate> enumerable2 = from x in specialModules.Where<TIHabModuleTemplate>(new Func<TIHabModuleTemplate, bool>(CS$<>8__locals1.<SavingForTemplate>g__ShouldSaveFor|1))
						where !existingHabModuleTemplates.Contains(x) && allowedHabModules.Contains(x)
						select x;
					if (enumerable2 == null)
					{
						tihabModuleTemplate3 = null;
					}
					else
					{
						tihabModuleTemplate3 = enumerable2.MaxBy<TIHabModuleTemplate, int>((TIHabModuleTemplate x) => x.tier);
					}
				}
				tihabModuleTemplate2 = tihabModuleTemplate3;
			}
			if (tihabModuleTemplate2 == null)
			{
				tihabModuleTemplate2 = (from x in this.allowedModules().Where<TIHabModuleTemplate>(new Func<TIHabModuleTemplate, bool>(CS$<>8__locals1.<SavingForTemplate>g__ShouldSaveFor|1))
					where allowedHabModules.Contains(x) && x.coreModule
					select x).FirstOrDefault<TIHabModuleTemplate>();
			}
			return tihabModuleTemplate2;
		}

		// Token: 0x06002F45 RID: 12101 RVA: 0x001025AC File Offset: 0x001007AC
		public override bool ValidNewGoal()
		{
			return !this.ShouldDiscardGoal() && !this.GoalFulfilled();
		}

		// Token: 0x06002F46 RID: 12102 RVA: 0x001025C1 File Offset: 0x001007C1
		public override bool ShouldDiscardGoal()
		{
			return base.importance <= 0 || this.hab == null || this.hab.archived || this.hab.faction != this.faction;
		}

		// Token: 0x06002F47 RID: 12103 RVA: 0x00102600 File Offset: 0x00100800
		public override bool GoalFulfilled()
		{
			if (this.hab != null && this.hab.numActiveSectors == 5 && this.hab.numCompletedModules == TIHabState.maxModules(3))
			{
				return this.hab.CompletedModules().TrueForAll((TIHabModuleState x) => x.tier == 3);
			}
			return false;
		}

		// Token: 0x1700070C RID: 1804
		// (get) Token: 0x06002F48 RID: 12104 RVA: 0x0010266D File Offset: 0x0010086D
		public override List<GoalType> incompatibleGoals
		{
			get
			{
				return new List<GoalType>();
			}
		}

		// Token: 0x040021CA RID: 8650
		public List<string> specialtyModuleDataNames;
	}
}
