using System;
using System.Collections.Generic;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000744 RID: 1860
	public class FactionGoal_SecureEarthSpace : FactionGoal_DefendWithFleet
	{
		// Token: 0x06002FBD RID: 12221 RVA: 0x00103C69 File Offset: 0x00101E69
		public FactionGoal_SecureEarthSpace()
		{
		}

		// Token: 0x06002FBE RID: 12222 RVA: 0x00103C71 File Offset: 0x00101E71
		public FactionGoal_SecureEarthSpace(TIFactionState faction, int importance)
			: base(faction, importance, GameStateManager.Earth(), "")
		{
		}

		// Token: 0x06002FBF RID: 12223 RVA: 0x00103C85 File Offset: 0x00101E85
		public static FactionGoal_SecureEarthSpace CreateGoal(FactionGoal_SecureEarthSpace p)
		{
			FactionGoal_SecureEarthSpace factionGoal_SecureEarthSpace = GameStateManager.CreateNewGameState<FactionGoal_SecureEarthSpace>();
			factionGoal_SecureEarthSpace.defendTarget = GameStateManager.Earth();
			return factionGoal_SecureEarthSpace;
		}

		// Token: 0x06002FC0 RID: 12224 RVA: 0x00103C97 File Offset: 0x00101E97
		public override GoalType GetGoalType()
		{
			return GoalType.SecureEarthSpace;
		}

		// Token: 0x06002FC1 RID: 12225 RVA: 0x00103C9B File Offset: 0x00101E9B
		public override bool ShouldDiscardGoal()
		{
			return false;
		}

		// Token: 0x06002FC2 RID: 12226 RVA: 0x00103C9E File Offset: 0x00101E9E
		public override bool IsDuplicate(TIFactionGoalState testGoal, TIGameState testTarget)
		{
			return testGoal is FactionGoal_SecureEarthSpace;
		}

		// Token: 0x06002FC3 RID: 12227 RVA: 0x00103CA9 File Offset: 0x00101EA9
		public override void ChangeTarget(TIGameState newTarget)
		{
			throw new InvalidOperationException("Tried to change the target of a FactionGoal_SecureEarthSpace goal.");
		}

		// Token: 0x06002FC4 RID: 12228 RVA: 0x00103CB5 File Offset: 0x00101EB5
		public override float ComputeDesiredFleetCombatValue()
		{
			return FactionGoal_Fleet.ComputeBaselineFleetCombatValue(this.faction, this.target()) * 1f * TemplateManager.global.AI_AlienEarthFleetSizeModifier();
		}

		// Token: 0x06002FC5 RID: 12229 RVA: 0x00103CDC File Offset: 0x00101EDC
		public override float GetMaximumFleetCombatValueRatio()
		{
			float num = 1.25f;
			if (this.faction.enemyTotalWarFactions.Count > 0)
			{
				num = 2.25f;
			}
			else if (this.faction.enemyWarFactions.Count > 0)
			{
				num = 1.5f;
			}
			float num2 = 1.25f;
			num = Mathf.Max(num, num2);
			return (num - num2) * TemplateManager.global.AI_AlienEarthFleetExcessModifier() + num2;
		}

		// Token: 0x06002FC6 RID: 12230 RVA: 0x00103D41 File Offset: 0x00101F41
		public override Dictionary<ShipRole, float> GetSecondaryShipRoles()
		{
			return FactionGoal_SecureEarthSpace.preferredRoles;
		}

		// Token: 0x040021DB RID: 8667
		private static readonly Dictionary<ShipRole, float> preferredRoles = new Dictionary<ShipRole, float>
		{
			{
				ShipRole.ML_Standoff,
				0.5f
			},
			{
				ShipRole.MM_SpaceSuperiority,
				0.5f
			},
			{
				ShipRole.MS_Strike,
				0.5f
			},
			{
				ShipRole.LL_Intruder,
				1f
			},
			{
				ShipRole.LM_Interdictor,
				1f
			},
			{
				ShipRole.LS_Penetrator,
				1f
			},
			{
				ShipRole.LM_Protector,
				0.75f
			}
		};
	}
}
