using System;
using System.Reflection;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008C3 RID: 2243
	[AttributeUsage(AttributeTargets.Parameter, Inherited = false)]
	[ComVisible(true)]
	public sealed class OutAttribute : Attribute
	{
		// Token: 0x06005513 RID: 21779 RVA: 0x00128926 File Offset: 0x00126B26
		internal static Attribute GetCustomAttribute(RuntimeParameterInfo parameter)
		{
			if (!parameter.IsOut)
			{
				return null;
			}
			return new OutAttribute();
		}

		// Token: 0x06005514 RID: 21780 RVA: 0x00128937 File Offset: 0x00126B37
		internal static bool IsDefined(RuntimeParameterInfo parameter)
		{
			return parameter.IsOut;
		}
	}
}
