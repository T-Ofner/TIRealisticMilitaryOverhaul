using System;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using Mono.Cecil.Cil;
using MonoMod.Utils;

namespace MonoMod.Cil
{
	// Token: 0x020007FE RID: 2046
	internal static class FastDelegateInvokers
	{
		// Token: 0x060026C7 RID: 9927 RVA: 0x00086EE4 File Offset: 0x000850E4
		[GetFastDelegateInvokersArray(16)]
		[return: Nullable(new byte[] { 1, 0, 1, 1 })]
		private static ValueTuple<MethodInfo, Type>[] GetInvokers()
		{
			return new ValueTuple<MethodInfo, Type>[]
			{
				new ValueTuple<MethodInfo, Type>(typeof(FastDelegateInvokers).GetMethod("InvokeVoidVal1", BindingFlags.Static | BindingFlags.NonPublic), typeof(FastDelegateInvokers.VoidVal1<>)),
				new ValueTuple<MethodInfo, Type>(typeof(FastDelegateInvokers).GetMethod("InvokeTypeVal1", BindingFlags.Static | BindingFlags.NonPublic), typeof(FastDelegateInvokers.TypeVal1<, >)),
				new ValueTuple<MethodInfo, Type>(typeof(FastDelegateInvokers).GetMethod("InvokeVoidRef1", BindingFlags.Static | BindingFlags.NonPublic), typeof(FastDelegateInvokers.VoidRef1<>)),
				new ValueTuple<MethodInfo, Type>(typeof(FastDelegateInvokers).GetMethod("InvokeTypeRef1", BindingFlags.Static | BindingFlags.NonPublic), typeof(FastDelegateInvokers.TypeRef1<, >)),
				new ValueTuple<MethodInfo, Type>(typeof(FastDelegateInvokers).GetMethod("InvokeVoidVal2", BindingFlags.Static | BindingFlags.NonPublic), typeof(FastDelegateInvokers.VoidVal2<, >)),
				new ValueTuple<MethodInfo, Type>(typeof(FastDelegateInvokers).GetMethod("InvokeTypeVal2", BindingFlags.Static | BindingFlags.NonPublic), typeof(FastDelegateInvokers.TypeVal2<, , >)),
				new ValueTuple<MethodInfo, Type>(typeof(FastDelegateInvokers).GetMethod("InvokeVoidRef2", BindingFlags.Static | BindingFlags.NonPublic), typeof(FastDelegateInvokers.VoidRef2<, >)),
				new ValueTuple<MethodInfo, Type>(typeof(FastDelegateInvokers).GetMethod("InvokeTypeRef2", BindingFlags.Static | BindingFlags.NonPublic), typeof(FastDelegateInvokers.TypeRef2<, , >)),
				new ValueTuple<MethodInfo, Type>(typeof(FastDelegateInvokers).GetMethod("InvokeVoidVal3", BindingFlags.Static | BindingFlags.NonPublic), typeof(FastDelegateInvokers.VoidVal3<, , >)),
				new ValueTuple<MethodInfo, Type>(typeof(FastDelegateInvokers).GetMethod("InvokeTypeVal3", BindingFlags.Static | BindingFlags.NonPublic), typeof(FastDelegateInvokers.TypeVal3<, , , >)),
				new ValueTuple<MethodInfo, Type>(typeof(FastDelegateInvokers).GetMethod("InvokeVoidRef3", BindingFlags.Static | BindingFlags.NonPublic), typeof(FastDelegateInvokers.VoidRef3<, , >)),
				new ValueTuple<MethodInfo, Type>(typeof(FastDelegateInvokers).GetMethod("InvokeTypeRef3", BindingFlags.Static | BindingFlags.NonPublic), typeof(FastDelegateInvokers.TypeRef3<, , , >)),
				new ValueTuple<MethodInfo, Type>(typeof(FastDelegateInvokers).GetMethod("InvokeVoidVal4", BindingFlags.Static | BindingFlags.NonPublic), typeof(FastDelegateInvokers.VoidVal4<, , , >)),
				new ValueTuple<MethodInfo, Type>(typeof(FastDelegateInvokers).GetMethod("InvokeTypeVal4", BindingFlags.Static | BindingFlags.NonPublic), typeof(FastDelegateInvokers.TypeVal4<, , , , >)),
				new ValueTuple<MethodInfo, Type>(typeof(FastDelegateInvokers).GetMethod("InvokeVoidRef4", BindingFlags.Static | BindingFlags.NonPublic), typeof(FastDelegateInvokers.VoidRef4<, , , >)),
				new ValueTuple<MethodInfo, Type>(typeof(FastDelegateInvokers).GetMethod("InvokeTypeRef4", BindingFlags.Static | BindingFlags.NonPublic), typeof(FastDelegateInvokers.TypeRef4<, , , , >)),
				new ValueTuple<MethodInfo, Type>(typeof(FastDelegateInvokers).GetMethod("InvokeVoidVal5", BindingFlags.Static | BindingFlags.NonPublic), typeof(FastDelegateInvokers.VoidVal5<, , , , >)),
				new ValueTuple<MethodInfo, Type>(typeof(FastDelegateInvokers).GetMethod("InvokeTypeVal5", BindingFlags.Static | BindingFlags.NonPublic), typeof(FastDelegateInvokers.TypeVal5<, , , , , >)),
				new ValueTuple<MethodInfo, Type>(typeof(FastDelegateInvokers).GetMethod("InvokeVoidRef5", BindingFlags.Static | BindingFlags.NonPublic), typeof(FastDelegateInvokers.VoidRef5<, , , , >)),
				new ValueTuple<MethodInfo, Type>(typeof(FastDelegateInvokers).GetMethod("InvokeTypeRef5", BindingFlags.Static | BindingFlags.NonPublic), typeof(FastDelegateInvokers.TypeRef5<, , , , , >)),
				new ValueTuple<MethodInfo, Type>(typeof(FastDelegateInvokers).GetMethod("InvokeVoidVal6", BindingFlags.Static | BindingFlags.NonPublic), typeof(FastDelegateInvokers.VoidVal6<, , , , , >)),
				new ValueTuple<MethodInfo, Type>(typeof(FastDelegateInvokers).GetMethod("InvokeTypeVal6", BindingFlags.Static | BindingFlags.NonPublic), typeof(FastDelegateInvokers.TypeVal6<, , , , , , >)),
				new ValueTuple<MethodInfo, Type>(typeof(FastDelegateInvokers).GetMethod("InvokeVoidRef6", BindingFlags.Static | BindingFlags.NonPublic), typeof(FastDelegateInvokers.VoidRef6<, , , , , >)),
				new ValueTuple<MethodInfo, Type>(typeof(FastDelegateInvokers).GetMethod("InvokeTypeRef6", BindingFlags.Static | BindingFlags.NonPublic), typeof(FastDelegateInvokers.TypeRef6<, , , , , , >)),
				new ValueTuple<MethodInfo, Type>(typeof(FastDelegateInvokers).GetMethod("InvokeVoidVal7", BindingFlags.Static | BindingFlags.NonPublic), typeof(FastDelegateInvokers.VoidVal7<, , , , , , >)),
				new ValueTuple<MethodInfo, Type>(typeof(FastDelegateInvokers).GetMethod("InvokeTypeVal7", BindingFlags.Static | BindingFlags.NonPublic), typeof(FastDelegateInvokers.TypeVal7<, , , , , , , >)),
				new ValueTuple<MethodInfo, Type>(typeof(FastDelegateInvokers).GetMethod("InvokeVoidRef7", BindingFlags.Static | BindingFlags.NonPublic), typeof(FastDelegateInvokers.VoidRef7<, , , , , , >)),
				new ValueTuple<MethodInfo, Type>(typeof(FastDelegateInvokers).GetMethod("InvokeTypeRef7", BindingFlags.Static | BindingFlags.NonPublic), typeof(FastDelegateInvokers.TypeRef7<, , , , , , , >)),
				new ValueTuple<MethodInfo, Type>(typeof(FastDelegateInvokers).GetMethod("InvokeVoidVal8", BindingFlags.Static | BindingFlags.NonPublic), typeof(FastDelegateInvokers.VoidVal8<, , , , , , , >)),
				new ValueTuple<MethodInfo, Type>(typeof(FastDelegateInvokers).GetMethod("InvokeTypeVal8", BindingFlags.Static | BindingFlags.NonPublic), typeof(FastDelegateInvokers.TypeVal8<, , , , , , , , >)),
				new ValueTuple<MethodInfo, Type>(typeof(FastDelegateInvokers).GetMethod("InvokeVoidRef8", BindingFlags.Static | BindingFlags.NonPublic), typeof(FastDelegateInvokers.VoidRef8<, , , , , , , >)),
				new ValueTuple<MethodInfo, Type>(typeof(FastDelegateInvokers).GetMethod("InvokeTypeRef8", BindingFlags.Static | BindingFlags.NonPublic), typeof(FastDelegateInvokers.TypeRef8<, , , , , , , , >)),
				new ValueTuple<MethodInfo, Type>(typeof(FastDelegateInvokers).GetMethod("InvokeVoidVal9", BindingFlags.Static | BindingFlags.NonPublic), typeof(FastDelegateInvokers.VoidVal9<, , , , , , , , >)),
				new ValueTuple<MethodInfo, Type>(typeof(FastDelegateInvokers).GetMethod("InvokeTypeVal9", BindingFlags.Static | BindingFlags.NonPublic), typeof(FastDelegateInvokers.TypeVal9<, , , , , , , , , >)),
				new ValueTuple<MethodInfo, Type>(typeof(FastDelegateInvokers).GetMethod("InvokeVoidRef9", BindingFlags.Static | BindingFlags.NonPublic), typeof(FastDelegateInvokers.VoidRef9<, , , , , , , , >)),
				new ValueTuple<MethodInfo, Type>(typeof(FastDelegateInvokers).GetMethod("InvokeTypeRef9", BindingFlags.Static | BindingFlags.NonPublic), typeof(FastDelegateInvokers.TypeRef9<, , , , , , , , , >)),
				new ValueTuple<MethodInfo, Type>(typeof(FastDelegateInvokers).GetMethod("InvokeVoidVal10", BindingFlags.Static | BindingFlags.NonPublic), typeof(FastDelegateInvokers.VoidVal10<, , , , , , , , , >)),
				new ValueTuple<MethodInfo, Type>(typeof(FastDelegateInvokers).GetMethod("InvokeTypeVal10", BindingFlags.Static | BindingFlags.NonPublic), typeof(FastDelegateInvokers.TypeVal10<, , , , , , , , , , >)),
				new ValueTuple<MethodInfo, Type>(typeof(FastDelegateInvokers).GetMethod("InvokeVoidRef10", BindingFlags.Static | BindingFlags.NonPublic), typeof(FastDelegateInvokers.VoidRef10<, , , , , , , , , >)),
				new ValueTuple<MethodInfo, Type>(typeof(FastDelegateInvokers).GetMethod("InvokeTypeRef10", BindingFlags.Static | BindingFlags.NonPublic), typeof(FastDelegateInvokers.TypeRef10<, , , , , , , , , , >)),
				new ValueTuple<MethodInfo, Type>(typeof(FastDelegateInvokers).GetMethod("InvokeVoidVal11", BindingFlags.Static | BindingFlags.NonPublic), typeof(FastDelegateInvokers.VoidVal11<, , , , , , , , , , >)),
				new ValueTuple<MethodInfo, Type>(typeof(FastDelegateInvokers).GetMethod("InvokeTypeVal11", BindingFlags.Static | BindingFlags.NonPublic), typeof(FastDelegateInvokers.TypeVal11<, , , , , , , , , , , >)),
				new ValueTuple<MethodInfo, Type>(typeof(FastDelegateInvokers).GetMethod("InvokeVoidRef11", BindingFlags.Static | BindingFlags.NonPublic), typeof(FastDelegateInvokers.VoidRef11<, , , , , , , , , , >)),
				new ValueTuple<MethodInfo, Type>(typeof(FastDelegateInvokers).GetMethod("InvokeTypeRef11", BindingFlags.Static | BindingFlags.NonPublic), typeof(FastDelegateInvokers.TypeRef11<, , , , , , , , , , , >)),
				new ValueTuple<MethodInfo, Type>(typeof(FastDelegateInvokers).GetMethod("InvokeVoidVal12", BindingFlags.Static | BindingFlags.NonPublic), typeof(FastDelegateInvokers.VoidVal12<, , , , , , , , , , , >)),
				new ValueTuple<MethodInfo, Type>(typeof(FastDelegateInvokers).GetMethod("InvokeTypeVal12", BindingFlags.Static | BindingFlags.NonPublic), typeof(FastDelegateInvokers.TypeVal12<, , , , , , , , , , , , >)),
				new ValueTuple<MethodInfo, Type>(typeof(FastDelegateInvokers).GetMethod("InvokeVoidRef12", BindingFlags.Static | BindingFlags.NonPublic), typeof(FastDelegateInvokers.VoidRef12<, , , , , , , , , , , >)),
				new ValueTuple<MethodInfo, Type>(typeof(FastDelegateInvokers).GetMethod("InvokeTypeRef12", BindingFlags.Static | BindingFlags.NonPublic), typeof(FastDelegateInvokers.TypeRef12<, , , , , , , , , , , , >)),
				new ValueTuple<MethodInfo, Type>(typeof(FastDelegateInvokers).GetMethod("InvokeVoidVal13", BindingFlags.Static | BindingFlags.NonPublic), typeof(FastDelegateInvokers.VoidVal13<, , , , , , , , , , , , >)),
				new ValueTuple<MethodInfo, Type>(typeof(FastDelegateInvokers).GetMethod("InvokeTypeVal13", BindingFlags.Static | BindingFlags.NonPublic), typeof(FastDelegateInvokers.TypeVal13<, , , , , , , , , , , , , >)),
				new ValueTuple<MethodInfo, Type>(typeof(FastDelegateInvokers).GetMethod("InvokeVoidRef13", BindingFlags.Static | BindingFlags.NonPublic), typeof(FastDelegateInvokers.VoidRef13<, , , , , , , , , , , , >)),
				new ValueTuple<MethodInfo, Type>(typeof(FastDelegateInvokers).GetMethod("InvokeTypeRef13", BindingFlags.Static | BindingFlags.NonPublic), typeof(FastDelegateInvokers.TypeRef13<, , , , , , , , , , , , , >)),
				new ValueTuple<MethodInfo, Type>(typeof(FastDelegateInvokers).GetMethod("InvokeVoidVal14", BindingFlags.Static | BindingFlags.NonPublic), typeof(FastDelegateInvokers.VoidVal14<, , , , , , , , , , , , , >)),
				new ValueTuple<MethodInfo, Type>(typeof(FastDelegateInvokers).GetMethod("InvokeTypeVal14", BindingFlags.Static | BindingFlags.NonPublic), typeof(FastDelegateInvokers.TypeVal14<, , , , , , , , , , , , , , >)),
				new ValueTuple<MethodInfo, Type>(typeof(FastDelegateInvokers).GetMethod("InvokeVoidRef14", BindingFlags.Static | BindingFlags.NonPublic), typeof(FastDelegateInvokers.VoidRef14<, , , , , , , , , , , , , >)),
				new ValueTuple<MethodInfo, Type>(typeof(FastDelegateInvokers).GetMethod("InvokeTypeRef14", BindingFlags.Static | BindingFlags.NonPublic), typeof(FastDelegateInvokers.TypeRef14<, , , , , , , , , , , , , , >)),
				new ValueTuple<MethodInfo, Type>(typeof(FastDelegateInvokers).GetMethod("InvokeVoidVal15", BindingFlags.Static | BindingFlags.NonPublic), typeof(FastDelegateInvokers.VoidVal15<, , , , , , , , , , , , , , >)),
				new ValueTuple<MethodInfo, Type>(typeof(FastDelegateInvokers).GetMethod("InvokeTypeVal15", BindingFlags.Static | BindingFlags.NonPublic), typeof(FastDelegateInvokers.TypeVal15<, , , , , , , , , , , , , , , >)),
				new ValueTuple<MethodInfo, Type>(typeof(FastDelegateInvokers).GetMethod("InvokeVoidRef15", BindingFlags.Static | BindingFlags.NonPublic), typeof(FastDelegateInvokers.VoidRef15<, , , , , , , , , , , , , , >)),
				new ValueTuple<MethodInfo, Type>(typeof(FastDelegateInvokers).GetMethod("InvokeTypeRef15", BindingFlags.Static | BindingFlags.NonPublic), typeof(FastDelegateInvokers.TypeRef15<, , , , , , , , , , , , , , , >)),
				new ValueTuple<MethodInfo, Type>(typeof(FastDelegateInvokers).GetMethod("InvokeVoidVal16", BindingFlags.Static | BindingFlags.NonPublic), typeof(FastDelegateInvokers.VoidVal16<, , , , , , , , , , , , , , , >)),
				new ValueTuple<MethodInfo, Type>(typeof(FastDelegateInvokers).GetMethod("InvokeTypeVal16", BindingFlags.Static | BindingFlags.NonPublic), typeof(FastDelegateInvokers.TypeVal16<, , , , , , , , , , , , , , , , >)),
				new ValueTuple<MethodInfo, Type>(typeof(FastDelegateInvokers).GetMethod("InvokeVoidRef16", BindingFlags.Static | BindingFlags.NonPublic), typeof(FastDelegateInvokers.VoidRef16<, , , , , , , , , , , , , , , >)),
				new ValueTuple<MethodInfo, Type>(typeof(FastDelegateInvokers).GetMethod("InvokeTypeRef16", BindingFlags.Static | BindingFlags.NonPublic), typeof(FastDelegateInvokers.TypeRef16<, , , , , , , , , , , , , , , , >))
			};
		}

		// Token: 0x060026C8 RID: 9928 RVA: 0x00087A30 File Offset: 0x00085C30
		[NullableContext(1)]
		[return: TupleElementNames(new string[] { "Invoker", "Delegate" })]
		[return: Nullable(new byte[] { 0, 1, 1 })]
		private static ValueTuple<MethodInfo, Type>? TryGetInvokerForSig(MethodSignature sig)
		{
			if (sig.ParameterCount == 0)
			{
				return null;
			}
			if (sig.ParameterCount > 16)
			{
				return null;
			}
			if (sig.ReturnType.IsByRef || sig.ReturnType.IsByRefLike())
			{
				return null;
			}
			if (sig.FirstParameter.IsByRefLike())
			{
				return null;
			}
			if (sig.Parameters.Skip<Type>(1).Any<Type>((Type t) => t.IsByRef || t.IsByRefLike()))
			{
				return null;
			}
			int num = 0;
			num |= (((sig.ReturnType != typeof(void)) > false) ? 1 : 0);
			num |= (sig.FirstParameter.IsByRef ? 2 : 0);
			num |= sig.ParameterCount - 1 << 2;
			ValueTuple<MethodInfo, Type> valueTuple = FastDelegateInvokers.invokers[num];
			MethodInfo item = valueTuple.Item1;
			Type item2 = valueTuple.Item2;
			Type[] array = new Type[sig.ParameterCount + (num & 1)];
			int num2 = 0;
			if ((num & 1) != 0)
			{
				array[num2++] = sig.ReturnType;
			}
			foreach (Type type in sig.Parameters)
			{
				if (type.IsByRef)
				{
					type = type.GetElementType();
				}
				array[num2++] = type;
			}
			Helpers.Assert(num2 == array.Length, null, "i == typeParams.Length");
			return new ValueTuple<MethodInfo, Type>?(new ValueTuple<MethodInfo, Type>(item.MakeGenericMethod(array), item2.MakeGenericType(array)));
		}

		// Token: 0x060026C9 RID: 9929 RVA: 0x00087BE4 File Offset: 0x00085DE4
		[NullableContext(1)]
		[return: TupleElementNames(new string[] { "Invoker", "Delegate" })]
		[return: Nullable(new byte[] { 0, 1, 1 })]
		public static ValueTuple<MethodInfo, Type>? GetDelegateInvoker(Type delegateType)
		{
			Helpers.ThrowIfArgumentNull<Type>(delegateType, "delegateType");
			if (!typeof(Delegate).IsAssignableFrom(delegateType))
			{
				throw new ArgumentException("Argument not a delegate type", "delegateType");
			}
			Tuple<MethodInfo, Type> value = FastDelegateInvokers.invokerCache.GetValue(delegateType, delegate(Type delegateType)
			{
				MethodInfo method = delegateType.GetMethod("Invoke");
				MethodSignature methodSignature = MethodSignature.ForMethod(method, true);
				if (methodSignature.ParameterCount == 0)
				{
					return new Tuple<MethodInfo, Type>(null, delegateType);
				}
				ValueTuple<MethodInfo, Type>? valueTuple = FastDelegateInvokers.TryGetInvokerForSig(methodSignature);
				if (valueTuple != null)
				{
					ValueTuple<MethodInfo, Type> valueOrDefault = valueTuple.GetValueOrDefault();
					return new Tuple<MethodInfo, Type>(valueOrDefault.Item1, valueOrDefault.Item2);
				}
				Type[] array = new Type[methodSignature.ParameterCount + 1];
				int i = 0;
				foreach (Type type in methodSignature.Parameters)
				{
					array[i++] = type;
				}
				array[methodSignature.ParameterCount] = delegateType;
				string text = "MMIL:Invoke<";
				Type declaringType = method.DeclaringType;
				Tuple<MethodInfo, Type> tuple;
				using (DynamicMethodDefinition dynamicMethodDefinition = new DynamicMethodDefinition(text + ((declaringType != null) ? declaringType.FullName : null) + ">", method.ReturnType, array))
				{
					ILProcessor ilprocessor = dynamicMethodDefinition.GetILProcessor();
					ilprocessor.Emit(OpCodes.Ldarg, methodSignature.ParameterCount);
					for (i = 0; i < methodSignature.ParameterCount; i++)
					{
						ilprocessor.Emit(OpCodes.Ldarg, i);
					}
					ilprocessor.Emit(OpCodes.Callvirt, method);
					ilprocessor.Emit(OpCodes.Ret);
					tuple = new Tuple<MethodInfo, Type>(dynamicMethodDefinition.Generate(), delegateType);
				}
				return tuple;
			});
			if (value.Item1 == null)
			{
				return null;
			}
			return new ValueTuple<MethodInfo, Type>?(new ValueTuple<MethodInfo, Type>(value.Item1, value.Item2));
		}

		// Token: 0x060026CA RID: 9930 RVA: 0x00087C71 File Offset: 0x00085E71
		private static void InvokeVoidVal1<T0>(T0 _0, FastDelegateInvokers.VoidVal1<T0> del)
		{
			Helpers.ThrowIfNull<FastDelegateInvokers.VoidVal1<T0>>(del, "del")(_0);
		}

		// Token: 0x060026CB RID: 9931 RVA: 0x00087C84 File Offset: 0x00085E84
		private static TResult InvokeTypeVal1<TResult, T0>(T0 _0, FastDelegateInvokers.TypeVal1<TResult, T0> del)
		{
			return Helpers.ThrowIfNull<FastDelegateInvokers.TypeVal1<TResult, T0>>(del, "del")(_0);
		}

		// Token: 0x060026CC RID: 9932 RVA: 0x00087C97 File Offset: 0x00085E97
		private static void InvokeVoidRef1<T0>(ref T0 _0, FastDelegateInvokers.VoidRef1<T0> del)
		{
			Helpers.ThrowIfNull<FastDelegateInvokers.VoidRef1<T0>>(del, "del")(ref _0);
		}

		// Token: 0x060026CD RID: 9933 RVA: 0x00087CAA File Offset: 0x00085EAA
		private static TResult InvokeTypeRef1<TResult, T0>(ref T0 _0, FastDelegateInvokers.TypeRef1<TResult, T0> del)
		{
			return Helpers.ThrowIfNull<FastDelegateInvokers.TypeRef1<TResult, T0>>(del, "del")(ref _0);
		}

		// Token: 0x060026CE RID: 9934 RVA: 0x00087CBD File Offset: 0x00085EBD
		private static void InvokeVoidVal2<T0, T1>(T0 _0, T1 _1, FastDelegateInvokers.VoidVal2<T0, T1> del)
		{
			Helpers.ThrowIfNull<FastDelegateInvokers.VoidVal2<T0, T1>>(del, "del")(_0, _1);
		}

		// Token: 0x060026CF RID: 9935 RVA: 0x00087CD1 File Offset: 0x00085ED1
		private static TResult InvokeTypeVal2<TResult, T0, T1>(T0 _0, T1 _1, FastDelegateInvokers.TypeVal2<TResult, T0, T1> del)
		{
			return Helpers.ThrowIfNull<FastDelegateInvokers.TypeVal2<TResult, T0, T1>>(del, "del")(_0, _1);
		}

		// Token: 0x060026D0 RID: 9936 RVA: 0x00087CE5 File Offset: 0x00085EE5
		private static void InvokeVoidRef2<T0, T1>(ref T0 _0, T1 _1, FastDelegateInvokers.VoidRef2<T0, T1> del)
		{
			Helpers.ThrowIfNull<FastDelegateInvokers.VoidRef2<T0, T1>>(del, "del")(ref _0, _1);
		}

		// Token: 0x060026D1 RID: 9937 RVA: 0x00087CF9 File Offset: 0x00085EF9
		private static TResult InvokeTypeRef2<TResult, T0, T1>(ref T0 _0, T1 _1, FastDelegateInvokers.TypeRef2<TResult, T0, T1> del)
		{
			return Helpers.ThrowIfNull<FastDelegateInvokers.TypeRef2<TResult, T0, T1>>(del, "del")(ref _0, _1);
		}

		// Token: 0x060026D2 RID: 9938 RVA: 0x00087D0D File Offset: 0x00085F0D
		private static void InvokeVoidVal3<T0, T1, T2>(T0 _0, T1 _1, T2 _2, FastDelegateInvokers.VoidVal3<T0, T1, T2> del)
		{
			Helpers.ThrowIfNull<FastDelegateInvokers.VoidVal3<T0, T1, T2>>(del, "del")(_0, _1, _2);
		}

		// Token: 0x060026D3 RID: 9939 RVA: 0x00087D22 File Offset: 0x00085F22
		private static TResult InvokeTypeVal3<TResult, T0, T1, T2>(T0 _0, T1 _1, T2 _2, FastDelegateInvokers.TypeVal3<TResult, T0, T1, T2> del)
		{
			return Helpers.ThrowIfNull<FastDelegateInvokers.TypeVal3<TResult, T0, T1, T2>>(del, "del")(_0, _1, _2);
		}

		// Token: 0x060026D4 RID: 9940 RVA: 0x00087D37 File Offset: 0x00085F37
		private static void InvokeVoidRef3<T0, T1, T2>(ref T0 _0, T1 _1, T2 _2, FastDelegateInvokers.VoidRef3<T0, T1, T2> del)
		{
			Helpers.ThrowIfNull<FastDelegateInvokers.VoidRef3<T0, T1, T2>>(del, "del")(ref _0, _1, _2);
		}

		// Token: 0x060026D5 RID: 9941 RVA: 0x00087D4C File Offset: 0x00085F4C
		private static TResult InvokeTypeRef3<TResult, T0, T1, T2>(ref T0 _0, T1 _1, T2 _2, FastDelegateInvokers.TypeRef3<TResult, T0, T1, T2> del)
		{
			return Helpers.ThrowIfNull<FastDelegateInvokers.TypeRef3<TResult, T0, T1, T2>>(del, "del")(ref _0, _1, _2);
		}

		// Token: 0x060026D6 RID: 9942 RVA: 0x00087D61 File Offset: 0x00085F61
		private static void InvokeVoidVal4<T0, T1, T2, T3>(T0 _0, T1 _1, T2 _2, T3 _3, FastDelegateInvokers.VoidVal4<T0, T1, T2, T3> del)
		{
			Helpers.ThrowIfNull<FastDelegateInvokers.VoidVal4<T0, T1, T2, T3>>(del, "del")(_0, _1, _2, _3);
		}

		// Token: 0x060026D7 RID: 9943 RVA: 0x00087D78 File Offset: 0x00085F78
		private static TResult InvokeTypeVal4<TResult, T0, T1, T2, T3>(T0 _0, T1 _1, T2 _2, T3 _3, FastDelegateInvokers.TypeVal4<TResult, T0, T1, T2, T3> del)
		{
			return Helpers.ThrowIfNull<FastDelegateInvokers.TypeVal4<TResult, T0, T1, T2, T3>>(del, "del")(_0, _1, _2, _3);
		}

		// Token: 0x060026D8 RID: 9944 RVA: 0x00087D8F File Offset: 0x00085F8F
		private static void InvokeVoidRef4<T0, T1, T2, T3>(ref T0 _0, T1 _1, T2 _2, T3 _3, FastDelegateInvokers.VoidRef4<T0, T1, T2, T3> del)
		{
			Helpers.ThrowIfNull<FastDelegateInvokers.VoidRef4<T0, T1, T2, T3>>(del, "del")(ref _0, _1, _2, _3);
		}

		// Token: 0x060026D9 RID: 9945 RVA: 0x00087DA6 File Offset: 0x00085FA6
		private static TResult InvokeTypeRef4<TResult, T0, T1, T2, T3>(ref T0 _0, T1 _1, T2 _2, T3 _3, FastDelegateInvokers.TypeRef4<TResult, T0, T1, T2, T3> del)
		{
			return Helpers.ThrowIfNull<FastDelegateInvokers.TypeRef4<TResult, T0, T1, T2, T3>>(del, "del")(ref _0, _1, _2, _3);
		}

		// Token: 0x060026DA RID: 9946 RVA: 0x00087DBD File Offset: 0x00085FBD
		private static void InvokeVoidVal5<T0, T1, T2, T3, T4>(T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, FastDelegateInvokers.VoidVal5<T0, T1, T2, T3, T4> del)
		{
			Helpers.ThrowIfNull<FastDelegateInvokers.VoidVal5<T0, T1, T2, T3, T4>>(del, "del")(_0, _1, _2, _3, _4);
		}

		// Token: 0x060026DB RID: 9947 RVA: 0x00087DD6 File Offset: 0x00085FD6
		private static TResult InvokeTypeVal5<TResult, T0, T1, T2, T3, T4>(T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, FastDelegateInvokers.TypeVal5<TResult, T0, T1, T2, T3, T4> del)
		{
			return Helpers.ThrowIfNull<FastDelegateInvokers.TypeVal5<TResult, T0, T1, T2, T3, T4>>(del, "del")(_0, _1, _2, _3, _4);
		}

		// Token: 0x060026DC RID: 9948 RVA: 0x00087DEF File Offset: 0x00085FEF
		private static void InvokeVoidRef5<T0, T1, T2, T3, T4>(ref T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, FastDelegateInvokers.VoidRef5<T0, T1, T2, T3, T4> del)
		{
			Helpers.ThrowIfNull<FastDelegateInvokers.VoidRef5<T0, T1, T2, T3, T4>>(del, "del")(ref _0, _1, _2, _3, _4);
		}

		// Token: 0x060026DD RID: 9949 RVA: 0x00087E08 File Offset: 0x00086008
		private static TResult InvokeTypeRef5<TResult, T0, T1, T2, T3, T4>(ref T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, FastDelegateInvokers.TypeRef5<TResult, T0, T1, T2, T3, T4> del)
		{
			return Helpers.ThrowIfNull<FastDelegateInvokers.TypeRef5<TResult, T0, T1, T2, T3, T4>>(del, "del")(ref _0, _1, _2, _3, _4);
		}

		// Token: 0x060026DE RID: 9950 RVA: 0x00087E21 File Offset: 0x00086021
		private static void InvokeVoidVal6<T0, T1, T2, T3, T4, T5>(T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, FastDelegateInvokers.VoidVal6<T0, T1, T2, T3, T4, T5> del)
		{
			Helpers.ThrowIfNull<FastDelegateInvokers.VoidVal6<T0, T1, T2, T3, T4, T5>>(del, "del")(_0, _1, _2, _3, _4, _5);
		}

		// Token: 0x060026DF RID: 9951 RVA: 0x00087E3C File Offset: 0x0008603C
		private static TResult InvokeTypeVal6<TResult, T0, T1, T2, T3, T4, T5>(T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, FastDelegateInvokers.TypeVal6<TResult, T0, T1, T2, T3, T4, T5> del)
		{
			return Helpers.ThrowIfNull<FastDelegateInvokers.TypeVal6<TResult, T0, T1, T2, T3, T4, T5>>(del, "del")(_0, _1, _2, _3, _4, _5);
		}

		// Token: 0x060026E0 RID: 9952 RVA: 0x00087E57 File Offset: 0x00086057
		private static void InvokeVoidRef6<T0, T1, T2, T3, T4, T5>(ref T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, FastDelegateInvokers.VoidRef6<T0, T1, T2, T3, T4, T5> del)
		{
			Helpers.ThrowIfNull<FastDelegateInvokers.VoidRef6<T0, T1, T2, T3, T4, T5>>(del, "del")(ref _0, _1, _2, _3, _4, _5);
		}

		// Token: 0x060026E1 RID: 9953 RVA: 0x00087E72 File Offset: 0x00086072
		private static TResult InvokeTypeRef6<TResult, T0, T1, T2, T3, T4, T5>(ref T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, FastDelegateInvokers.TypeRef6<TResult, T0, T1, T2, T3, T4, T5> del)
		{
			return Helpers.ThrowIfNull<FastDelegateInvokers.TypeRef6<TResult, T0, T1, T2, T3, T4, T5>>(del, "del")(ref _0, _1, _2, _3, _4, _5);
		}

		// Token: 0x060026E2 RID: 9954 RVA: 0x00087E8D File Offset: 0x0008608D
		private static void InvokeVoidVal7<T0, T1, T2, T3, T4, T5, T6>(T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, FastDelegateInvokers.VoidVal7<T0, T1, T2, T3, T4, T5, T6> del)
		{
			Helpers.ThrowIfNull<FastDelegateInvokers.VoidVal7<T0, T1, T2, T3, T4, T5, T6>>(del, "del")(_0, _1, _2, _3, _4, _5, _6);
		}

		// Token: 0x060026E3 RID: 9955 RVA: 0x00087EAA File Offset: 0x000860AA
		private static TResult InvokeTypeVal7<TResult, T0, T1, T2, T3, T4, T5, T6>(T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, FastDelegateInvokers.TypeVal7<TResult, T0, T1, T2, T3, T4, T5, T6> del)
		{
			return Helpers.ThrowIfNull<FastDelegateInvokers.TypeVal7<TResult, T0, T1, T2, T3, T4, T5, T6>>(del, "del")(_0, _1, _2, _3, _4, _5, _6);
		}

		// Token: 0x060026E4 RID: 9956 RVA: 0x00087EC7 File Offset: 0x000860C7
		private static void InvokeVoidRef7<T0, T1, T2, T3, T4, T5, T6>(ref T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, FastDelegateInvokers.VoidRef7<T0, T1, T2, T3, T4, T5, T6> del)
		{
			Helpers.ThrowIfNull<FastDelegateInvokers.VoidRef7<T0, T1, T2, T3, T4, T5, T6>>(del, "del")(ref _0, _1, _2, _3, _4, _5, _6);
		}

		// Token: 0x060026E5 RID: 9957 RVA: 0x00087EE4 File Offset: 0x000860E4
		private static TResult InvokeTypeRef7<TResult, T0, T1, T2, T3, T4, T5, T6>(ref T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, FastDelegateInvokers.TypeRef7<TResult, T0, T1, T2, T3, T4, T5, T6> del)
		{
			return Helpers.ThrowIfNull<FastDelegateInvokers.TypeRef7<TResult, T0, T1, T2, T3, T4, T5, T6>>(del, "del")(ref _0, _1, _2, _3, _4, _5, _6);
		}

		// Token: 0x060026E6 RID: 9958 RVA: 0x00087F04 File Offset: 0x00086104
		private static void InvokeVoidVal8<T0, T1, T2, T3, T4, T5, T6, T7>(T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, FastDelegateInvokers.VoidVal8<T0, T1, T2, T3, T4, T5, T6, T7> del)
		{
			Helpers.ThrowIfNull<FastDelegateInvokers.VoidVal8<T0, T1, T2, T3, T4, T5, T6, T7>>(del, "del")(_0, _1, _2, _3, _4, _5, _6, _7);
		}

		// Token: 0x060026E7 RID: 9959 RVA: 0x00087F30 File Offset: 0x00086130
		private static TResult InvokeTypeVal8<TResult, T0, T1, T2, T3, T4, T5, T6, T7>(T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, FastDelegateInvokers.TypeVal8<TResult, T0, T1, T2, T3, T4, T5, T6, T7> del)
		{
			return Helpers.ThrowIfNull<FastDelegateInvokers.TypeVal8<TResult, T0, T1, T2, T3, T4, T5, T6, T7>>(del, "del")(_0, _1, _2, _3, _4, _5, _6, _7);
		}

		// Token: 0x060026E8 RID: 9960 RVA: 0x00087F5C File Offset: 0x0008615C
		private static void InvokeVoidRef8<T0, T1, T2, T3, T4, T5, T6, T7>(ref T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, FastDelegateInvokers.VoidRef8<T0, T1, T2, T3, T4, T5, T6, T7> del)
		{
			Helpers.ThrowIfNull<FastDelegateInvokers.VoidRef8<T0, T1, T2, T3, T4, T5, T6, T7>>(del, "del")(ref _0, _1, _2, _3, _4, _5, _6, _7);
		}

		// Token: 0x060026E9 RID: 9961 RVA: 0x00087F88 File Offset: 0x00086188
		private static TResult InvokeTypeRef8<TResult, T0, T1, T2, T3, T4, T5, T6, T7>(ref T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, FastDelegateInvokers.TypeRef8<TResult, T0, T1, T2, T3, T4, T5, T6, T7> del)
		{
			return Helpers.ThrowIfNull<FastDelegateInvokers.TypeRef8<TResult, T0, T1, T2, T3, T4, T5, T6, T7>>(del, "del")(ref _0, _1, _2, _3, _4, _5, _6, _7);
		}

		// Token: 0x060026EA RID: 9962 RVA: 0x00087FB4 File Offset: 0x000861B4
		private static void InvokeVoidVal9<T0, T1, T2, T3, T4, T5, T6, T7, T8>(T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, T8 _8, FastDelegateInvokers.VoidVal9<T0, T1, T2, T3, T4, T5, T6, T7, T8> del)
		{
			Helpers.ThrowIfNull<FastDelegateInvokers.VoidVal9<T0, T1, T2, T3, T4, T5, T6, T7, T8>>(del, "del")(_0, _1, _2, _3, _4, _5, _6, _7, _8);
		}

		// Token: 0x060026EB RID: 9963 RVA: 0x00087FE0 File Offset: 0x000861E0
		private static TResult InvokeTypeVal9<TResult, T0, T1, T2, T3, T4, T5, T6, T7, T8>(T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, T8 _8, FastDelegateInvokers.TypeVal9<TResult, T0, T1, T2, T3, T4, T5, T6, T7, T8> del)
		{
			return Helpers.ThrowIfNull<FastDelegateInvokers.TypeVal9<TResult, T0, T1, T2, T3, T4, T5, T6, T7, T8>>(del, "del")(_0, _1, _2, _3, _4, _5, _6, _7, _8);
		}

		// Token: 0x060026EC RID: 9964 RVA: 0x0008800C File Offset: 0x0008620C
		private static void InvokeVoidRef9<T0, T1, T2, T3, T4, T5, T6, T7, T8>(ref T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, T8 _8, FastDelegateInvokers.VoidRef9<T0, T1, T2, T3, T4, T5, T6, T7, T8> del)
		{
			Helpers.ThrowIfNull<FastDelegateInvokers.VoidRef9<T0, T1, T2, T3, T4, T5, T6, T7, T8>>(del, "del")(ref _0, _1, _2, _3, _4, _5, _6, _7, _8);
		}

		// Token: 0x060026ED RID: 9965 RVA: 0x00088038 File Offset: 0x00086238
		private static TResult InvokeTypeRef9<TResult, T0, T1, T2, T3, T4, T5, T6, T7, T8>(ref T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, T8 _8, FastDelegateInvokers.TypeRef9<TResult, T0, T1, T2, T3, T4, T5, T6, T7, T8> del)
		{
			return Helpers.ThrowIfNull<FastDelegateInvokers.TypeRef9<TResult, T0, T1, T2, T3, T4, T5, T6, T7, T8>>(del, "del")(ref _0, _1, _2, _3, _4, _5, _6, _7, _8);
		}

		// Token: 0x060026EE RID: 9966 RVA: 0x00088064 File Offset: 0x00086264
		private static void InvokeVoidVal10<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>(T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, T8 _8, T9 _9, FastDelegateInvokers.VoidVal10<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> del)
		{
			Helpers.ThrowIfNull<FastDelegateInvokers.VoidVal10<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>>(del, "del")(_0, _1, _2, _3, _4, _5, _6, _7, _8, _9);
		}

		// Token: 0x060026EF RID: 9967 RVA: 0x00088094 File Offset: 0x00086294
		private static TResult InvokeTypeVal10<TResult, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>(T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, T8 _8, T9 _9, FastDelegateInvokers.TypeVal10<TResult, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> del)
		{
			return Helpers.ThrowIfNull<FastDelegateInvokers.TypeVal10<TResult, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>>(del, "del")(_0, _1, _2, _3, _4, _5, _6, _7, _8, _9);
		}

		// Token: 0x060026F0 RID: 9968 RVA: 0x000880C4 File Offset: 0x000862C4
		private static void InvokeVoidRef10<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>(ref T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, T8 _8, T9 _9, FastDelegateInvokers.VoidRef10<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> del)
		{
			Helpers.ThrowIfNull<FastDelegateInvokers.VoidRef10<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>>(del, "del")(ref _0, _1, _2, _3, _4, _5, _6, _7, _8, _9);
		}

		// Token: 0x060026F1 RID: 9969 RVA: 0x000880F4 File Offset: 0x000862F4
		private static TResult InvokeTypeRef10<TResult, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>(ref T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, T8 _8, T9 _9, FastDelegateInvokers.TypeRef10<TResult, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> del)
		{
			return Helpers.ThrowIfNull<FastDelegateInvokers.TypeRef10<TResult, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>>(del, "del")(ref _0, _1, _2, _3, _4, _5, _6, _7, _8, _9);
		}

		// Token: 0x060026F2 RID: 9970 RVA: 0x00088124 File Offset: 0x00086324
		private static void InvokeVoidVal11<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, T8 _8, T9 _9, T10 _10, FastDelegateInvokers.VoidVal11<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10> del)
		{
			Helpers.ThrowIfNull<FastDelegateInvokers.VoidVal11<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>>(del, "del")(_0, _1, _2, _3, _4, _5, _6, _7, _8, _9, _10);
		}

		// Token: 0x060026F3 RID: 9971 RVA: 0x00088154 File Offset: 0x00086354
		private static TResult InvokeTypeVal11<TResult, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, T8 _8, T9 _9, T10 _10, FastDelegateInvokers.TypeVal11<TResult, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10> del)
		{
			return Helpers.ThrowIfNull<FastDelegateInvokers.TypeVal11<TResult, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>>(del, "del")(_0, _1, _2, _3, _4, _5, _6, _7, _8, _9, _10);
		}

		// Token: 0x060026F4 RID: 9972 RVA: 0x00088184 File Offset: 0x00086384
		private static void InvokeVoidRef11<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(ref T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, T8 _8, T9 _9, T10 _10, FastDelegateInvokers.VoidRef11<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10> del)
		{
			Helpers.ThrowIfNull<FastDelegateInvokers.VoidRef11<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>>(del, "del")(ref _0, _1, _2, _3, _4, _5, _6, _7, _8, _9, _10);
		}

		// Token: 0x060026F5 RID: 9973 RVA: 0x000881B4 File Offset: 0x000863B4
		private static TResult InvokeTypeRef11<TResult, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(ref T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, T8 _8, T9 _9, T10 _10, FastDelegateInvokers.TypeRef11<TResult, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10> del)
		{
			return Helpers.ThrowIfNull<FastDelegateInvokers.TypeRef11<TResult, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>>(del, "del")(ref _0, _1, _2, _3, _4, _5, _6, _7, _8, _9, _10);
		}

		// Token: 0x060026F6 RID: 9974 RVA: 0x000881E4 File Offset: 0x000863E4
		private static void InvokeVoidVal12<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11>(T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, T8 _8, T9 _9, T10 _10, T11 _11, FastDelegateInvokers.VoidVal12<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11> del)
		{
			Helpers.ThrowIfNull<FastDelegateInvokers.VoidVal12<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11>>(del, "del")(_0, _1, _2, _3, _4, _5, _6, _7, _8, _9, _10, _11);
		}

		// Token: 0x060026F7 RID: 9975 RVA: 0x00088218 File Offset: 0x00086418
		private static TResult InvokeTypeVal12<TResult, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11>(T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, T8 _8, T9 _9, T10 _10, T11 _11, FastDelegateInvokers.TypeVal12<TResult, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11> del)
		{
			return Helpers.ThrowIfNull<FastDelegateInvokers.TypeVal12<TResult, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11>>(del, "del")(_0, _1, _2, _3, _4, _5, _6, _7, _8, _9, _10, _11);
		}

		// Token: 0x060026F8 RID: 9976 RVA: 0x0008824C File Offset: 0x0008644C
		private static void InvokeVoidRef12<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11>(ref T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, T8 _8, T9 _9, T10 _10, T11 _11, FastDelegateInvokers.VoidRef12<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11> del)
		{
			Helpers.ThrowIfNull<FastDelegateInvokers.VoidRef12<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11>>(del, "del")(ref _0, _1, _2, _3, _4, _5, _6, _7, _8, _9, _10, _11);
		}

		// Token: 0x060026F9 RID: 9977 RVA: 0x00088280 File Offset: 0x00086480
		private static TResult InvokeTypeRef12<TResult, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11>(ref T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, T8 _8, T9 _9, T10 _10, T11 _11, FastDelegateInvokers.TypeRef12<TResult, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11> del)
		{
			return Helpers.ThrowIfNull<FastDelegateInvokers.TypeRef12<TResult, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11>>(del, "del")(ref _0, _1, _2, _3, _4, _5, _6, _7, _8, _9, _10, _11);
		}

		// Token: 0x060026FA RID: 9978 RVA: 0x000882B4 File Offset: 0x000864B4
		private static void InvokeVoidVal13<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12>(T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, T8 _8, T9 _9, T10 _10, T11 _11, T12 _12, FastDelegateInvokers.VoidVal13<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12> del)
		{
			Helpers.ThrowIfNull<FastDelegateInvokers.VoidVal13<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12>>(del, "del")(_0, _1, _2, _3, _4, _5, _6, _7, _8, _9, _10, _11, _12);
		}

		// Token: 0x060026FB RID: 9979 RVA: 0x000882E8 File Offset: 0x000864E8
		private static TResult InvokeTypeVal13<TResult, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12>(T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, T8 _8, T9 _9, T10 _10, T11 _11, T12 _12, FastDelegateInvokers.TypeVal13<TResult, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12> del)
		{
			return Helpers.ThrowIfNull<FastDelegateInvokers.TypeVal13<TResult, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12>>(del, "del")(_0, _1, _2, _3, _4, _5, _6, _7, _8, _9, _10, _11, _12);
		}

		// Token: 0x060026FC RID: 9980 RVA: 0x0008831C File Offset: 0x0008651C
		private static void InvokeVoidRef13<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12>(ref T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, T8 _8, T9 _9, T10 _10, T11 _11, T12 _12, FastDelegateInvokers.VoidRef13<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12> del)
		{
			Helpers.ThrowIfNull<FastDelegateInvokers.VoidRef13<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12>>(del, "del")(ref _0, _1, _2, _3, _4, _5, _6, _7, _8, _9, _10, _11, _12);
		}

		// Token: 0x060026FD RID: 9981 RVA: 0x00088350 File Offset: 0x00086550
		private static TResult InvokeTypeRef13<TResult, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12>(ref T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, T8 _8, T9 _9, T10 _10, T11 _11, T12 _12, FastDelegateInvokers.TypeRef13<TResult, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12> del)
		{
			return Helpers.ThrowIfNull<FastDelegateInvokers.TypeRef13<TResult, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12>>(del, "del")(ref _0, _1, _2, _3, _4, _5, _6, _7, _8, _9, _10, _11, _12);
		}

		// Token: 0x060026FE RID: 9982 RVA: 0x00088384 File Offset: 0x00086584
		private static void InvokeVoidVal14<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13>(T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, T8 _8, T9 _9, T10 _10, T11 _11, T12 _12, T13 _13, FastDelegateInvokers.VoidVal14<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13> del)
		{
			Helpers.ThrowIfNull<FastDelegateInvokers.VoidVal14<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13>>(del, "del")(_0, _1, _2, _3, _4, _5, _6, _7, _8, _9, _10, _11, _12, _13);
		}

		// Token: 0x060026FF RID: 9983 RVA: 0x000883BC File Offset: 0x000865BC
		private static TResult InvokeTypeVal14<TResult, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13>(T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, T8 _8, T9 _9, T10 _10, T11 _11, T12 _12, T13 _13, FastDelegateInvokers.TypeVal14<TResult, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13> del)
		{
			return Helpers.ThrowIfNull<FastDelegateInvokers.TypeVal14<TResult, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13>>(del, "del")(_0, _1, _2, _3, _4, _5, _6, _7, _8, _9, _10, _11, _12, _13);
		}

		// Token: 0x06002700 RID: 9984 RVA: 0x000883F4 File Offset: 0x000865F4
		private static void InvokeVoidRef14<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13>(ref T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, T8 _8, T9 _9, T10 _10, T11 _11, T12 _12, T13 _13, FastDelegateInvokers.VoidRef14<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13> del)
		{
			Helpers.ThrowIfNull<FastDelegateInvokers.VoidRef14<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13>>(del, "del")(ref _0, _1, _2, _3, _4, _5, _6, _7, _8, _9, _10, _11, _12, _13);
		}

		// Token: 0x06002701 RID: 9985 RVA: 0x0008842C File Offset: 0x0008662C
		private static TResult InvokeTypeRef14<TResult, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13>(ref T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, T8 _8, T9 _9, T10 _10, T11 _11, T12 _12, T13 _13, FastDelegateInvokers.TypeRef14<TResult, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13> del)
		{
			return Helpers.ThrowIfNull<FastDelegateInvokers.TypeRef14<TResult, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13>>(del, "del")(ref _0, _1, _2, _3, _4, _5, _6, _7, _8, _9, _10, _11, _12, _13);
		}

		// Token: 0x06002702 RID: 9986 RVA: 0x00088464 File Offset: 0x00086664
		private static void InvokeVoidVal15<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14>(T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, T8 _8, T9 _9, T10 _10, T11 _11, T12 _12, T13 _13, T14 _14, FastDelegateInvokers.VoidVal15<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14> del)
		{
			Helpers.ThrowIfNull<FastDelegateInvokers.VoidVal15<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14>>(del, "del")(_0, _1, _2, _3, _4, _5, _6, _7, _8, _9, _10, _11, _12, _13, _14);
		}

		// Token: 0x06002703 RID: 9987 RVA: 0x0008849C File Offset: 0x0008669C
		private static TResult InvokeTypeVal15<TResult, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14>(T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, T8 _8, T9 _9, T10 _10, T11 _11, T12 _12, T13 _13, T14 _14, FastDelegateInvokers.TypeVal15<TResult, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14> del)
		{
			return Helpers.ThrowIfNull<FastDelegateInvokers.TypeVal15<TResult, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14>>(del, "del")(_0, _1, _2, _3, _4, _5, _6, _7, _8, _9, _10, _11, _12, _13, _14);
		}

		// Token: 0x06002704 RID: 9988 RVA: 0x000884D4 File Offset: 0x000866D4
		private static void InvokeVoidRef15<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14>(ref T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, T8 _8, T9 _9, T10 _10, T11 _11, T12 _12, T13 _13, T14 _14, FastDelegateInvokers.VoidRef15<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14> del)
		{
			Helpers.ThrowIfNull<FastDelegateInvokers.VoidRef15<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14>>(del, "del")(ref _0, _1, _2, _3, _4, _5, _6, _7, _8, _9, _10, _11, _12, _13, _14);
		}

		// Token: 0x06002705 RID: 9989 RVA: 0x0008850C File Offset: 0x0008670C
		private static TResult InvokeTypeRef15<TResult, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14>(ref T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, T8 _8, T9 _9, T10 _10, T11 _11, T12 _12, T13 _13, T14 _14, FastDelegateInvokers.TypeRef15<TResult, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14> del)
		{
			return Helpers.ThrowIfNull<FastDelegateInvokers.TypeRef15<TResult, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14>>(del, "del")(ref _0, _1, _2, _3, _4, _5, _6, _7, _8, _9, _10, _11, _12, _13, _14);
		}

		// Token: 0x06002706 RID: 9990 RVA: 0x00088544 File Offset: 0x00086744
		private static void InvokeVoidVal16<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15>(T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, T8 _8, T9 _9, T10 _10, T11 _11, T12 _12, T13 _13, T14 _14, T15 _15, FastDelegateInvokers.VoidVal16<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15> del)
		{
			Helpers.ThrowIfNull<FastDelegateInvokers.VoidVal16<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15>>(del, "del")(_0, _1, _2, _3, _4, _5, _6, _7, _8, _9, _10, _11, _12, _13, _14, _15);
		}

		// Token: 0x06002707 RID: 9991 RVA: 0x00088580 File Offset: 0x00086780
		private static TResult InvokeTypeVal16<TResult, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15>(T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, T8 _8, T9 _9, T10 _10, T11 _11, T12 _12, T13 _13, T14 _14, T15 _15, FastDelegateInvokers.TypeVal16<TResult, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15> del)
		{
			return Helpers.ThrowIfNull<FastDelegateInvokers.TypeVal16<TResult, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15>>(del, "del")(_0, _1, _2, _3, _4, _5, _6, _7, _8, _9, _10, _11, _12, _13, _14, _15);
		}

		// Token: 0x06002708 RID: 9992 RVA: 0x000885BC File Offset: 0x000867BC
		private static void InvokeVoidRef16<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15>(ref T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, T8 _8, T9 _9, T10 _10, T11 _11, T12 _12, T13 _13, T14 _14, T15 _15, FastDelegateInvokers.VoidRef16<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15> del)
		{
			Helpers.ThrowIfNull<FastDelegateInvokers.VoidRef16<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15>>(del, "del")(ref _0, _1, _2, _3, _4, _5, _6, _7, _8, _9, _10, _11, _12, _13, _14, _15);
		}

		// Token: 0x06002709 RID: 9993 RVA: 0x000885F8 File Offset: 0x000867F8
		private static TResult InvokeTypeRef16<TResult, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15>(ref T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, T8 _8, T9 _9, T10 _10, T11 _11, T12 _12, T13 _13, T14 _14, T15 _15, FastDelegateInvokers.TypeRef16<TResult, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15> del)
		{
			return Helpers.ThrowIfNull<FastDelegateInvokers.TypeRef16<TResult, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15>>(del, "del")(ref _0, _1, _2, _3, _4, _5, _6, _7, _8, _9, _10, _11, _12, _13, _14, _15);
		}

		// Token: 0x0400395D RID: 14685
		[Nullable(new byte[] { 1, 0, 1, 1 })]
		private static readonly ValueTuple<MethodInfo, Type>[] invokers = FastDelegateInvokers.GetInvokers();

		// Token: 0x0400395E RID: 14686
		private const int MaxFastInvokerParams = 16;

		// Token: 0x0400395F RID: 14687
		[Nullable(new byte[] { 1, 1, 1, 2, 1 })]
		private static readonly ConditionalWeakTable<Type, Tuple<MethodInfo, Type>> invokerCache = new ConditionalWeakTable<Type, Tuple<MethodInfo, Type>>();

		// Token: 0x020007FF RID: 2047
		// (Invoke) Token: 0x0600270C RID: 9996
		private delegate void VoidVal1<T0>(T0 _0);

		// Token: 0x02000800 RID: 2048
		// (Invoke) Token: 0x06002710 RID: 10000
		private delegate TResult TypeVal1<TResult, T0>(T0 _0);

		// Token: 0x02000801 RID: 2049
		// (Invoke) Token: 0x06002714 RID: 10004
		private delegate void VoidRef1<T0>(ref T0 _0);

		// Token: 0x02000802 RID: 2050
		// (Invoke) Token: 0x06002718 RID: 10008
		private delegate TResult TypeRef1<TResult, T0>(ref T0 _0);

		// Token: 0x02000803 RID: 2051
		// (Invoke) Token: 0x0600271C RID: 10012
		private delegate void VoidVal2<T0, T1>(T0 _0, T1 _1);

		// Token: 0x02000804 RID: 2052
		// (Invoke) Token: 0x06002720 RID: 10016
		private delegate TResult TypeVal2<TResult, T0, T1>(T0 _0, T1 _1);

		// Token: 0x02000805 RID: 2053
		// (Invoke) Token: 0x06002724 RID: 10020
		private delegate void VoidRef2<T0, T1>(ref T0 _0, T1 _1);

		// Token: 0x02000806 RID: 2054
		// (Invoke) Token: 0x06002728 RID: 10024
		private delegate TResult TypeRef2<TResult, T0, T1>(ref T0 _0, T1 _1);

		// Token: 0x02000807 RID: 2055
		// (Invoke) Token: 0x0600272C RID: 10028
		private delegate void VoidVal3<T0, T1, T2>(T0 _0, T1 _1, T2 _2);

		// Token: 0x02000808 RID: 2056
		// (Invoke) Token: 0x06002730 RID: 10032
		private delegate TResult TypeVal3<TResult, T0, T1, T2>(T0 _0, T1 _1, T2 _2);

		// Token: 0x02000809 RID: 2057
		// (Invoke) Token: 0x06002734 RID: 10036
		private delegate void VoidRef3<T0, T1, T2>(ref T0 _0, T1 _1, T2 _2);

		// Token: 0x0200080A RID: 2058
		// (Invoke) Token: 0x06002738 RID: 10040
		private delegate TResult TypeRef3<TResult, T0, T1, T2>(ref T0 _0, T1 _1, T2 _2);

		// Token: 0x0200080B RID: 2059
		// (Invoke) Token: 0x0600273C RID: 10044
		private delegate void VoidVal4<T0, T1, T2, T3>(T0 _0, T1 _1, T2 _2, T3 _3);

		// Token: 0x0200080C RID: 2060
		// (Invoke) Token: 0x06002740 RID: 10048
		private delegate TResult TypeVal4<TResult, T0, T1, T2, T3>(T0 _0, T1 _1, T2 _2, T3 _3);

		// Token: 0x0200080D RID: 2061
		// (Invoke) Token: 0x06002744 RID: 10052
		private delegate void VoidRef4<T0, T1, T2, T3>(ref T0 _0, T1 _1, T2 _2, T3 _3);

		// Token: 0x0200080E RID: 2062
		// (Invoke) Token: 0x06002748 RID: 10056
		private delegate TResult TypeRef4<TResult, T0, T1, T2, T3>(ref T0 _0, T1 _1, T2 _2, T3 _3);

		// Token: 0x0200080F RID: 2063
		// (Invoke) Token: 0x0600274C RID: 10060
		private delegate void VoidVal5<T0, T1, T2, T3, T4>(T0 _0, T1 _1, T2 _2, T3 _3, T4 _4);

		// Token: 0x02000810 RID: 2064
		// (Invoke) Token: 0x06002750 RID: 10064
		private delegate TResult TypeVal5<TResult, T0, T1, T2, T3, T4>(T0 _0, T1 _1, T2 _2, T3 _3, T4 _4);

		// Token: 0x02000811 RID: 2065
		// (Invoke) Token: 0x06002754 RID: 10068
		private delegate void VoidRef5<T0, T1, T2, T3, T4>(ref T0 _0, T1 _1, T2 _2, T3 _3, T4 _4);

		// Token: 0x02000812 RID: 2066
		// (Invoke) Token: 0x06002758 RID: 10072
		private delegate TResult TypeRef5<TResult, T0, T1, T2, T3, T4>(ref T0 _0, T1 _1, T2 _2, T3 _3, T4 _4);

		// Token: 0x02000813 RID: 2067
		// (Invoke) Token: 0x0600275C RID: 10076
		private delegate void VoidVal6<T0, T1, T2, T3, T4, T5>(T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5);

		// Token: 0x02000814 RID: 2068
		// (Invoke) Token: 0x06002760 RID: 10080
		private delegate TResult TypeVal6<TResult, T0, T1, T2, T3, T4, T5>(T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5);

		// Token: 0x02000815 RID: 2069
		// (Invoke) Token: 0x06002764 RID: 10084
		private delegate void VoidRef6<T0, T1, T2, T3, T4, T5>(ref T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5);

		// Token: 0x02000816 RID: 2070
		// (Invoke) Token: 0x06002768 RID: 10088
		private delegate TResult TypeRef6<TResult, T0, T1, T2, T3, T4, T5>(ref T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5);

		// Token: 0x02000817 RID: 2071
		// (Invoke) Token: 0x0600276C RID: 10092
		private delegate void VoidVal7<T0, T1, T2, T3, T4, T5, T6>(T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6);

		// Token: 0x02000818 RID: 2072
		// (Invoke) Token: 0x06002770 RID: 10096
		private delegate TResult TypeVal7<TResult, T0, T1, T2, T3, T4, T5, T6>(T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6);

		// Token: 0x02000819 RID: 2073
		// (Invoke) Token: 0x06002774 RID: 10100
		private delegate void VoidRef7<T0, T1, T2, T3, T4, T5, T6>(ref T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6);

		// Token: 0x0200081A RID: 2074
		// (Invoke) Token: 0x06002778 RID: 10104
		private delegate TResult TypeRef7<TResult, T0, T1, T2, T3, T4, T5, T6>(ref T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6);

		// Token: 0x0200081B RID: 2075
		// (Invoke) Token: 0x0600277C RID: 10108
		private delegate void VoidVal8<T0, T1, T2, T3, T4, T5, T6, T7>(T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7);

		// Token: 0x0200081C RID: 2076
		// (Invoke) Token: 0x06002780 RID: 10112
		private delegate TResult TypeVal8<TResult, T0, T1, T2, T3, T4, T5, T6, T7>(T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7);

		// Token: 0x0200081D RID: 2077
		// (Invoke) Token: 0x06002784 RID: 10116
		private delegate void VoidRef8<T0, T1, T2, T3, T4, T5, T6, T7>(ref T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7);

		// Token: 0x0200081E RID: 2078
		// (Invoke) Token: 0x06002788 RID: 10120
		private delegate TResult TypeRef8<TResult, T0, T1, T2, T3, T4, T5, T6, T7>(ref T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7);

		// Token: 0x0200081F RID: 2079
		// (Invoke) Token: 0x0600278C RID: 10124
		private delegate void VoidVal9<T0, T1, T2, T3, T4, T5, T6, T7, T8>(T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, T8 _8);

		// Token: 0x02000820 RID: 2080
		// (Invoke) Token: 0x06002790 RID: 10128
		private delegate TResult TypeVal9<TResult, T0, T1, T2, T3, T4, T5, T6, T7, T8>(T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, T8 _8);

		// Token: 0x02000821 RID: 2081
		// (Invoke) Token: 0x06002794 RID: 10132
		private delegate void VoidRef9<T0, T1, T2, T3, T4, T5, T6, T7, T8>(ref T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, T8 _8);

		// Token: 0x02000822 RID: 2082
		// (Invoke) Token: 0x06002798 RID: 10136
		private delegate TResult TypeRef9<TResult, T0, T1, T2, T3, T4, T5, T6, T7, T8>(ref T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, T8 _8);

		// Token: 0x02000823 RID: 2083
		// (Invoke) Token: 0x0600279C RID: 10140
		private delegate void VoidVal10<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>(T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, T8 _8, T9 _9);

		// Token: 0x02000824 RID: 2084
		// (Invoke) Token: 0x060027A0 RID: 10144
		private delegate TResult TypeVal10<TResult, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>(T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, T8 _8, T9 _9);

		// Token: 0x02000825 RID: 2085
		// (Invoke) Token: 0x060027A4 RID: 10148
		private delegate void VoidRef10<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>(ref T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, T8 _8, T9 _9);

		// Token: 0x02000826 RID: 2086
		// (Invoke) Token: 0x060027A8 RID: 10152
		private delegate TResult TypeRef10<TResult, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>(ref T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, T8 _8, T9 _9);

		// Token: 0x02000827 RID: 2087
		// (Invoke) Token: 0x060027AC RID: 10156
		private delegate void VoidVal11<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, T8 _8, T9 _9, T10 _10);

		// Token: 0x02000828 RID: 2088
		// (Invoke) Token: 0x060027B0 RID: 10160
		private delegate TResult TypeVal11<TResult, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, T8 _8, T9 _9, T10 _10);

		// Token: 0x02000829 RID: 2089
		// (Invoke) Token: 0x060027B4 RID: 10164
		private delegate void VoidRef11<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(ref T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, T8 _8, T9 _9, T10 _10);

		// Token: 0x0200082A RID: 2090
		// (Invoke) Token: 0x060027B8 RID: 10168
		private delegate TResult TypeRef11<TResult, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(ref T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, T8 _8, T9 _9, T10 _10);

		// Token: 0x0200082B RID: 2091
		// (Invoke) Token: 0x060027BC RID: 10172
		private delegate void VoidVal12<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11>(T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, T8 _8, T9 _9, T10 _10, T11 _11);

		// Token: 0x0200082C RID: 2092
		// (Invoke) Token: 0x060027C0 RID: 10176
		private delegate TResult TypeVal12<TResult, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11>(T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, T8 _8, T9 _9, T10 _10, T11 _11);

		// Token: 0x0200082D RID: 2093
		// (Invoke) Token: 0x060027C4 RID: 10180
		private delegate void VoidRef12<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11>(ref T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, T8 _8, T9 _9, T10 _10, T11 _11);

		// Token: 0x0200082E RID: 2094
		// (Invoke) Token: 0x060027C8 RID: 10184
		private delegate TResult TypeRef12<TResult, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11>(ref T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, T8 _8, T9 _9, T10 _10, T11 _11);

		// Token: 0x0200082F RID: 2095
		// (Invoke) Token: 0x060027CC RID: 10188
		private delegate void VoidVal13<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12>(T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, T8 _8, T9 _9, T10 _10, T11 _11, T12 _12);

		// Token: 0x02000830 RID: 2096
		// (Invoke) Token: 0x060027D0 RID: 10192
		private delegate TResult TypeVal13<TResult, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12>(T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, T8 _8, T9 _9, T10 _10, T11 _11, T12 _12);

		// Token: 0x02000831 RID: 2097
		// (Invoke) Token: 0x060027D4 RID: 10196
		private delegate void VoidRef13<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12>(ref T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, T8 _8, T9 _9, T10 _10, T11 _11, T12 _12);

		// Token: 0x02000832 RID: 2098
		// (Invoke) Token: 0x060027D8 RID: 10200
		private delegate TResult TypeRef13<TResult, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12>(ref T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, T8 _8, T9 _9, T10 _10, T11 _11, T12 _12);

		// Token: 0x02000833 RID: 2099
		// (Invoke) Token: 0x060027DC RID: 10204
		private delegate void VoidVal14<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13>(T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, T8 _8, T9 _9, T10 _10, T11 _11, T12 _12, T13 _13);

		// Token: 0x02000834 RID: 2100
		// (Invoke) Token: 0x060027E0 RID: 10208
		private delegate TResult TypeVal14<TResult, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13>(T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, T8 _8, T9 _9, T10 _10, T11 _11, T12 _12, T13 _13);

		// Token: 0x02000835 RID: 2101
		// (Invoke) Token: 0x060027E4 RID: 10212
		private delegate void VoidRef14<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13>(ref T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, T8 _8, T9 _9, T10 _10, T11 _11, T12 _12, T13 _13);

		// Token: 0x02000836 RID: 2102
		// (Invoke) Token: 0x060027E8 RID: 10216
		private delegate TResult TypeRef14<TResult, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13>(ref T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, T8 _8, T9 _9, T10 _10, T11 _11, T12 _12, T13 _13);

		// Token: 0x02000837 RID: 2103
		// (Invoke) Token: 0x060027EC RID: 10220
		private delegate void VoidVal15<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14>(T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, T8 _8, T9 _9, T10 _10, T11 _11, T12 _12, T13 _13, T14 _14);

		// Token: 0x02000838 RID: 2104
		// (Invoke) Token: 0x060027F0 RID: 10224
		private delegate TResult TypeVal15<TResult, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14>(T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, T8 _8, T9 _9, T10 _10, T11 _11, T12 _12, T13 _13, T14 _14);

		// Token: 0x02000839 RID: 2105
		// (Invoke) Token: 0x060027F4 RID: 10228
		private delegate void VoidRef15<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14>(ref T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, T8 _8, T9 _9, T10 _10, T11 _11, T12 _12, T13 _13, T14 _14);

		// Token: 0x0200083A RID: 2106
		// (Invoke) Token: 0x060027F8 RID: 10232
		private delegate TResult TypeRef15<TResult, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14>(ref T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, T8 _8, T9 _9, T10 _10, T11 _11, T12 _12, T13 _13, T14 _14);

		// Token: 0x0200083B RID: 2107
		// (Invoke) Token: 0x060027FC RID: 10236
		private delegate void VoidVal16<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15>(T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, T8 _8, T9 _9, T10 _10, T11 _11, T12 _12, T13 _13, T14 _14, T15 _15);

		// Token: 0x0200083C RID: 2108
		// (Invoke) Token: 0x06002800 RID: 10240
		private delegate TResult TypeVal16<TResult, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15>(T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, T8 _8, T9 _9, T10 _10, T11 _11, T12 _12, T13 _13, T14 _14, T15 _15);

		// Token: 0x0200083D RID: 2109
		// (Invoke) Token: 0x06002804 RID: 10244
		private delegate void VoidRef16<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15>(ref T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, T8 _8, T9 _9, T10 _10, T11 _11, T12 _12, T13 _13, T14 _14, T15 _15);

		// Token: 0x0200083E RID: 2110
		// (Invoke) Token: 0x06002808 RID: 10248
		private delegate TResult TypeRef16<TResult, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15>(ref T0 _0, T1 _1, T2 _2, T3 _3, T4 _4, T5 _5, T6 _6, T7 _7, T8 _8, T9 _9, T10 _10, T11 _11, T12 _12, T13 _13, T14 _14, T15 _15);
	}
}
