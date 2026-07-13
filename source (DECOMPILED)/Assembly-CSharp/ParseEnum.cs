using System;

// Token: 0x02000449 RID: 1097
public static class ParseEnum
{
	// Token: 0x06001731 RID: 5937 RVA: 0x00078A54 File Offset: 0x00076C54
	public static TEnum ToEnum<TEnum>(this string strEnumValue, TEnum defaultValue)
	{
		if (!Enum.IsDefined(typeof(TEnum), strEnumValue))
		{
			return defaultValue;
		}
		return (TEnum)((object)Enum.Parse(typeof(TEnum), strEnumValue));
	}
}
