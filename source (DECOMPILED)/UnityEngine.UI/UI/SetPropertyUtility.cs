using System;
using System.Collections.Generic;

namespace UnityEngine.UI
{
	// Token: 0x02000035 RID: 53
	internal static class SetPropertyUtility
	{
		// Token: 0x060003F1 RID: 1009 RVA: 0x00013B38 File Offset: 0x00011D38
		public static bool SetColor(ref Color currentValue, Color newValue)
		{
			if (currentValue.r == newValue.r && currentValue.g == newValue.g && currentValue.b == newValue.b && currentValue.a == newValue.a)
			{
				return false;
			}
			currentValue = newValue;
			return true;
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x00013B87 File Offset: 0x00011D87
		public static bool SetStruct<T>(ref T currentValue, T newValue) where T : struct
		{
			if (EqualityComparer<T>.Default.Equals(currentValue, newValue))
			{
				return false;
			}
			currentValue = newValue;
			return true;
		}

		// Token: 0x060003F3 RID: 1011 RVA: 0x00013BA8 File Offset: 0x00011DA8
		public static bool SetClass<T>(ref T currentValue, T newValue) where T : class
		{
			if ((currentValue == null && newValue == null) || (currentValue != null && currentValue.Equals(newValue)))
			{
				return false;
			}
			currentValue = newValue;
			return true;
		}
	}
}
