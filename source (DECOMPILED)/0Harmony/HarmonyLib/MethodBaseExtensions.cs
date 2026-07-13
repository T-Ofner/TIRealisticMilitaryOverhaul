using System;
using System.Reflection;

namespace HarmonyLib
{
	// Token: 0x020001A9 RID: 425
	public static class MethodBaseExtensions
	{
		// Token: 0x06000728 RID: 1832 RVA: 0x000174CC File Offset: 0x000156CC
		public static bool HasMethodBody(this MethodBase member)
		{
			MethodBody methodBody = member.GetMethodBody();
			int? num;
			if (methodBody == null)
			{
				num = null;
			}
			else
			{
				byte[] ilasByteArray = methodBody.GetILAsByteArray();
				num = ((ilasByteArray != null) ? new int?(ilasByteArray.Length) : null);
			}
			int? num2 = num;
			return num2.GetValueOrDefault() > 0;
		}
	}
}
