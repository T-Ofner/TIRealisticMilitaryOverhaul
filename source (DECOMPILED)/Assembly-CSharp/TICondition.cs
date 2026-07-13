using System;
using System.Collections.Generic;
using System.Text;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000034 RID: 52
public class TICondition
{
	// Token: 0x060001F1 RID: 497 RVA: 0x0000FB48 File Offset: 0x0000DD48
	public virtual ConditionTargetType ConditionTarget()
	{
		return ConditionTargetType.none;
	}

	// Token: 0x060001F2 RID: 498 RVA: 0x0000FB4B File Offset: 0x0000DD4B
	public virtual bool PassesCondition(TIGameState state)
	{
		return true;
	}

	// Token: 0x060001F3 RID: 499 RVA: 0x0000FB4E File Offset: 0x0000DD4E
	public virtual bool TargetPassesCondition(TIGameState state, TIGameState targetedState)
	{
		return this.PassesCondition(targetedState);
	}

	// Token: 0x060001F4 RID: 500 RVA: 0x0000FB57 File Offset: 0x0000DD57
	public bool IsValid()
	{
		return this.sign != ConditionSign.none && !string.IsNullOrEmpty(this.strValue);
	}

	// Token: 0x17000029 RID: 41
	// (get) Token: 0x060001F5 RID: 501 RVA: 0x0000FB71 File Offset: 0x0000DD71
	public virtual List<string> descriptionParams
	{
		get
		{
			return new List<string>();
		}
	}

	// Token: 0x060001F6 RID: 502 RVA: 0x0000FB78 File Offset: 0x0000DD78
	public virtual string GetDescriptionPath()
	{
		return base.GetType().ToString();
	}

	// Token: 0x060001F7 RID: 503 RVA: 0x0000FB85 File Offset: 0x0000DD85
	public string GetDescriptionPathWithValue()
	{
		return new StringBuilder(base.GetType().ToString()).Append(this.strValue).ToString();
	}

	// Token: 0x060001F8 RID: 504 RVA: 0x0000FBA7 File Offset: 0x0000DDA7
	public string GetDescriptionPathWithSign()
	{
		return new StringBuilder(base.GetType().ToString()).Append(this.sign.ToString()).ToString();
	}

	// Token: 0x060001F9 RID: 505 RVA: 0x0000FBD4 File Offset: 0x0000DDD4
	public StringBuilder GetDescription()
	{
		string descriptionPath = this.GetDescriptionPath();
		object[] array = this.descriptionParams.ToArray();
		return new StringBuilder(Loc.T(descriptionPath, array));
	}

	// Token: 0x1700002A RID: 42
	// (get) Token: 0x060001FA RID: 506 RVA: 0x0000FBFE File Offset: 0x0000DDFE
	public virtual string symbolResource
	{
		get
		{
			return string.Empty;
		}
	}

	// Token: 0x060001FB RID: 507 RVA: 0x0000FC08 File Offset: 0x0000DE08
	public string GetNumericComparisonString(bool percent = false)
	{
		if (percent)
		{
			this.strValue = (TIUtilities.GetFloatValue(this.strValue) * 100f).ToPercent("P0");
		}
		return Loc.T(new StringBuilder("TICondition.Numeric.").Append(this.sign.ToString()).ToString(), new object[] { this.strValue });
	}

	// Token: 0x060001FC RID: 508 RVA: 0x0000FC74 File Offset: 0x0000DE74
	public static bool PassesComparison(ConditionSign sign, double value1, double value2)
	{
		switch (sign)
		{
		case ConditionSign.EqualTo:
			return value1 == value2;
		case ConditionSign.NotEqualTo:
			return value1 != value2;
		case ConditionSign.GreaterThan:
			return value1 > value2;
		case ConditionSign.GreaterThanOrEqualTo:
			return value1 >= value2;
		case ConditionSign.LessThan:
			return value1 < value2;
		case ConditionSign.LessThanOrEqualTo:
			return value1 <= value2;
		default:
			Log.Error("Bad condition sign passed to PassesNumericCondition", Array.Empty<object>());
			return false;
		}
	}

	// Token: 0x060001FD RID: 509 RVA: 0x0000FCDC File Offset: 0x0000DEDC
	public static bool PassesComparison(ConditionSign sign, float value1, float value2)
	{
		switch (sign)
		{
		case ConditionSign.EqualTo:
			return value1 == value2;
		case ConditionSign.NotEqualTo:
			return value1 != value2;
		case ConditionSign.GreaterThan:
			return value1 > value2;
		case ConditionSign.GreaterThanOrEqualTo:
			return value1 >= value2;
		case ConditionSign.LessThan:
			return value1 < value2;
		case ConditionSign.LessThanOrEqualTo:
			return value1 <= value2;
		default:
			Log.Error("Bad condition sign passed to PassesNumericCondition", Array.Empty<object>());
			return false;
		}
	}

	// Token: 0x060001FE RID: 510 RVA: 0x0000FD44 File Offset: 0x0000DF44
	public static bool PassesComparison(ConditionSign sign, int value1, int value2)
	{
		switch (sign)
		{
		case ConditionSign.EqualTo:
			return value1 == value2;
		case ConditionSign.NotEqualTo:
			return value1 != value2;
		case ConditionSign.GreaterThan:
			return value1 > value2;
		case ConditionSign.GreaterThanOrEqualTo:
			return value1 >= value2;
		case ConditionSign.LessThan:
			return value1 < value2;
		case ConditionSign.LessThanOrEqualTo:
			return value1 <= value2;
		default:
			Log.Error("Bad condition sign passed to PassesNumericCondition", Array.Empty<object>());
			return false;
		}
	}

	// Token: 0x060001FF RID: 511 RVA: 0x0000FDAA File Offset: 0x0000DFAA
	public static bool PassesComparison(ConditionSign sign, bool bvalue1, bool bvalue2)
	{
		if (sign == ConditionSign.EqualTo)
		{
			return bvalue1 == bvalue2;
		}
		if (sign != ConditionSign.NotEqualTo)
		{
			Log.Error("Bad condition sign passed to PassesBoolComparison", Array.Empty<object>());
			return false;
		}
		return bvalue1 != bvalue2;
	}

	// Token: 0x06000200 RID: 512 RVA: 0x0000FDD3 File Offset: 0x0000DFD3
	public static bool PassesComparison(ConditionSign sign, string sValue1, string sValue2)
	{
		if (sign == ConditionSign.EqualTo)
		{
			return sValue1 == sValue2;
		}
		if (sign != ConditionSign.NotEqualTo)
		{
			Log.Error("Bad condition sign passed to PassesEqualityComparison", Array.Empty<object>());
			return false;
		}
		return sValue1 != sValue2;
	}

	// Token: 0x06000201 RID: 513 RVA: 0x0000FDFF File Offset: 0x0000DFFF
	public static bool PassesComparison<T>(ConditionSign sign, T sValue1, T sValue2) where T : class
	{
		if (sign == ConditionSign.EqualTo)
		{
			return sValue1 == sValue2;
		}
		if (sign != ConditionSign.NotEqualTo)
		{
			Log.Error("Bad condition sign passed to PassesEqualityComparison", Array.Empty<object>());
			return false;
		}
		return sValue1 != sValue2;
	}

	// Token: 0x06000202 RID: 514 RVA: 0x0000FE3C File Offset: 0x0000E03C
	public static bool PassesComparison<T>(ConditionSign sign, T item, IList<T> collection)
	{
		if (item == null)
		{
			throw new ArgumentException("Missing item", "item");
		}
		if (collection == null)
		{
			throw new ArgumentException("Missing collection", "collection");
		}
		switch (sign)
		{
		case ConditionSign.Has:
			return collection.Contains(item);
		case ConditionSign.DoesNotHave:
			return !collection.Contains(item);
		case ConditionSign.OnlyHas:
			return collection.Contains(item) && collection.Count == 1;
		default:
			Log.Error("Bad condition sign passed to PassesCollectionComparison", Array.Empty<object>());
			return false;
		}
	}

	// Token: 0x04000203 RID: 515
	public string strIdx;

	// Token: 0x04000204 RID: 516
	public ConditionSign sign;

	// Token: 0x04000205 RID: 517
	public string strValue;

	// Token: 0x04000206 RID: 518
	public const string pass = "_Pass";
}
