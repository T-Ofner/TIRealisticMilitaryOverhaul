using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;

namespace MonoMod.Utils.Cil
{
	// Token: 0x020008D2 RID: 2258
	[NullableContext(1)]
	[Nullable(0)]
	internal static class ILGeneratorShimExt
	{
		// Token: 0x06002EF8 RID: 12024 RVA: 0x000A2664 File Offset: 0x000A0864
		static ILGeneratorShimExt()
		{
			foreach (MethodInfo methodInfo in typeof(ILGenerator).GetMethods())
			{
				if (!(methodInfo.Name != "Emit"))
				{
					ParameterInfo[] parameters = methodInfo.GetParameters();
					if (parameters.Length == 2 && !(parameters[0].ParameterType != typeof(OpCode)))
					{
						ILGeneratorShimExt._Emitters[parameters[1].ParameterType] = methodInfo;
					}
				}
			}
			foreach (MethodInfo methodInfo2 in typeof(ILGeneratorShim).GetMethods())
			{
				if (!(methodInfo2.Name != "Emit"))
				{
					ParameterInfo[] parameters2 = methodInfo2.GetParameters();
					if (parameters2.Length == 2 && !(parameters2[0].ParameterType != typeof(OpCode)))
					{
						ILGeneratorShimExt._EmittersShim[parameters2[1].ParameterType] = methodInfo2;
					}
				}
			}
		}

		// Token: 0x06002EF9 RID: 12025 RVA: 0x000A2767 File Offset: 0x000A0967
		public static ILGeneratorShim GetProxiedShim(this ILGenerator il)
		{
			FieldInfo field = Helpers.ThrowIfNull<ILGenerator>(il, "il").GetType().GetField("Target", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			return (ILGeneratorShim)((field != null) ? field.GetValue(il) : null);
		}

		// Token: 0x06002EFA RID: 12026 RVA: 0x000A2797 File Offset: 0x000A0997
		public static T GetProxiedShim<[Nullable(0)] T>(this ILGenerator il) where T : ILGeneratorShim
		{
			return (T)((object)il.GetProxiedShim());
		}

		// Token: 0x06002EFB RID: 12027 RVA: 0x000A27A4 File Offset: 0x000A09A4
		[return: Nullable(2)]
		public static object DynEmit(this ILGenerator il, OpCode opcode, object operand)
		{
			return il.DynEmit(new object[] { opcode, operand });
		}

		// Token: 0x06002EFC RID: 12028 RVA: 0x000A27C0 File Offset: 0x000A09C0
		[return: Nullable(2)]
		public static object DynEmit(this ILGenerator il, object[] emitArgs)
		{
			Helpers.ThrowIfArgumentNull<object[]>(emitArgs, "emitArgs");
			Type operandType = emitArgs[1].GetType();
			object obj = il.GetProxiedShim() ?? il;
			Dictionary<Type, MethodInfo> dictionary = ((obj is ILGeneratorShim) ? ILGeneratorShimExt._EmittersShim : ILGeneratorShimExt._Emitters);
			MethodInfo value;
			if (!dictionary.TryGetValue(operandType, out value))
			{
				value = dictionary.FirstOrDefault<KeyValuePair<Type, MethodInfo>>((KeyValuePair<Type, MethodInfo> kvp) => kvp.Key.IsAssignableFrom(operandType)).Value;
			}
			if (value == null)
			{
				throw new InvalidOperationException("Unexpected unemittable operand type " + operandType.FullName);
			}
			return value.Invoke(obj, emitArgs);
		}

		// Token: 0x04003B32 RID: 15154
		private static readonly Dictionary<Type, MethodInfo> _Emitters = new Dictionary<Type, MethodInfo>();

		// Token: 0x04003B33 RID: 15155
		private static readonly Dictionary<Type, MethodInfo> _EmittersShim = new Dictionary<Type, MethodInfo>();
	}
}
