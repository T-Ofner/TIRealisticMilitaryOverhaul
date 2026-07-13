using System;
using System.Runtime.CompilerServices;

namespace System
{
	// Token: 0x02000464 RID: 1124
	internal static class TypeExtensions
	{
		// Token: 0x0600188D RID: 6285 RVA: 0x00051420 File Offset: 0x0004F620
		[NullableContext(1)]
		public static bool IsByRefLike(this Type type)
		{
			ThrowHelper.ThrowIfArgumentNull(type, ExceptionArgument.type);
			if (type == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.type);
			}
			object[] customAttributes = type.GetCustomAttributes(false);
			for (int i = 0; i < customAttributes.Length; i++)
			{
				if (customAttributes[i].GetType().FullName == "System.Runtime.CompilerServices.IsByRefLikeAttribute")
				{
					return true;
				}
			}
			return false;
		}
	}
}
