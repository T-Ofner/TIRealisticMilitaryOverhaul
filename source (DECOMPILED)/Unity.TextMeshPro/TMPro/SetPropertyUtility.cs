using System;
using UnityEngine;

namespace TMPro
{
	// Token: 0x02000036 RID: 54
	internal static class SetPropertyUtility
	{
		// Token: 0x060002A5 RID: 677 RVA: 0x0000F708 File Offset: 0x0000D908
		public static bool SetColor(ref Color currentValue, Color newValue)
		{
			if (currentValue.r == newValue.r && currentValue.g == newValue.g && currentValue.b == newValue.b && currentValue.a == newValue.a)
			{
				return false;
			}
			currentValue = newValue;
			return true;
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x0000F757 File Offset: 0x0000D957
		public static bool SetEquatableStruct<T>(ref T currentValue, T newValue) where T : IEquatable<T>
		{
			if (currentValue.Equals(newValue))
			{
				return false;
			}
			currentValue = newValue;
			return true;
		}

		// Token: 0x060002A7 RID: 679 RVA: 0x0000F772 File Offset: 0x0000D972
		public static bool SetStruct<T>(ref T currentValue, T newValue) where T : struct
		{
			if (currentValue.Equals(newValue))
			{
				return false;
			}
			currentValue = newValue;
			return true;
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x0000F794 File Offset: 0x0000D994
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
