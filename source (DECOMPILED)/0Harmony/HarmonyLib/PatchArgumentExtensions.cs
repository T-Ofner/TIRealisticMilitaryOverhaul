using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;

namespace HarmonyLib
{
	// Token: 0x02000030 RID: 48
	internal static class PatchArgumentExtensions
	{
		// Token: 0x06000104 RID: 260 RVA: 0x00009DF7 File Offset: 0x00007FF7
		private static IEnumerable<HarmonyArgument> AllHarmonyArguments(object[] attributes)
		{
			return attributes.Select<object, HarmonyArgument>(delegate(object attr)
			{
				if (attr.GetType().Name != "HarmonyArgument")
				{
					return null;
				}
				return AccessTools.MakeDeepCopy<HarmonyArgument>(attr);
			}).OfType<HarmonyArgument>();
		}

		// Token: 0x06000105 RID: 261 RVA: 0x00009E24 File Offset: 0x00008024
		internal static HarmonyArgument GetArgumentAttribute(this ParameterInfo parameter)
		{
			object[] customAttributes = parameter.GetCustomAttributes(true);
			return PatchArgumentExtensions.AllHarmonyArguments(customAttributes).FirstOrDefault<HarmonyArgument>();
		}

		// Token: 0x06000106 RID: 262 RVA: 0x00009E44 File Offset: 0x00008044
		internal static IEnumerable<HarmonyArgument> GetArgumentAttributes(this MethodInfo method)
		{
			object[] customAttributes = method.GetCustomAttributes(true);
			return PatchArgumentExtensions.AllHarmonyArguments(customAttributes);
		}

		// Token: 0x06000107 RID: 263 RVA: 0x00009E60 File Offset: 0x00008060
		internal static IEnumerable<HarmonyArgument> GetArgumentAttributes(this Type type)
		{
			object[] customAttributes = type.GetCustomAttributes(true);
			return PatchArgumentExtensions.AllHarmonyArguments(customAttributes);
		}

		// Token: 0x06000108 RID: 264 RVA: 0x00009E7C File Offset: 0x0000807C
		internal static string GetRealName(this IEnumerable<HarmonyArgument> attributes, string name, string[] originalParameterNames)
		{
			HarmonyArgument harmonyArgument = attributes.FirstOrDefault<HarmonyArgument>((HarmonyArgument p) => p.OriginalName == name);
			if (harmonyArgument == null)
			{
				return null;
			}
			if (!string.IsNullOrEmpty(harmonyArgument.NewName))
			{
				return harmonyArgument.NewName;
			}
			if (originalParameterNames != null && harmonyArgument.Index >= 0 && harmonyArgument.Index < originalParameterNames.Length)
			{
				return originalParameterNames[harmonyArgument.Index];
			}
			return null;
		}

		// Token: 0x06000109 RID: 265 RVA: 0x00009EE4 File Offset: 0x000080E4
		private static string GetRealParameterName(this MethodInfo method, string[] originalParameterNames, string name)
		{
			if (method == null || method is DynamicMethod)
			{
				return name;
			}
			string text = method.GetArgumentAttributes().GetRealName(name, originalParameterNames);
			if (text != null)
			{
				return text;
			}
			Type declaringType = method.DeclaringType;
			if (declaringType != null)
			{
				text = declaringType.GetArgumentAttributes().GetRealName(name, originalParameterNames);
				if (text != null)
				{
					return text;
				}
			}
			return name;
		}

		// Token: 0x0600010A RID: 266 RVA: 0x00009F30 File Offset: 0x00008130
		private static string GetRealParameterName(this ParameterInfo parameter, string[] originalParameterNames)
		{
			HarmonyArgument argumentAttribute = parameter.GetArgumentAttribute();
			if (argumentAttribute == null)
			{
				return null;
			}
			if (!string.IsNullOrEmpty(argumentAttribute.OriginalName))
			{
				return argumentAttribute.OriginalName;
			}
			if (argumentAttribute.Index >= 0 && argumentAttribute.Index < originalParameterNames.Length)
			{
				return originalParameterNames[argumentAttribute.Index];
			}
			return null;
		}

		// Token: 0x0600010B RID: 267 RVA: 0x00009F7C File Offset: 0x0000817C
		internal static int GetArgumentIndex(this MethodInfo patch, string[] originalParameterNames, ParameterInfo patchParam)
		{
			if (patch is DynamicMethod)
			{
				return Array.IndexOf<string>(originalParameterNames, patchParam.Name);
			}
			string text = patchParam.GetRealParameterName(originalParameterNames);
			if (text != null)
			{
				return Array.IndexOf<string>(originalParameterNames, text);
			}
			text = patch.GetRealParameterName(originalParameterNames, patchParam.Name);
			if (text != null)
			{
				return Array.IndexOf<string>(originalParameterNames, text);
			}
			return -1;
		}
	}
}
