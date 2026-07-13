using System;
using System.Collections.Generic;
using System.Linq;

namespace FullSerializer
{
	// Token: 0x02000455 RID: 1109
	public static class fsTypeExtensions
	{
		// Token: 0x06001759 RID: 5977 RVA: 0x00079773 File Offset: 0x00077973
		public static string CSharpName(this Type type)
		{
			return type.CSharpName(false);
		}

		// Token: 0x0600175A RID: 5978 RVA: 0x0007977C File Offset: 0x0007797C
		public static string CSharpName(this Type type, bool includeNamespace, bool ensureSafeDeclarationName)
		{
			string text = type.CSharpName(includeNamespace);
			if (ensureSafeDeclarationName)
			{
				text = text.Replace('>', '_').Replace('<', '_').Replace('.', '_')
					.Replace(',', '_');
			}
			return text;
		}

		// Token: 0x0600175B RID: 5979 RVA: 0x000797BC File Offset: 0x000779BC
		public static string CSharpName(this Type type, bool includeNamespace)
		{
			if (type == typeof(void))
			{
				return "void";
			}
			if (type == typeof(int))
			{
				return "int";
			}
			if (type == typeof(float))
			{
				return "float";
			}
			if (type == typeof(bool))
			{
				return "bool";
			}
			if (type == typeof(double))
			{
				return "double";
			}
			if (type == typeof(string))
			{
				return "string";
			}
			if (type.IsGenericParameter)
			{
				return type.ToString();
			}
			string text = "";
			IEnumerable<Type> enumerable = type.GetGenericArguments();
			if (type.IsNested)
			{
				text = text + type.DeclaringType.CSharpName() + ".";
				if (type.DeclaringType.GetGenericArguments().Length != 0)
				{
					enumerable = enumerable.Skip<Type>(type.DeclaringType.GetGenericArguments().Length);
				}
			}
			if (!enumerable.Any<Type>())
			{
				text += type.Name;
			}
			else
			{
				int num = type.Name.IndexOf('`');
				if (num > 0)
				{
					text += type.Name.Substring(0, num);
				}
				text = text + "<" + string.Join(",", enumerable.Select<Type, string>((Type t) => t.CSharpName(includeNamespace)).ToArray<string>()) + ">";
			}
			if (includeNamespace && type.Namespace != null)
			{
				text = type.Namespace + "." + text;
			}
			return text;
		}
	}
}
