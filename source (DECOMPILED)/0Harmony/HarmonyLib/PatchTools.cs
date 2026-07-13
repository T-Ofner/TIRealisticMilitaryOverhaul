using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using MonoMod.Core;
using MonoMod.Utils;

namespace HarmonyLib
{
	// Token: 0x02000041 RID: 65
	internal static class PatchTools
	{
		// Token: 0x06000146 RID: 326 RVA: 0x0000AD0C File Offset: 0x00008F0C
		internal static void DetourMethod(MethodBase method, MethodBase replacement)
		{
			Dictionary<MethodBase, ICoreDetour> dictionary = PatchTools.detours;
			lock (dictionary)
			{
				ICoreDetour coreDetour;
				if (PatchTools.detours.TryGetValue(method, out coreDetour))
				{
					coreDetour.Dispose();
				}
				PatchTools.detours[method] = DetourFactory.Current.CreateDetour(method, replacement, true);
			}
		}

		// Token: 0x06000147 RID: 327 RVA: 0x0000AD74 File Offset: 0x00008F74
		private static Assembly GetExecutingAssemblyReplacement()
		{
			StackFrame[] frames = new StackTrace().GetFrames();
			StackFrame stackFrame = ((frames != null) ? frames.Skip<StackFrame>(1).FirstOrDefault<StackFrame>() : null);
			if (stackFrame != null)
			{
				MethodBase methodFromStackframe = Harmony.GetMethodFromStackframe(stackFrame);
				if (methodFromStackframe != null)
				{
					return methodFromStackframe.Module.Assembly;
				}
			}
			return Assembly.GetExecutingAssembly();
		}

		// Token: 0x06000148 RID: 328 RVA: 0x0000ADBD File Offset: 0x00008FBD
		internal static IEnumerable<CodeInstruction> GetExecutingAssemblyTranspiler(IEnumerable<CodeInstruction> instructions)
		{
			return instructions.MethodReplacer(PatchTools.m_GetExecutingAssembly, PatchTools.m_GetExecutingAssemblyReplacement);
		}

		// Token: 0x06000149 RID: 329 RVA: 0x0000ADD0 File Offset: 0x00008FD0
		public static MethodInfo CreateMethod(string name, Type returnType, List<KeyValuePair<string, Type>> parameters, Action<ILGenerator> generator)
		{
			Type[] array = parameters.Select<KeyValuePair<string, Type>, Type>((KeyValuePair<string, Type> p) => p.Value).ToArray<Type>();
			if (AccessTools.IsMonoRuntime && !Tools.isWindows)
			{
				AssemblyName assemblyName = new AssemblyName("TempAssembly");
				AssemblyBuilder assemblyBuilder = AssemblyBuilder.DefineDynamicAssembly(assemblyName, AssemblyBuilderAccess.Run);
				ModuleBuilder moduleBuilder = assemblyBuilder.DefineDynamicModule("TempModule");
				TypeBuilder typeBuilder = moduleBuilder.DefineType("TempType", TypeAttributes.Public);
				MethodBuilder methodBuilder = typeBuilder.DefineMethod(name, MethodAttributes.FamANDAssem | MethodAttributes.Family | MethodAttributes.Static, returnType, array);
				for (int i = 0; i < parameters.Count; i++)
				{
					methodBuilder.DefineParameter(i + 1, ParameterAttributes.None, parameters[i].Key);
				}
				generator(methodBuilder.GetILGenerator());
				Type type = typeBuilder.CreateType();
				return type.GetMethod(name, BindingFlags.Static | BindingFlags.Public);
			}
			DynamicMethodDefinition dynamicMethodDefinition = new DynamicMethodDefinition(name, returnType, array);
			for (int j = 0; j < parameters.Count; j++)
			{
				dynamicMethodDefinition.Definition.Parameters[j].Name = parameters[j].Key;
			}
			generator(dynamicMethodDefinition.GetILGenerator());
			return dynamicMethodDefinition.Generate();
		}

		// Token: 0x0600014A RID: 330 RVA: 0x0000AF08 File Offset: 0x00009108
		internal static MethodInfo GetPatchMethod(Type patchType, string attributeName)
		{
			Func<object, bool> <>9__1;
			MethodInfo methodInfo = patchType.GetMethods(AccessTools.all).FirstOrDefault<MethodInfo>(delegate(MethodInfo m)
			{
				IEnumerable<object> customAttributes = m.GetCustomAttributes(true);
				Func<object, bool> func;
				if ((func = <>9__1) == null)
				{
					func = (<>9__1 = (object a) => a.GetType().FullName == attributeName);
				}
				return customAttributes.Any<object>(func);
			});
			if (methodInfo == null)
			{
				string text = attributeName.Replace("HarmonyLib.Harmony", "");
				methodInfo = patchType.GetMethod(text, AccessTools.all);
			}
			return methodInfo;
		}

		// Token: 0x0600014B RID: 331 RVA: 0x0000AF68 File Offset: 0x00009168
		internal static AssemblyBuilder DefineDynamicAssembly(string name)
		{
			AssemblyName assemblyName = new AssemblyName(name);
			return AppDomain.CurrentDomain.DefineDynamicAssembly(assemblyName, AssemblyBuilderAccess.Run);
		}

		// Token: 0x0600014C RID: 332 RVA: 0x0000AF88 File Offset: 0x00009188
		internal static List<AttributePatch> GetPatchMethods(Type type)
		{
			IEnumerable<MethodInfo> declaredMethods = AccessTools.GetDeclaredMethods(type);
			Func<MethodInfo, AttributePatch> func;
			if ((func = PatchTools.<>O.<0>__Create) == null)
			{
				func = (PatchTools.<>O.<0>__Create = new Func<MethodInfo, AttributePatch>(AttributePatch.Create));
			}
			return (from attributePatch in declaredMethods.Select<MethodInfo, AttributePatch>(func)
				where attributePatch != null
				select attributePatch).ToList<AttributePatch>();
		}

		// Token: 0x0600014D RID: 333 RVA: 0x0000AFE4 File Offset: 0x000091E4
		internal static MethodBase GetOriginalMethod(this HarmonyMethod attr)
		{
			try
			{
				MethodType? methodType = attr.methodType;
				if (methodType != null)
				{
					switch (methodType.GetValueOrDefault())
					{
					case MethodType.Normal:
						if (string.IsNullOrEmpty(attr.methodName))
						{
							return null;
						}
						return AccessTools.DeclaredMethod(attr.declaringType, attr.methodName, attr.argumentTypes, null);
					case MethodType.Getter:
						if (string.IsNullOrEmpty(attr.methodName))
						{
							return AccessTools.DeclaredIndexerGetter(attr.declaringType, attr.argumentTypes);
						}
						return AccessTools.DeclaredPropertyGetter(attr.declaringType, attr.methodName);
					case MethodType.Setter:
						if (string.IsNullOrEmpty(attr.methodName))
						{
							return AccessTools.DeclaredIndexerSetter(attr.declaringType, attr.argumentTypes);
						}
						return AccessTools.DeclaredPropertySetter(attr.declaringType, attr.methodName);
					case MethodType.Constructor:
						return AccessTools.DeclaredConstructor(attr.declaringType, attr.argumentTypes, false);
					case MethodType.StaticConstructor:
						return (from c in AccessTools.GetDeclaredConstructors(attr.declaringType, null)
							where c.IsStatic
							select c).FirstOrDefault<ConstructorInfo>();
					case MethodType.Enumerator:
					{
						if (string.IsNullOrEmpty(attr.methodName))
						{
							return null;
						}
						MethodInfo methodInfo = AccessTools.DeclaredMethod(attr.declaringType, attr.methodName, attr.argumentTypes, null);
						return AccessTools.EnumeratorMoveNext(methodInfo);
					}
					case MethodType.Async:
					{
						if (string.IsNullOrEmpty(attr.methodName))
						{
							return null;
						}
						MethodInfo methodInfo2 = AccessTools.DeclaredMethod(attr.declaringType, attr.methodName, attr.argumentTypes, null);
						return AccessTools.AsyncMoveNext(methodInfo2);
					}
					}
				}
			}
			catch (AmbiguousMatchException ex)
			{
				throw new HarmonyException("Ambiguous match for HarmonyMethod[" + attr.Description() + "]", ex.InnerException ?? ex);
			}
			return null;
		}

		// Token: 0x040000DD RID: 221
		private static readonly Dictionary<MethodBase, ICoreDetour> detours = new Dictionary<MethodBase, ICoreDetour>();

		// Token: 0x040000DE RID: 222
		internal static readonly string harmonyMethodFullName = typeof(HarmonyMethod).FullName;

		// Token: 0x040000DF RID: 223
		internal static readonly string harmonyAttributeFullName = typeof(HarmonyAttribute).FullName;

		// Token: 0x040000E0 RID: 224
		internal static readonly string harmonyPatchAllFullName = typeof(HarmonyPatchAll).FullName;

		// Token: 0x040000E1 RID: 225
		internal static readonly MethodInfo m_GetExecutingAssemblyReplacementTranspiler = SymbolExtensions.GetMethodInfo(Expression.Lambda<Action>(Expression.Call(null, methodof(PatchTools.GetExecutingAssemblyTranspiler(IEnumerable<CodeInstruction>)), new Expression[] { Expression.Constant(null, typeof(IEnumerable<CodeInstruction>)) }), Array.Empty<ParameterExpression>()));

		// Token: 0x040000E2 RID: 226
		internal static readonly MethodInfo m_GetExecutingAssembly = SymbolExtensions.GetMethodInfo(Expression.Lambda<Action>(Expression.Call(null, methodof(Assembly.GetExecutingAssembly()), Array.Empty<Expression>()), Array.Empty<ParameterExpression>()));

		// Token: 0x040000E3 RID: 227
		internal static readonly MethodInfo m_GetExecutingAssemblyReplacement = SymbolExtensions.GetMethodInfo(Expression.Lambda<Action>(Expression.Call(null, methodof(PatchTools.GetExecutingAssemblyReplacement()), Array.Empty<Expression>()), Array.Empty<ParameterExpression>()));

		// Token: 0x02000042 RID: 66
		[CompilerGenerated]
		private static class <>O
		{
			// Token: 0x040000E4 RID: 228
			public static Func<MethodInfo, AttributePatch> <0>__Create;
		}
	}
}
