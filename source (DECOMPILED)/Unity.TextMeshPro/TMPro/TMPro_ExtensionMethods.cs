using System;
using System.Collections.Generic;
using UnityEngine;

namespace TMPro
{
	// Token: 0x02000072 RID: 114
	public static class TMPro_ExtensionMethods
	{
		// Token: 0x060005A0 RID: 1440 RVA: 0x0002604D File Offset: 0x0002424D
		internal static int TagToInt(this string s)
		{
			if (string.IsNullOrEmpty(s))
			{
				return 0;
			}
			return (int)(((int)s[0] << 24) | ((int)s[1] << 16) | ((int)s[2] << 8) | s[3]);
		}

		// Token: 0x060005A1 RID: 1441 RVA: 0x00026080 File Offset: 0x00024280
		public static int[] ToIntArray(this string text)
		{
			int[] array = new int[text.Length];
			for (int i = 0; i < text.Length; i++)
			{
				array[i] = (int)text[i];
			}
			return array;
		}

		// Token: 0x060005A2 RID: 1442 RVA: 0x000260B8 File Offset: 0x000242B8
		public static string ArrayToString(this char[] chars)
		{
			string text = string.Empty;
			int num = 0;
			while (num < chars.Length && chars[num] != '\0')
			{
				text += chars[num].ToString();
				num++;
			}
			return text;
		}

		// Token: 0x060005A3 RID: 1443 RVA: 0x000260F4 File Offset: 0x000242F4
		public static string IntToString(this int[] unicodes)
		{
			char[] array = new char[unicodes.Length];
			for (int i = 0; i < unicodes.Length; i++)
			{
				array[i] = (char)unicodes[i];
			}
			return new string(array);
		}

		// Token: 0x060005A4 RID: 1444 RVA: 0x00026128 File Offset: 0x00024328
		internal static string UintToString(this List<uint> unicodes)
		{
			char[] array = new char[unicodes.Count];
			for (int i = 0; i < unicodes.Count; i++)
			{
				array[i] = (char)unicodes[i];
			}
			return new string(array);
		}

		// Token: 0x060005A5 RID: 1445 RVA: 0x00026164 File Offset: 0x00024364
		public static string IntToString(this int[] unicodes, int start, int length)
		{
			if (start > unicodes.Length)
			{
				return string.Empty;
			}
			int num = Mathf.Min(start + length, unicodes.Length);
			char[] array = new char[num - start];
			int num2 = 0;
			for (int i = start; i < num; i++)
			{
				array[num2++] = (char)unicodes[i];
			}
			return new string(array);
		}

		// Token: 0x060005A6 RID: 1446 RVA: 0x000261B4 File Offset: 0x000243B4
		public static int FindInstanceID<T>(this List<T> list, T target) where T : global::UnityEngine.Object
		{
			int instanceID = target.GetInstanceID();
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i].GetInstanceID() == instanceID)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x060005A7 RID: 1447 RVA: 0x000261F5 File Offset: 0x000243F5
		public static bool Compare(this Color32 a, Color32 b)
		{
			return a.r == b.r && a.g == b.g && a.b == b.b && a.a == b.a;
		}

		// Token: 0x060005A8 RID: 1448 RVA: 0x00026231 File Offset: 0x00024431
		public static bool CompareRGB(this Color32 a, Color32 b)
		{
			return a.r == b.r && a.g == b.g && a.b == b.b;
		}

		// Token: 0x060005A9 RID: 1449 RVA: 0x0002625F File Offset: 0x0002445F
		public static bool Compare(this Color a, Color b)
		{
			return a.r == b.r && a.g == b.g && a.b == b.b && a.a == b.a;
		}

		// Token: 0x060005AA RID: 1450 RVA: 0x0002629B File Offset: 0x0002449B
		public static bool CompareRGB(this Color a, Color b)
		{
			return a.r == b.r && a.g == b.g && a.b == b.b;
		}

		// Token: 0x060005AB RID: 1451 RVA: 0x000262CC File Offset: 0x000244CC
		public static Color32 Multiply(this Color32 c1, Color32 c2)
		{
			byte b = (byte)((float)c1.r / 255f * ((float)c2.r / 255f) * 255f);
			byte b2 = (byte)((float)c1.g / 255f * ((float)c2.g / 255f) * 255f);
			byte b3 = (byte)((float)c1.b / 255f * ((float)c2.b / 255f) * 255f);
			byte b4 = (byte)((float)c1.a / 255f * ((float)c2.a / 255f) * 255f);
			return new Color32(b, b2, b3, b4);
		}

		// Token: 0x060005AC RID: 1452 RVA: 0x0002636C File Offset: 0x0002456C
		public static Color32 Tint(this Color32 c1, Color32 c2)
		{
			byte b = (byte)((float)c1.r / 255f * ((float)c2.r / 255f) * 255f);
			byte b2 = (byte)((float)c1.g / 255f * ((float)c2.g / 255f) * 255f);
			byte b3 = (byte)((float)c1.b / 255f * ((float)c2.b / 255f) * 255f);
			byte b4 = (byte)((float)c1.a / 255f * ((float)c2.a / 255f) * 255f);
			return new Color32(b, b2, b3, b4);
		}

		// Token: 0x060005AD RID: 1453 RVA: 0x0002640C File Offset: 0x0002460C
		public static Color32 Tint(this Color32 c1, float tint)
		{
			byte b = (byte)Mathf.Clamp((float)c1.r / 255f * tint * 255f, 0f, 255f);
			byte b2 = (byte)Mathf.Clamp((float)c1.g / 255f * tint * 255f, 0f, 255f);
			byte b3 = (byte)Mathf.Clamp((float)c1.b / 255f * tint * 255f, 0f, 255f);
			byte b4 = (byte)Mathf.Clamp((float)c1.a / 255f * tint * 255f, 0f, 255f);
			return new Color32(b, b2, b3, b4);
		}

		// Token: 0x060005AE RID: 1454 RVA: 0x000264B8 File Offset: 0x000246B8
		internal static Color32 GammaToLinear(this Color32 c)
		{
			return new Color32(TMPro_ExtensionMethods.GammaToLinear(c.r), TMPro_ExtensionMethods.GammaToLinear(c.g), TMPro_ExtensionMethods.GammaToLinear(c.b), c.a);
		}

		// Token: 0x060005AF RID: 1455 RVA: 0x000264E8 File Offset: 0x000246E8
		private static byte GammaToLinear(byte value)
		{
			float num = (float)value / 255f;
			if (num <= 0.04045f)
			{
				return (byte)(num / 12.92f * 255f);
			}
			if (num < 1f)
			{
				return (byte)(Mathf.Pow((num + 0.055f) / 1.055f, 2.4f) * 255f);
			}
			if (num == 1f)
			{
				return byte.MaxValue;
			}
			return (byte)(Mathf.Pow(num, 2.2f) * 255f);
		}

		// Token: 0x060005B0 RID: 1456 RVA: 0x0002655C File Offset: 0x0002475C
		public static Color MinAlpha(this Color c1, Color c2)
		{
			float num = ((c1.a < c2.a) ? c1.a : c2.a);
			return new Color(c1.r, c1.g, c1.b, num);
		}

		// Token: 0x060005B1 RID: 1457 RVA: 0x000265A0 File Offset: 0x000247A0
		public static bool Compare(this Vector3 v1, Vector3 v2, int accuracy)
		{
			bool flag = (int)(v1.x * (float)accuracy) == (int)(v2.x * (float)accuracy);
			bool flag2 = (int)(v1.y * (float)accuracy) == (int)(v2.y * (float)accuracy);
			bool flag3 = (int)(v1.z * (float)accuracy) == (int)(v2.z * (float)accuracy);
			return flag && flag2 && flag3;
		}

		// Token: 0x060005B2 RID: 1458 RVA: 0x000265F8 File Offset: 0x000247F8
		public static bool Compare(this Quaternion q1, Quaternion q2, int accuracy)
		{
			bool flag = (int)(q1.x * (float)accuracy) == (int)(q2.x * (float)accuracy);
			bool flag2 = (int)(q1.y * (float)accuracy) == (int)(q2.y * (float)accuracy);
			bool flag3 = (int)(q1.z * (float)accuracy) == (int)(q2.z * (float)accuracy);
			bool flag4 = (int)(q1.w * (float)accuracy) == (int)(q2.w * (float)accuracy);
			return flag && flag2 && flag3 && flag4;
		}
	}
}
