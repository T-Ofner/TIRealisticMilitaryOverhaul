using System;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000C8 RID: 200
public class TIGlobalCondition_iSpacePopulation : TIGlobalCondition
{
	// Token: 0x06000396 RID: 918 RVA: 0x00012F6C File Offset: 0x0001116C
	public override bool PassesCondition(TIGameState state)
	{
		return TICondition.PassesComparison(this.sign, (from x in GameStateManager.IterateByClass<TIHabState>(false)
			where !x.IsAlien()
			select x).Sum<TIHabState>((TIHabState x) => x.crew), TIUtilities.GetIntValue(this.strValue));
	}
}
