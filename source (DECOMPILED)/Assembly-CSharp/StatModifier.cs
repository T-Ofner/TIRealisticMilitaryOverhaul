using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000291 RID: 657
public struct StatModifier
{
	// Token: 0x17000124 RID: 292
	// (get) Token: 0x06000917 RID: 2327 RVA: 0x0002C4C4 File Offset: 0x0002A6C4
	public bool conditionalModifier
	{
		get
		{
			TICondition ticondition = this.condition;
			return ticondition != null && ticondition.IsValid();
		}
	}

	// Token: 0x06000918 RID: 2328 RVA: 0x0002C4D7 File Offset: 0x0002A6D7
	public StatModifier(CouncilorAttribute stat, StatModSetOperation operation, string strValue, TICondition condition)
	{
		this.stat = stat;
		this.operation = operation;
		this.strValue = strValue;
		this.condition = condition;
		this._modifierValue = TIUtilities.GetIntValue(strValue);
	}

	// Token: 0x17000125 RID: 293
	// (get) Token: 0x06000919 RID: 2329 RVA: 0x0002C502 File Offset: 0x0002A702
	public int modifierValue
	{
		get
		{
			if (this._modifierValue == 0 && this.ModifierHasNumericValue())
			{
				this._modifierValue = TIUtilities.GetIntValue(this.strValue);
			}
			return this._modifierValue;
		}
	}

	// Token: 0x0600091A RID: 2330 RVA: 0x0002C52C File Offset: 0x0002A72C
	private bool ModifierHasNumericValue()
	{
		StatModSetOperation statModSetOperation = this.operation;
		return statModSetOperation - StatModSetOperation.AdditivePer > 1 && statModSetOperation != StatModSetOperation.SetToAnotherAttribute;
	}

	// Token: 0x040006FB RID: 1787
	public CouncilorAttribute stat;

	// Token: 0x040006FC RID: 1788
	public StatModSetOperation operation;

	// Token: 0x040006FD RID: 1789
	public string strValue;

	// Token: 0x040006FE RID: 1790
	public TICondition condition;

	// Token: 0x040006FF RID: 1791
	private int _modifierValue;
}
