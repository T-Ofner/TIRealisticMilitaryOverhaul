using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using Mono.Cecil;
using Mono.Cecil.Cil;
using MonoMod.SourceGen.Attributes;
using MonoMod.Utils;

namespace MonoMod.Cil
{
	// Token: 0x02000848 RID: 2120
	[NullableContext(1)]
	[Nullable(0)]
	[EmitILOverloads("ILOpcodes.txt", "ILMatcher")]
	internal static class ILPatternMatchingExt
	{
		// Token: 0x06002982 RID: 10626 RVA: 0x00082FED File Offset: 0x000811ED
		private static bool IsEquivalent(int l, int r)
		{
			return l == r;
		}

		// Token: 0x06002983 RID: 10627 RVA: 0x00082FED File Offset: 0x000811ED
		private static bool IsEquivalent(int l, uint r)
		{
			return l == (int)r;
		}

		// Token: 0x06002984 RID: 10628 RVA: 0x00082FED File Offset: 0x000811ED
		private static bool IsEquivalent(long l, long r)
		{
			return l == r;
		}

		// Token: 0x06002985 RID: 10629 RVA: 0x00082FED File Offset: 0x000811ED
		private static bool IsEquivalent(long l, ulong r)
		{
			return l == (long)r;
		}

		// Token: 0x06002986 RID: 10630 RVA: 0x00082FED File Offset: 0x000811ED
		private static bool IsEquivalent(float l, float r)
		{
			return l == r;
		}

		// Token: 0x06002987 RID: 10631 RVA: 0x00082FED File Offset: 0x000811ED
		private static bool IsEquivalent(double l, double r)
		{
			return l == r;
		}

		// Token: 0x06002988 RID: 10632 RVA: 0x0008B3A9 File Offset: 0x000895A9
		private static bool IsEquivalent(string l, string r)
		{
			return l == r;
		}

		// Token: 0x06002989 RID: 10633 RVA: 0x00082FED File Offset: 0x000811ED
		private static bool IsEquivalent(ILLabel l, ILLabel r)
		{
			return l == r;
		}

		// Token: 0x0600298A RID: 10634 RVA: 0x0008B3B2 File Offset: 0x000895B2
		private static bool IsEquivalent(ILLabel l, Instruction r)
		{
			return ILPatternMatchingExt.IsEquivalent(l.Target, r);
		}

		// Token: 0x0600298B RID: 10635 RVA: 0x00082FED File Offset: 0x000811ED
		[NullableContext(2)]
		private static bool IsEquivalent(Instruction l, Instruction r)
		{
			return l == r;
		}

		// Token: 0x0600298C RID: 10636 RVA: 0x00082FED File Offset: 0x000811ED
		private static bool IsEquivalent(TypeReference l, TypeReference r)
		{
			return l == r;
		}

		// Token: 0x0600298D RID: 10637 RVA: 0x0008B3C0 File Offset: 0x000895C0
		private static bool IsEquivalent(TypeReference l, Type r)
		{
			return l.Is(r);
		}

		// Token: 0x0600298E RID: 10638 RVA: 0x00082FED File Offset: 0x000811ED
		private static bool IsEquivalent(MethodReference l, MethodReference r)
		{
			return l == r;
		}

		// Token: 0x0600298F RID: 10639 RVA: 0x0008B3C0 File Offset: 0x000895C0
		private static bool IsEquivalent(MethodReference l, MethodBase r)
		{
			return l.Is(r);
		}

		// Token: 0x06002990 RID: 10640 RVA: 0x0008B3C9 File Offset: 0x000895C9
		private static bool IsEquivalent(MethodReference l, Type type, string name)
		{
			return l.DeclaringType.Is(type) && l.Name == name;
		}

		// Token: 0x06002991 RID: 10641 RVA: 0x00082FED File Offset: 0x000811ED
		private static bool IsEquivalent(FieldReference l, FieldReference r)
		{
			return l == r;
		}

		// Token: 0x06002992 RID: 10642 RVA: 0x0008B3C0 File Offset: 0x000895C0
		private static bool IsEquivalent(FieldReference l, FieldInfo r)
		{
			return l.Is(r);
		}

		// Token: 0x06002993 RID: 10643 RVA: 0x0008B3C9 File Offset: 0x000895C9
		private static bool IsEquivalent(FieldReference l, Type type, string name)
		{
			return l.DeclaringType.Is(type) && l.Name == name;
		}

		// Token: 0x06002994 RID: 10644 RVA: 0x0008B3E7 File Offset: 0x000895E7
		private static bool IsEquivalent(ILLabel[] l, ILLabel[] r)
		{
			return l == r || l.SequenceEqual<ILLabel>(r);
		}

		// Token: 0x06002995 RID: 10645 RVA: 0x0008B3F8 File Offset: 0x000895F8
		private static bool IsEquivalent(ILLabel[] l, Instruction[] r)
		{
			if (l.Length != r.Length)
			{
				return false;
			}
			for (int i = 0; i < l.Length; i++)
			{
				if (!ILPatternMatchingExt.IsEquivalent(l[i].Target, r[i]))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06002996 RID: 10646 RVA: 0x0008B434 File Offset: 0x00089634
		private static bool IsEquivalent(IMethodSignature l, IMethodSignature r)
		{
			return l == r || (l.CallingConvention == r.CallingConvention && l.HasThis == r.HasThis && l.ExplicitThis == r.ExplicitThis && ILPatternMatchingExt.IsEquivalent(l.ReturnType, r.ReturnType) && ILPatternMatchingExt.CastParamsToRef(l).SequenceEqual<ParameterReference>(ILPatternMatchingExt.CastParamsToRef(r), ILPatternMatchingExt.ParameterRefEqualityComparer.Instance));
		}

		// Token: 0x06002997 RID: 10647 RVA: 0x0008B49C File Offset: 0x0008969C
		private static IEnumerable<ParameterReference> CastParamsToRef(IMethodSignature sig)
		{
			return sig.Parameters;
		}

		// Token: 0x06002998 RID: 10648 RVA: 0x0008B4A4 File Offset: 0x000896A4
		private static bool IsEquivalent(IMetadataTokenProvider l, IMetadataTokenProvider r)
		{
			return l == r || l.MetadataToken == r.MetadataToken;
		}

		// Token: 0x06002999 RID: 10649 RVA: 0x0008B4C0 File Offset: 0x000896C0
		private static bool IsEquivalent(IMetadataTokenProvider l, Type r)
		{
			TypeReference typeReference = l as TypeReference;
			return typeReference != null && ILPatternMatchingExt.IsEquivalent(typeReference, r);
		}

		// Token: 0x0600299A RID: 10650 RVA: 0x0008B4E0 File Offset: 0x000896E0
		private static bool IsEquivalent(IMetadataTokenProvider l, FieldInfo r)
		{
			FieldReference fieldReference = l as FieldReference;
			return fieldReference != null && ILPatternMatchingExt.IsEquivalent(fieldReference, r);
		}

		// Token: 0x0600299B RID: 10651 RVA: 0x0008B500 File Offset: 0x00089700
		private static bool IsEquivalent(IMetadataTokenProvider l, MethodBase r)
		{
			MethodReference methodReference = l as MethodReference;
			return methodReference != null && ILPatternMatchingExt.IsEquivalent(methodReference, r);
		}

		// Token: 0x0600299C RID: 10652 RVA: 0x0008B520 File Offset: 0x00089720
		public static bool Match(this Instruction instr, OpCode opcode)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == opcode;
		}

		// Token: 0x0600299D RID: 10653 RVA: 0x0008B538 File Offset: 0x00089738
		public static bool Match<[Nullable(2)] T>(this Instruction instr, OpCode opcode, T value)
		{
			T t;
			if (instr.Match<T>(opcode, out t))
			{
				ref T ptr = ref t;
				T t2 = default(T);
				if (t2 == null)
				{
					t2 = t;
					ptr = ref t2;
					if (t2 == null)
					{
						return value == null;
					}
				}
				return ptr.Equals(value);
			}
			return false;
		}

		// Token: 0x0600299E RID: 10654 RVA: 0x0008B590 File Offset: 0x00089790
		public static bool Match<[Nullable(2)] T>(this Instruction instr, OpCode opcode, [MaybeNullWhen(false)] out T value)
		{
			Helpers.ThrowIfArgumentNull<Instruction>(instr, "instr");
			if (instr.OpCode == opcode)
			{
				object operand = instr.Operand;
				if (operand is T)
				{
					T t = (T)((object)operand);
					value = t;
					return true;
				}
			}
			value = default(T);
			return false;
		}

		// Token: 0x0600299F RID: 10655 RVA: 0x0008B5E0 File Offset: 0x000897E0
		[Obsolete("Leftover from legacy MonoMod, use MatchLeave instead")]
		public static bool MatchLeaveS(this Instruction instr, ILLabel value)
		{
			ILLabel illabel;
			return instr.MatchLeaveS(out illabel) && illabel == value;
		}

		// Token: 0x060029A0 RID: 10656 RVA: 0x0008B5FD File Offset: 0x000897FD
		[Obsolete("Leftover from legacy MonoMod, use MatchLeave instead")]
		public static bool MatchLeaveS(this Instruction instr, [MaybeNullWhen(false)] out ILLabel value)
		{
			Helpers.ThrowIfArgumentNull<Instruction>(instr, "instr");
			if (instr.OpCode == OpCodes.Leave_S)
			{
				value = (ILLabel)instr.Operand;
				return true;
			}
			value = null;
			return false;
		}

		// Token: 0x060029A1 RID: 10657 RVA: 0x0008B630 File Offset: 0x00089830
		public static bool MatchLdarg(this Instruction instr, out int value)
		{
			Helpers.ThrowIfArgumentNull<Instruction>(instr, "instr");
			if (instr.OpCode == OpCodes.Ldarg || instr.OpCode == OpCodes.Ldarg_S)
			{
				value = ((ParameterReference)instr.Operand).Index;
				return true;
			}
			if (instr.OpCode == OpCodes.Ldarg_0)
			{
				value = 0;
				return true;
			}
			if (instr.OpCode == OpCodes.Ldarg_1)
			{
				value = 1;
				return true;
			}
			if (instr.OpCode == OpCodes.Ldarg_2)
			{
				value = 2;
				return true;
			}
			if (instr.OpCode == OpCodes.Ldarg_3)
			{
				value = 3;
				return true;
			}
			value = 0;
			return false;
		}

		// Token: 0x060029A2 RID: 10658 RVA: 0x0008B6E0 File Offset: 0x000898E0
		[NullableContext(2)]
		private static int ParameterToIndex(object obj)
		{
			int num2;
			if (obj != null)
			{
				if (obj is int)
				{
					int num = (int)obj;
					num2 = num;
				}
				else if (obj is short)
				{
					short num3 = (short)obj;
					num2 = (int)num3;
				}
				else if (obj is uint)
				{
					uint num4 = (uint)obj;
					num2 = (int)num4;
				}
				else if (obj is ushort)
				{
					ushort num5 = (ushort)obj;
					num2 = (int)num5;
				}
				else if (obj is byte)
				{
					byte b = (byte)obj;
					num2 = (int)b;
				}
				else if (obj is sbyte)
				{
					sbyte b2 = (sbyte)obj;
					num2 = (int)b2;
				}
				else
				{
					ParameterReference parameterReference = obj as ParameterReference;
					if (parameterReference == null)
					{
						throw new InvalidCastException();
					}
					num2 = parameterReference.Index;
				}
			}
			else
			{
				num2 = 0;
			}
			return num2;
		}

		// Token: 0x060029A3 RID: 10659 RVA: 0x0008B7A0 File Offset: 0x000899A0
		public static bool MatchStarg(this Instruction instr, out int value)
		{
			Helpers.ThrowIfArgumentNull<Instruction>(instr, "instr");
			if (instr.OpCode == OpCodes.Starg || instr.OpCode == OpCodes.Starg_S)
			{
				value = ILPatternMatchingExt.ParameterToIndex(instr.Operand);
				return true;
			}
			value = 0;
			return false;
		}

		// Token: 0x060029A4 RID: 10660 RVA: 0x0008B7F0 File Offset: 0x000899F0
		public static bool MatchLdarga(this Instruction instr, out int value)
		{
			Helpers.ThrowIfArgumentNull<Instruction>(instr, "instr");
			if (instr.OpCode == OpCodes.Ldarga || instr.OpCode == OpCodes.Ldarga_S)
			{
				value = ILPatternMatchingExt.ParameterToIndex(instr.Operand);
				return true;
			}
			value = 0;
			return false;
		}

		// Token: 0x060029A5 RID: 10661 RVA: 0x0008B840 File Offset: 0x00089A40
		[NullableContext(2)]
		private static int VarToIndex(object obj)
		{
			int num2;
			if (obj != null)
			{
				if (obj is int)
				{
					int num = (int)obj;
					num2 = num;
				}
				else if (obj is short)
				{
					short num3 = (short)obj;
					num2 = (int)num3;
				}
				else if (obj is uint)
				{
					uint num4 = (uint)obj;
					num2 = (int)num4;
				}
				else if (obj is ushort)
				{
					ushort num5 = (ushort)obj;
					num2 = (int)num5;
				}
				else if (obj is byte)
				{
					byte b = (byte)obj;
					num2 = (int)b;
				}
				else if (obj is sbyte)
				{
					sbyte b2 = (sbyte)obj;
					num2 = (int)b2;
				}
				else
				{
					VariableReference variableReference = obj as VariableReference;
					if (variableReference == null)
					{
						throw new InvalidCastException();
					}
					num2 = variableReference.Index;
				}
			}
			else
			{
				num2 = 0;
			}
			return num2;
		}

		// Token: 0x060029A6 RID: 10662 RVA: 0x0008B900 File Offset: 0x00089B00
		public static bool MatchLdloc(this Instruction instr, out int value)
		{
			Helpers.ThrowIfArgumentNull<Instruction>(instr, "instr");
			if (instr.OpCode == OpCodes.Ldloc || instr.OpCode == OpCodes.Ldloc_S)
			{
				value = ILPatternMatchingExt.VarToIndex(instr.Operand);
				return true;
			}
			if (instr.OpCode == OpCodes.Ldloc_0)
			{
				value = 0;
				return true;
			}
			if (instr.OpCode == OpCodes.Ldloc_1)
			{
				value = 1;
				return true;
			}
			if (instr.OpCode == OpCodes.Ldloc_2)
			{
				value = 2;
				return true;
			}
			if (instr.OpCode == OpCodes.Ldloc_3)
			{
				value = 3;
				return true;
			}
			value = 0;
			return false;
		}

		// Token: 0x060029A7 RID: 10663 RVA: 0x0008B9AC File Offset: 0x00089BAC
		public static bool MatchStloc(this Instruction instr, out int value)
		{
			Helpers.ThrowIfArgumentNull<Instruction>(instr, "instr");
			if (instr.OpCode == OpCodes.Stloc || instr.OpCode == OpCodes.Stloc_S)
			{
				value = ILPatternMatchingExt.VarToIndex(instr.Operand);
				return true;
			}
			if (instr.OpCode == OpCodes.Stloc_0)
			{
				value = 0;
				return true;
			}
			if (instr.OpCode == OpCodes.Stloc_1)
			{
				value = 1;
				return true;
			}
			if (instr.OpCode == OpCodes.Stloc_2)
			{
				value = 2;
				return true;
			}
			if (instr.OpCode == OpCodes.Stloc_3)
			{
				value = 3;
				return true;
			}
			value = 0;
			return false;
		}

		// Token: 0x060029A8 RID: 10664 RVA: 0x0008BA58 File Offset: 0x00089C58
		public static bool MatchLdloca(this Instruction instr, out int value)
		{
			Helpers.ThrowIfArgumentNull<Instruction>(instr, "instr");
			if (instr.OpCode == OpCodes.Ldloca || instr.OpCode == OpCodes.Ldloca_S)
			{
				value = ILPatternMatchingExt.VarToIndex(instr.Operand);
				return true;
			}
			value = 0;
			return false;
		}

		// Token: 0x060029A9 RID: 10665 RVA: 0x0008BAA8 File Offset: 0x00089CA8
		public static bool MatchLdcI4(this Instruction instr, out int value)
		{
			Helpers.ThrowIfArgumentNull<Instruction>(instr, "instr");
			if (instr.OpCode == OpCodes.Ldc_I4)
			{
				value = (int)instr.Operand;
				return true;
			}
			if (instr.OpCode == OpCodes.Ldc_I4_S)
			{
				value = (int)((sbyte)instr.Operand);
				return true;
			}
			if (instr.OpCode == OpCodes.Ldc_I4_0)
			{
				value = 0;
				return true;
			}
			if (instr.OpCode == OpCodes.Ldc_I4_1)
			{
				value = 1;
				return true;
			}
			if (instr.OpCode == OpCodes.Ldc_I4_2)
			{
				value = 2;
				return true;
			}
			if (instr.OpCode == OpCodes.Ldc_I4_3)
			{
				value = 3;
				return true;
			}
			if (instr.OpCode == OpCodes.Ldc_I4_4)
			{
				value = 4;
				return true;
			}
			if (instr.OpCode == OpCodes.Ldc_I4_5)
			{
				value = 5;
				return true;
			}
			if (instr.OpCode == OpCodes.Ldc_I4_6)
			{
				value = 6;
				return true;
			}
			if (instr.OpCode == OpCodes.Ldc_I4_7)
			{
				value = 7;
				return true;
			}
			if (instr.OpCode == OpCodes.Ldc_I4_8)
			{
				value = 8;
				return true;
			}
			if (instr.OpCode == OpCodes.Ldc_I4_M1)
			{
				value = -1;
				return true;
			}
			value = 0;
			return false;
		}

		// Token: 0x060029AA RID: 10666 RVA: 0x0008BBEC File Offset: 0x00089DEC
		public static bool MatchCallOrCallvirt(this Instruction instr, [MaybeNullWhen(false)] out MethodReference value)
		{
			Helpers.ThrowIfArgumentNull<Instruction>(instr, "instr");
			if (instr.OpCode == OpCodes.Call || instr.OpCode == OpCodes.Callvirt)
			{
				MethodReference methodReference = instr.Operand as MethodReference;
				if (methodReference != null)
				{
					value = methodReference;
					return true;
				}
			}
			value = null;
			return false;
		}

		// Token: 0x060029AB RID: 10667 RVA: 0x0008BC40 File Offset: 0x00089E40
		public static bool MatchNewobj(this Instruction instr, Type type)
		{
			MethodReference methodReference;
			return instr.MatchNewobj(out methodReference) && methodReference.DeclaringType.Is(type);
		}

		// Token: 0x060029AC RID: 10668 RVA: 0x0008BC65 File Offset: 0x00089E65
		public static bool MatchNewobj<[Nullable(2)] T>(this Instruction instr)
		{
			return instr.MatchNewobj(typeof(T));
		}

		// Token: 0x060029AD RID: 10669 RVA: 0x0008BC78 File Offset: 0x00089E78
		public static bool MatchNewobj(this Instruction instr, string typeFullName)
		{
			MethodReference methodReference;
			return instr.MatchNewobj(out methodReference) && methodReference.DeclaringType.Is(typeFullName);
		}

		// Token: 0x060029AE RID: 10670 RVA: 0x0008BC9D File Offset: 0x00089E9D
		public static bool MatchAdd(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Add;
		}

		// Token: 0x060029AF RID: 10671 RVA: 0x0008BCB9 File Offset: 0x00089EB9
		public static bool MatchAddOvf(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Add_Ovf;
		}

		// Token: 0x060029B0 RID: 10672 RVA: 0x0008BCD5 File Offset: 0x00089ED5
		public static bool MatchAddOvfUn(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Add_Ovf_Un;
		}

		// Token: 0x060029B1 RID: 10673 RVA: 0x0008BCF1 File Offset: 0x00089EF1
		public static bool MatchAnd(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.And;
		}

		// Token: 0x060029B2 RID: 10674 RVA: 0x0008BD0D File Offset: 0x00089F0D
		public static bool MatchArglist(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Arglist;
		}

		// Token: 0x060029B3 RID: 10675 RVA: 0x0008BD2C File Offset: 0x00089F2C
		public static bool MatchBeq(this Instruction instr, [MaybeNullWhen(false)] out ILLabel value)
		{
			if (Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Beq || instr.OpCode == OpCodes.Beq_S)
			{
				ILLabel illabel = instr.Operand as ILLabel;
				if (illabel != null)
				{
					value = illabel;
					return true;
				}
			}
			value = null;
			return false;
		}

		// Token: 0x060029B4 RID: 10676 RVA: 0x0008BD80 File Offset: 0x00089F80
		public static bool MatchBeq(this Instruction instr, ILLabel value)
		{
			ILLabel illabel;
			return instr.MatchBeq(out illabel) && ILPatternMatchingExt.IsEquivalent(illabel, value);
		}

		// Token: 0x060029B5 RID: 10677 RVA: 0x0008BDA0 File Offset: 0x00089FA0
		public static bool MatchBeq(this Instruction instr, Instruction value)
		{
			ILLabel illabel;
			return instr.MatchBeq(out illabel) && ILPatternMatchingExt.IsEquivalent(illabel, value);
		}

		// Token: 0x060029B6 RID: 10678 RVA: 0x0008BDC0 File Offset: 0x00089FC0
		public static bool MatchBge(this Instruction instr, [MaybeNullWhen(false)] out ILLabel value)
		{
			if (Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Bge || instr.OpCode == OpCodes.Bge_S)
			{
				ILLabel illabel = instr.Operand as ILLabel;
				if (illabel != null)
				{
					value = illabel;
					return true;
				}
			}
			value = null;
			return false;
		}

		// Token: 0x060029B7 RID: 10679 RVA: 0x0008BE14 File Offset: 0x0008A014
		public static bool MatchBge(this Instruction instr, ILLabel value)
		{
			ILLabel illabel;
			return instr.MatchBge(out illabel) && ILPatternMatchingExt.IsEquivalent(illabel, value);
		}

		// Token: 0x060029B8 RID: 10680 RVA: 0x0008BE34 File Offset: 0x0008A034
		public static bool MatchBge(this Instruction instr, Instruction value)
		{
			ILLabel illabel;
			return instr.MatchBge(out illabel) && ILPatternMatchingExt.IsEquivalent(illabel, value);
		}

		// Token: 0x060029B9 RID: 10681 RVA: 0x0008BE54 File Offset: 0x0008A054
		public static bool MatchBgeUn(this Instruction instr, [MaybeNullWhen(false)] out ILLabel value)
		{
			if (Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Bge_Un || instr.OpCode == OpCodes.Bge_Un_S)
			{
				ILLabel illabel = instr.Operand as ILLabel;
				if (illabel != null)
				{
					value = illabel;
					return true;
				}
			}
			value = null;
			return false;
		}

		// Token: 0x060029BA RID: 10682 RVA: 0x0008BEA8 File Offset: 0x0008A0A8
		public static bool MatchBgeUn(this Instruction instr, ILLabel value)
		{
			ILLabel illabel;
			return instr.MatchBgeUn(out illabel) && ILPatternMatchingExt.IsEquivalent(illabel, value);
		}

		// Token: 0x060029BB RID: 10683 RVA: 0x0008BEC8 File Offset: 0x0008A0C8
		public static bool MatchBgeUn(this Instruction instr, Instruction value)
		{
			ILLabel illabel;
			return instr.MatchBgeUn(out illabel) && ILPatternMatchingExt.IsEquivalent(illabel, value);
		}

		// Token: 0x060029BC RID: 10684 RVA: 0x0008BEE8 File Offset: 0x0008A0E8
		public static bool MatchBgt(this Instruction instr, [MaybeNullWhen(false)] out ILLabel value)
		{
			if (Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Bgt || instr.OpCode == OpCodes.Bgt_S)
			{
				ILLabel illabel = instr.Operand as ILLabel;
				if (illabel != null)
				{
					value = illabel;
					return true;
				}
			}
			value = null;
			return false;
		}

		// Token: 0x060029BD RID: 10685 RVA: 0x0008BF3C File Offset: 0x0008A13C
		public static bool MatchBgt(this Instruction instr, ILLabel value)
		{
			ILLabel illabel;
			return instr.MatchBgt(out illabel) && ILPatternMatchingExt.IsEquivalent(illabel, value);
		}

		// Token: 0x060029BE RID: 10686 RVA: 0x0008BF5C File Offset: 0x0008A15C
		public static bool MatchBgt(this Instruction instr, Instruction value)
		{
			ILLabel illabel;
			return instr.MatchBgt(out illabel) && ILPatternMatchingExt.IsEquivalent(illabel, value);
		}

		// Token: 0x060029BF RID: 10687 RVA: 0x0008BF7C File Offset: 0x0008A17C
		public static bool MatchBgtUn(this Instruction instr, [MaybeNullWhen(false)] out ILLabel value)
		{
			if (Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Bgt_Un || instr.OpCode == OpCodes.Bgt_Un_S)
			{
				ILLabel illabel = instr.Operand as ILLabel;
				if (illabel != null)
				{
					value = illabel;
					return true;
				}
			}
			value = null;
			return false;
		}

		// Token: 0x060029C0 RID: 10688 RVA: 0x0008BFD0 File Offset: 0x0008A1D0
		public static bool MatchBgtUn(this Instruction instr, ILLabel value)
		{
			ILLabel illabel;
			return instr.MatchBgtUn(out illabel) && ILPatternMatchingExt.IsEquivalent(illabel, value);
		}

		// Token: 0x060029C1 RID: 10689 RVA: 0x0008BFF0 File Offset: 0x0008A1F0
		public static bool MatchBgtUn(this Instruction instr, Instruction value)
		{
			ILLabel illabel;
			return instr.MatchBgtUn(out illabel) && ILPatternMatchingExt.IsEquivalent(illabel, value);
		}

		// Token: 0x060029C2 RID: 10690 RVA: 0x0008C010 File Offset: 0x0008A210
		public static bool MatchBle(this Instruction instr, [MaybeNullWhen(false)] out ILLabel value)
		{
			if (Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Ble || instr.OpCode == OpCodes.Ble_S)
			{
				ILLabel illabel = instr.Operand as ILLabel;
				if (illabel != null)
				{
					value = illabel;
					return true;
				}
			}
			value = null;
			return false;
		}

		// Token: 0x060029C3 RID: 10691 RVA: 0x0008C064 File Offset: 0x0008A264
		public static bool MatchBle(this Instruction instr, ILLabel value)
		{
			ILLabel illabel;
			return instr.MatchBle(out illabel) && ILPatternMatchingExt.IsEquivalent(illabel, value);
		}

		// Token: 0x060029C4 RID: 10692 RVA: 0x0008C084 File Offset: 0x0008A284
		public static bool MatchBle(this Instruction instr, Instruction value)
		{
			ILLabel illabel;
			return instr.MatchBle(out illabel) && ILPatternMatchingExt.IsEquivalent(illabel, value);
		}

		// Token: 0x060029C5 RID: 10693 RVA: 0x0008C0A4 File Offset: 0x0008A2A4
		public static bool MatchBleUn(this Instruction instr, [MaybeNullWhen(false)] out ILLabel value)
		{
			if (Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Ble_Un || instr.OpCode == OpCodes.Ble_Un_S)
			{
				ILLabel illabel = instr.Operand as ILLabel;
				if (illabel != null)
				{
					value = illabel;
					return true;
				}
			}
			value = null;
			return false;
		}

		// Token: 0x060029C6 RID: 10694 RVA: 0x0008C0F8 File Offset: 0x0008A2F8
		public static bool MatchBleUn(this Instruction instr, ILLabel value)
		{
			ILLabel illabel;
			return instr.MatchBleUn(out illabel) && ILPatternMatchingExt.IsEquivalent(illabel, value);
		}

		// Token: 0x060029C7 RID: 10695 RVA: 0x0008C118 File Offset: 0x0008A318
		public static bool MatchBleUn(this Instruction instr, Instruction value)
		{
			ILLabel illabel;
			return instr.MatchBleUn(out illabel) && ILPatternMatchingExt.IsEquivalent(illabel, value);
		}

		// Token: 0x060029C8 RID: 10696 RVA: 0x0008C138 File Offset: 0x0008A338
		public static bool MatchBlt(this Instruction instr, [MaybeNullWhen(false)] out ILLabel value)
		{
			if (Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Blt || instr.OpCode == OpCodes.Blt_S)
			{
				ILLabel illabel = instr.Operand as ILLabel;
				if (illabel != null)
				{
					value = illabel;
					return true;
				}
			}
			value = null;
			return false;
		}

		// Token: 0x060029C9 RID: 10697 RVA: 0x0008C18C File Offset: 0x0008A38C
		public static bool MatchBlt(this Instruction instr, ILLabel value)
		{
			ILLabel illabel;
			return instr.MatchBlt(out illabel) && ILPatternMatchingExt.IsEquivalent(illabel, value);
		}

		// Token: 0x060029CA RID: 10698 RVA: 0x0008C1AC File Offset: 0x0008A3AC
		public static bool MatchBlt(this Instruction instr, Instruction value)
		{
			ILLabel illabel;
			return instr.MatchBlt(out illabel) && ILPatternMatchingExt.IsEquivalent(illabel, value);
		}

		// Token: 0x060029CB RID: 10699 RVA: 0x0008C1CC File Offset: 0x0008A3CC
		public static bool MatchBltUn(this Instruction instr, [MaybeNullWhen(false)] out ILLabel value)
		{
			if (Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Blt_Un || instr.OpCode == OpCodes.Blt_Un_S)
			{
				ILLabel illabel = instr.Operand as ILLabel;
				if (illabel != null)
				{
					value = illabel;
					return true;
				}
			}
			value = null;
			return false;
		}

		// Token: 0x060029CC RID: 10700 RVA: 0x0008C220 File Offset: 0x0008A420
		public static bool MatchBltUn(this Instruction instr, ILLabel value)
		{
			ILLabel illabel;
			return instr.MatchBltUn(out illabel) && ILPatternMatchingExt.IsEquivalent(illabel, value);
		}

		// Token: 0x060029CD RID: 10701 RVA: 0x0008C240 File Offset: 0x0008A440
		public static bool MatchBltUn(this Instruction instr, Instruction value)
		{
			ILLabel illabel;
			return instr.MatchBltUn(out illabel) && ILPatternMatchingExt.IsEquivalent(illabel, value);
		}

		// Token: 0x060029CE RID: 10702 RVA: 0x0008C260 File Offset: 0x0008A460
		public static bool MatchBneUn(this Instruction instr, [MaybeNullWhen(false)] out ILLabel value)
		{
			if (Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Bne_Un || instr.OpCode == OpCodes.Bne_Un_S)
			{
				ILLabel illabel = instr.Operand as ILLabel;
				if (illabel != null)
				{
					value = illabel;
					return true;
				}
			}
			value = null;
			return false;
		}

		// Token: 0x060029CF RID: 10703 RVA: 0x0008C2B4 File Offset: 0x0008A4B4
		public static bool MatchBneUn(this Instruction instr, ILLabel value)
		{
			ILLabel illabel;
			return instr.MatchBneUn(out illabel) && ILPatternMatchingExt.IsEquivalent(illabel, value);
		}

		// Token: 0x060029D0 RID: 10704 RVA: 0x0008C2D4 File Offset: 0x0008A4D4
		public static bool MatchBneUn(this Instruction instr, Instruction value)
		{
			ILLabel illabel;
			return instr.MatchBneUn(out illabel) && ILPatternMatchingExt.IsEquivalent(illabel, value);
		}

		// Token: 0x060029D1 RID: 10705 RVA: 0x0008C2F4 File Offset: 0x0008A4F4
		public static bool MatchBox(this Instruction instr, [MaybeNullWhen(false)] out TypeReference value)
		{
			if (Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Box)
			{
				TypeReference typeReference = instr.Operand as TypeReference;
				if (typeReference != null)
				{
					value = typeReference;
					return true;
				}
			}
			value = null;
			return false;
		}

		// Token: 0x060029D2 RID: 10706 RVA: 0x0008C338 File Offset: 0x0008A538
		public static bool MatchBox(this Instruction instr, TypeReference value)
		{
			TypeReference typeReference;
			return instr.MatchBox(out typeReference) && ILPatternMatchingExt.IsEquivalent(typeReference, value);
		}

		// Token: 0x060029D3 RID: 10707 RVA: 0x0008C358 File Offset: 0x0008A558
		public static bool MatchBox(this Instruction instr, Type value)
		{
			TypeReference typeReference;
			return instr.MatchBox(out typeReference) && ILPatternMatchingExt.IsEquivalent(typeReference, value);
		}

		// Token: 0x060029D4 RID: 10708 RVA: 0x0008C378 File Offset: 0x0008A578
		public static bool MatchBox<[Nullable(2)] T>(this Instruction instr)
		{
			return instr.MatchBox(typeof(T));
		}

		// Token: 0x060029D5 RID: 10709 RVA: 0x0008C38C File Offset: 0x0008A58C
		public static bool MatchBox(this Instruction instr, string typeFullName)
		{
			TypeReference typeReference;
			return instr.MatchBox(out typeReference) && typeReference.Is(typeFullName);
		}

		// Token: 0x060029D6 RID: 10710 RVA: 0x0008C3AC File Offset: 0x0008A5AC
		public static bool MatchBr(this Instruction instr, [MaybeNullWhen(false)] out ILLabel value)
		{
			if (Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Br || instr.OpCode == OpCodes.Br_S)
			{
				ILLabel illabel = instr.Operand as ILLabel;
				if (illabel != null)
				{
					value = illabel;
					return true;
				}
			}
			value = null;
			return false;
		}

		// Token: 0x060029D7 RID: 10711 RVA: 0x0008C400 File Offset: 0x0008A600
		public static bool MatchBr(this Instruction instr, ILLabel value)
		{
			ILLabel illabel;
			return instr.MatchBr(out illabel) && ILPatternMatchingExt.IsEquivalent(illabel, value);
		}

		// Token: 0x060029D8 RID: 10712 RVA: 0x0008C420 File Offset: 0x0008A620
		public static bool MatchBr(this Instruction instr, Instruction value)
		{
			ILLabel illabel;
			return instr.MatchBr(out illabel) && ILPatternMatchingExt.IsEquivalent(illabel, value);
		}

		// Token: 0x060029D9 RID: 10713 RVA: 0x0008C440 File Offset: 0x0008A640
		public static bool MatchBreak(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Break;
		}

		// Token: 0x060029DA RID: 10714 RVA: 0x0008C45C File Offset: 0x0008A65C
		public static bool MatchBrfalse(this Instruction instr, [MaybeNullWhen(false)] out ILLabel value)
		{
			if (Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Brfalse || instr.OpCode == OpCodes.Brfalse_S)
			{
				ILLabel illabel = instr.Operand as ILLabel;
				if (illabel != null)
				{
					value = illabel;
					return true;
				}
			}
			value = null;
			return false;
		}

		// Token: 0x060029DB RID: 10715 RVA: 0x0008C4B0 File Offset: 0x0008A6B0
		public static bool MatchBrfalse(this Instruction instr, ILLabel value)
		{
			ILLabel illabel;
			return instr.MatchBrfalse(out illabel) && ILPatternMatchingExt.IsEquivalent(illabel, value);
		}

		// Token: 0x060029DC RID: 10716 RVA: 0x0008C4D0 File Offset: 0x0008A6D0
		public static bool MatchBrfalse(this Instruction instr, Instruction value)
		{
			ILLabel illabel;
			return instr.MatchBrfalse(out illabel) && ILPatternMatchingExt.IsEquivalent(illabel, value);
		}

		// Token: 0x060029DD RID: 10717 RVA: 0x0008C4F0 File Offset: 0x0008A6F0
		public static bool MatchBrtrue(this Instruction instr, [MaybeNullWhen(false)] out ILLabel value)
		{
			if (Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Brtrue || instr.OpCode == OpCodes.Brtrue_S)
			{
				ILLabel illabel = instr.Operand as ILLabel;
				if (illabel != null)
				{
					value = illabel;
					return true;
				}
			}
			value = null;
			return false;
		}

		// Token: 0x060029DE RID: 10718 RVA: 0x0008C544 File Offset: 0x0008A744
		public static bool MatchBrtrue(this Instruction instr, ILLabel value)
		{
			ILLabel illabel;
			return instr.MatchBrtrue(out illabel) && ILPatternMatchingExt.IsEquivalent(illabel, value);
		}

		// Token: 0x060029DF RID: 10719 RVA: 0x0008C564 File Offset: 0x0008A764
		public static bool MatchBrtrue(this Instruction instr, Instruction value)
		{
			ILLabel illabel;
			return instr.MatchBrtrue(out illabel) && ILPatternMatchingExt.IsEquivalent(illabel, value);
		}

		// Token: 0x060029E0 RID: 10720 RVA: 0x0008C584 File Offset: 0x0008A784
		public static bool MatchCall(this Instruction instr, [MaybeNullWhen(false)] out MethodReference value)
		{
			if (Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Call)
			{
				MethodReference methodReference = instr.Operand as MethodReference;
				if (methodReference != null)
				{
					value = methodReference;
					return true;
				}
			}
			value = null;
			return false;
		}

		// Token: 0x060029E1 RID: 10721 RVA: 0x0008C5C8 File Offset: 0x0008A7C8
		public static bool MatchCall(this Instruction instr, MethodReference value)
		{
			MethodReference methodReference;
			return instr.MatchCall(out methodReference) && ILPatternMatchingExt.IsEquivalent(methodReference, value);
		}

		// Token: 0x060029E2 RID: 10722 RVA: 0x0008C5E8 File Offset: 0x0008A7E8
		public static bool MatchCall(this Instruction instr, MethodBase value)
		{
			MethodReference methodReference;
			return instr.MatchCall(out methodReference) && ILPatternMatchingExt.IsEquivalent(methodReference, value);
		}

		// Token: 0x060029E3 RID: 10723 RVA: 0x0008C608 File Offset: 0x0008A808
		public static bool MatchCall(this Instruction instr, Type type, string name)
		{
			MethodReference methodReference;
			return instr.MatchCall(out methodReference) && ILPatternMatchingExt.IsEquivalent(methodReference, type, name);
		}

		// Token: 0x060029E4 RID: 10724 RVA: 0x0008C629 File Offset: 0x0008A829
		public static bool MatchCall<[Nullable(2)] T>(this Instruction instr, string name)
		{
			return instr.MatchCall(typeof(T), name);
		}

		// Token: 0x060029E5 RID: 10725 RVA: 0x0008C63C File Offset: 0x0008A83C
		public static bool MatchCall(this Instruction instr, string typeFullName, string name)
		{
			MethodReference methodReference;
			return instr.MatchCall(out methodReference) && methodReference.Is(typeFullName, name);
		}

		// Token: 0x060029E6 RID: 10726 RVA: 0x0008C660 File Offset: 0x0008A860
		public static bool MatchCalli(this Instruction instr, [MaybeNullWhen(false)] out IMethodSignature value)
		{
			if (Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Calli)
			{
				IMethodSignature methodSignature = instr.Operand as IMethodSignature;
				if (methodSignature != null)
				{
					value = methodSignature;
					return true;
				}
			}
			value = null;
			return false;
		}

		// Token: 0x060029E7 RID: 10727 RVA: 0x0008C6A4 File Offset: 0x0008A8A4
		public static bool MatchCalli(this Instruction instr, IMethodSignature value)
		{
			IMethodSignature methodSignature;
			return instr.MatchCalli(out methodSignature) && ILPatternMatchingExt.IsEquivalent(methodSignature, value);
		}

		// Token: 0x060029E8 RID: 10728 RVA: 0x0008C6C4 File Offset: 0x0008A8C4
		public static bool MatchCallvirt(this Instruction instr, [MaybeNullWhen(false)] out MethodReference value)
		{
			if (Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Callvirt)
			{
				MethodReference methodReference = instr.Operand as MethodReference;
				if (methodReference != null)
				{
					value = methodReference;
					return true;
				}
			}
			value = null;
			return false;
		}

		// Token: 0x060029E9 RID: 10729 RVA: 0x0008C708 File Offset: 0x0008A908
		public static bool MatchCallvirt(this Instruction instr, MethodReference value)
		{
			MethodReference methodReference;
			return instr.MatchCallvirt(out methodReference) && ILPatternMatchingExt.IsEquivalent(methodReference, value);
		}

		// Token: 0x060029EA RID: 10730 RVA: 0x0008C728 File Offset: 0x0008A928
		public static bool MatchCallvirt(this Instruction instr, MethodBase value)
		{
			MethodReference methodReference;
			return instr.MatchCallvirt(out methodReference) && ILPatternMatchingExt.IsEquivalent(methodReference, value);
		}

		// Token: 0x060029EB RID: 10731 RVA: 0x0008C748 File Offset: 0x0008A948
		public static bool MatchCallvirt(this Instruction instr, Type type, string name)
		{
			MethodReference methodReference;
			return instr.MatchCallvirt(out methodReference) && ILPatternMatchingExt.IsEquivalent(methodReference, type, name);
		}

		// Token: 0x060029EC RID: 10732 RVA: 0x0008C769 File Offset: 0x0008A969
		public static bool MatchCallvirt<[Nullable(2)] T>(this Instruction instr, string name)
		{
			return instr.MatchCallvirt(typeof(T), name);
		}

		// Token: 0x060029ED RID: 10733 RVA: 0x0008C77C File Offset: 0x0008A97C
		public static bool MatchCallvirt(this Instruction instr, string typeFullName, string name)
		{
			MethodReference methodReference;
			return instr.MatchCallvirt(out methodReference) && methodReference.Is(typeFullName, name);
		}

		// Token: 0x060029EE RID: 10734 RVA: 0x0008C7A0 File Offset: 0x0008A9A0
		public static bool MatchCallOrCallvirt(this Instruction instr, MethodReference value)
		{
			MethodReference methodReference;
			return instr.MatchCallOrCallvirt(out methodReference) && ILPatternMatchingExt.IsEquivalent(methodReference, value);
		}

		// Token: 0x060029EF RID: 10735 RVA: 0x0008C7C0 File Offset: 0x0008A9C0
		public static bool MatchCallOrCallvirt(this Instruction instr, MethodBase value)
		{
			MethodReference methodReference;
			return instr.MatchCallOrCallvirt(out methodReference) && ILPatternMatchingExt.IsEquivalent(methodReference, value);
		}

		// Token: 0x060029F0 RID: 10736 RVA: 0x0008C7E0 File Offset: 0x0008A9E0
		public static bool MatchCallOrCallvirt(this Instruction instr, Type type, string name)
		{
			MethodReference methodReference;
			return instr.MatchCallOrCallvirt(out methodReference) && ILPatternMatchingExt.IsEquivalent(methodReference, type, name);
		}

		// Token: 0x060029F1 RID: 10737 RVA: 0x0008C801 File Offset: 0x0008AA01
		public static bool MatchCallOrCallvirt<[Nullable(2)] T>(this Instruction instr, string name)
		{
			return instr.MatchCallOrCallvirt(typeof(T), name);
		}

		// Token: 0x060029F2 RID: 10738 RVA: 0x0008C814 File Offset: 0x0008AA14
		public static bool MatchCallOrCallvirt(this Instruction instr, string typeFullName, string name)
		{
			MethodReference methodReference;
			return instr.MatchCallOrCallvirt(out methodReference) && methodReference.Is(typeFullName, name);
		}

		// Token: 0x060029F3 RID: 10739 RVA: 0x0008C838 File Offset: 0x0008AA38
		public static bool MatchCastclass(this Instruction instr, [MaybeNullWhen(false)] out TypeReference value)
		{
			if (Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Castclass)
			{
				TypeReference typeReference = instr.Operand as TypeReference;
				if (typeReference != null)
				{
					value = typeReference;
					return true;
				}
			}
			value = null;
			return false;
		}

		// Token: 0x060029F4 RID: 10740 RVA: 0x0008C87C File Offset: 0x0008AA7C
		public static bool MatchCastclass(this Instruction instr, TypeReference value)
		{
			TypeReference typeReference;
			return instr.MatchCastclass(out typeReference) && ILPatternMatchingExt.IsEquivalent(typeReference, value);
		}

		// Token: 0x060029F5 RID: 10741 RVA: 0x0008C89C File Offset: 0x0008AA9C
		public static bool MatchCastclass(this Instruction instr, Type value)
		{
			TypeReference typeReference;
			return instr.MatchCastclass(out typeReference) && ILPatternMatchingExt.IsEquivalent(typeReference, value);
		}

		// Token: 0x060029F6 RID: 10742 RVA: 0x0008C8BC File Offset: 0x0008AABC
		public static bool MatchCastclass<[Nullable(2)] T>(this Instruction instr)
		{
			return instr.MatchCastclass(typeof(T));
		}

		// Token: 0x060029F7 RID: 10743 RVA: 0x0008C8D0 File Offset: 0x0008AAD0
		public static bool MatchCastclass(this Instruction instr, string typeFullName)
		{
			TypeReference typeReference;
			return instr.MatchCastclass(out typeReference) && typeReference.Is(typeFullName);
		}

		// Token: 0x060029F8 RID: 10744 RVA: 0x0008C8F0 File Offset: 0x0008AAF0
		public static bool MatchCeq(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Ceq;
		}

		// Token: 0x060029F9 RID: 10745 RVA: 0x0008C90C File Offset: 0x0008AB0C
		public static bool MatchCgt(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Cgt;
		}

		// Token: 0x060029FA RID: 10746 RVA: 0x0008C928 File Offset: 0x0008AB28
		public static bool MatchCgtUn(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Cgt_Un;
		}

		// Token: 0x060029FB RID: 10747 RVA: 0x0008C944 File Offset: 0x0008AB44
		public static bool MatchCkfinite(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Ckfinite;
		}

		// Token: 0x060029FC RID: 10748 RVA: 0x0008C960 File Offset: 0x0008AB60
		public static bool MatchClt(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Clt;
		}

		// Token: 0x060029FD RID: 10749 RVA: 0x0008C97C File Offset: 0x0008AB7C
		public static bool MatchCltUn(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Clt_Un;
		}

		// Token: 0x060029FE RID: 10750 RVA: 0x0008C998 File Offset: 0x0008AB98
		public static bool MatchConstrained(this Instruction instr, [MaybeNullWhen(false)] out TypeReference value)
		{
			if (Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Constrained)
			{
				TypeReference typeReference = instr.Operand as TypeReference;
				if (typeReference != null)
				{
					value = typeReference;
					return true;
				}
			}
			value = null;
			return false;
		}

		// Token: 0x060029FF RID: 10751 RVA: 0x0008C9DC File Offset: 0x0008ABDC
		public static bool MatchConstrained(this Instruction instr, TypeReference value)
		{
			TypeReference typeReference;
			return instr.MatchConstrained(out typeReference) && ILPatternMatchingExt.IsEquivalent(typeReference, value);
		}

		// Token: 0x06002A00 RID: 10752 RVA: 0x0008C9FC File Offset: 0x0008ABFC
		public static bool MatchConstrained(this Instruction instr, Type value)
		{
			TypeReference typeReference;
			return instr.MatchConstrained(out typeReference) && ILPatternMatchingExt.IsEquivalent(typeReference, value);
		}

		// Token: 0x06002A01 RID: 10753 RVA: 0x0008CA1C File Offset: 0x0008AC1C
		public static bool MatchConstrained<[Nullable(2)] T>(this Instruction instr)
		{
			return instr.MatchConstrained(typeof(T));
		}

		// Token: 0x06002A02 RID: 10754 RVA: 0x0008CA30 File Offset: 0x0008AC30
		public static bool MatchConstrained(this Instruction instr, string typeFullName)
		{
			TypeReference typeReference;
			return instr.MatchConstrained(out typeReference) && typeReference.Is(typeFullName);
		}

		// Token: 0x06002A03 RID: 10755 RVA: 0x0008CA50 File Offset: 0x0008AC50
		public static bool MatchConvI(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Conv_I;
		}

		// Token: 0x06002A04 RID: 10756 RVA: 0x0008CA6C File Offset: 0x0008AC6C
		public static bool MatchConvI1(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Conv_I1;
		}

		// Token: 0x06002A05 RID: 10757 RVA: 0x0008CA88 File Offset: 0x0008AC88
		public static bool MatchConvI2(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Conv_I2;
		}

		// Token: 0x06002A06 RID: 10758 RVA: 0x0008CAA4 File Offset: 0x0008ACA4
		public static bool MatchConvI4(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Conv_I4;
		}

		// Token: 0x06002A07 RID: 10759 RVA: 0x0008CAC0 File Offset: 0x0008ACC0
		public static bool MatchConvI8(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Conv_I8;
		}

		// Token: 0x06002A08 RID: 10760 RVA: 0x0008CADC File Offset: 0x0008ACDC
		public static bool MatchConvOvfI(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Conv_Ovf_I;
		}

		// Token: 0x06002A09 RID: 10761 RVA: 0x0008CAF8 File Offset: 0x0008ACF8
		public static bool MatchConvOvfIUn(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Conv_Ovf_I_Un;
		}

		// Token: 0x06002A0A RID: 10762 RVA: 0x0008CB14 File Offset: 0x0008AD14
		public static bool MatchConvOvfI1(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Conv_Ovf_I1;
		}

		// Token: 0x06002A0B RID: 10763 RVA: 0x0008CB30 File Offset: 0x0008AD30
		public static bool MatchConvOvfI1Un(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Conv_Ovf_I1_Un;
		}

		// Token: 0x06002A0C RID: 10764 RVA: 0x0008CB4C File Offset: 0x0008AD4C
		public static bool MatchConvOvfI2(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Conv_Ovf_I2;
		}

		// Token: 0x06002A0D RID: 10765 RVA: 0x0008CB68 File Offset: 0x0008AD68
		public static bool MatchConvOvfI2Un(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Conv_Ovf_I2_Un;
		}

		// Token: 0x06002A0E RID: 10766 RVA: 0x0008CB84 File Offset: 0x0008AD84
		public static bool MatchConvOvfI4(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Conv_Ovf_I4;
		}

		// Token: 0x06002A0F RID: 10767 RVA: 0x0008CBA0 File Offset: 0x0008ADA0
		public static bool MatchConvOvfI4Un(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Conv_Ovf_I4_Un;
		}

		// Token: 0x06002A10 RID: 10768 RVA: 0x0008CBBC File Offset: 0x0008ADBC
		public static bool MatchConvOvfI8(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Conv_Ovf_I8;
		}

		// Token: 0x06002A11 RID: 10769 RVA: 0x0008CBD8 File Offset: 0x0008ADD8
		public static bool MatchConvOvfI8Un(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Conv_Ovf_I8_Un;
		}

		// Token: 0x06002A12 RID: 10770 RVA: 0x0008CBF4 File Offset: 0x0008ADF4
		public static bool MatchConvOvfU(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Conv_Ovf_U;
		}

		// Token: 0x06002A13 RID: 10771 RVA: 0x0008CC10 File Offset: 0x0008AE10
		public static bool MatchConvOvfUUn(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Conv_Ovf_U_Un;
		}

		// Token: 0x06002A14 RID: 10772 RVA: 0x0008CC2C File Offset: 0x0008AE2C
		public static bool MatchConvOvfU1(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Conv_Ovf_U1;
		}

		// Token: 0x06002A15 RID: 10773 RVA: 0x0008CC48 File Offset: 0x0008AE48
		public static bool MatchConvOvfU1Un(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Conv_Ovf_U1_Un;
		}

		// Token: 0x06002A16 RID: 10774 RVA: 0x0008CC64 File Offset: 0x0008AE64
		public static bool MatchConvOvfU2(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Conv_Ovf_U2;
		}

		// Token: 0x06002A17 RID: 10775 RVA: 0x0008CC80 File Offset: 0x0008AE80
		public static bool MatchConvOvfU2Un(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Conv_Ovf_U2_Un;
		}

		// Token: 0x06002A18 RID: 10776 RVA: 0x0008CC9C File Offset: 0x0008AE9C
		public static bool MatchConvOvfU4(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Conv_Ovf_U4;
		}

		// Token: 0x06002A19 RID: 10777 RVA: 0x0008CCB8 File Offset: 0x0008AEB8
		public static bool MatchConvOvfU4Un(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Conv_Ovf_U4_Un;
		}

		// Token: 0x06002A1A RID: 10778 RVA: 0x0008CCD4 File Offset: 0x0008AED4
		public static bool MatchConvOvfU8(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Conv_Ovf_U8;
		}

		// Token: 0x06002A1B RID: 10779 RVA: 0x0008CCF0 File Offset: 0x0008AEF0
		public static bool MatchConvOvfU8Un(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Conv_Ovf_U8_Un;
		}

		// Token: 0x06002A1C RID: 10780 RVA: 0x0008CD0C File Offset: 0x0008AF0C
		public static bool MatchConvRUn(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Conv_R_Un;
		}

		// Token: 0x06002A1D RID: 10781 RVA: 0x0008CD28 File Offset: 0x0008AF28
		public static bool MatchConvR4(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Conv_R4;
		}

		// Token: 0x06002A1E RID: 10782 RVA: 0x0008CD44 File Offset: 0x0008AF44
		public static bool MatchConvR8(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Conv_R8;
		}

		// Token: 0x06002A1F RID: 10783 RVA: 0x0008CD60 File Offset: 0x0008AF60
		public static bool MatchConvU(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Conv_U;
		}

		// Token: 0x06002A20 RID: 10784 RVA: 0x0008CD7C File Offset: 0x0008AF7C
		public static bool MatchConvU1(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Conv_U1;
		}

		// Token: 0x06002A21 RID: 10785 RVA: 0x0008CD98 File Offset: 0x0008AF98
		public static bool MatchConvU2(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Conv_U2;
		}

		// Token: 0x06002A22 RID: 10786 RVA: 0x0008CDB4 File Offset: 0x0008AFB4
		public static bool MatchConvU4(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Conv_U4;
		}

		// Token: 0x06002A23 RID: 10787 RVA: 0x0008CDD0 File Offset: 0x0008AFD0
		public static bool MatchConvU8(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Conv_U8;
		}

		// Token: 0x06002A24 RID: 10788 RVA: 0x0008CDEC File Offset: 0x0008AFEC
		public static bool MatchCpblk(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Cpblk;
		}

		// Token: 0x06002A25 RID: 10789 RVA: 0x0008CE08 File Offset: 0x0008B008
		public static bool MatchCpobj(this Instruction instr, [MaybeNullWhen(false)] out TypeReference value)
		{
			if (Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Cpobj)
			{
				TypeReference typeReference = instr.Operand as TypeReference;
				if (typeReference != null)
				{
					value = typeReference;
					return true;
				}
			}
			value = null;
			return false;
		}

		// Token: 0x06002A26 RID: 10790 RVA: 0x0008CE4C File Offset: 0x0008B04C
		public static bool MatchCpobj(this Instruction instr, TypeReference value)
		{
			TypeReference typeReference;
			return instr.MatchCpobj(out typeReference) && ILPatternMatchingExt.IsEquivalent(typeReference, value);
		}

		// Token: 0x06002A27 RID: 10791 RVA: 0x0008CE6C File Offset: 0x0008B06C
		public static bool MatchCpobj(this Instruction instr, Type value)
		{
			TypeReference typeReference;
			return instr.MatchCpobj(out typeReference) && ILPatternMatchingExt.IsEquivalent(typeReference, value);
		}

		// Token: 0x06002A28 RID: 10792 RVA: 0x0008CE8C File Offset: 0x0008B08C
		public static bool MatchCpobj<[Nullable(2)] T>(this Instruction instr)
		{
			return instr.MatchCpobj(typeof(T));
		}

		// Token: 0x06002A29 RID: 10793 RVA: 0x0008CEA0 File Offset: 0x0008B0A0
		public static bool MatchCpobj(this Instruction instr, string typeFullName)
		{
			TypeReference typeReference;
			return instr.MatchCpobj(out typeReference) && typeReference.Is(typeFullName);
		}

		// Token: 0x06002A2A RID: 10794 RVA: 0x0008CEC0 File Offset: 0x0008B0C0
		public static bool MatchDiv(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Div;
		}

		// Token: 0x06002A2B RID: 10795 RVA: 0x0008CEDC File Offset: 0x0008B0DC
		public static bool MatchDivUn(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Div_Un;
		}

		// Token: 0x06002A2C RID: 10796 RVA: 0x0008CEF8 File Offset: 0x0008B0F8
		public static bool MatchDup(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Dup;
		}

		// Token: 0x06002A2D RID: 10797 RVA: 0x0008CF14 File Offset: 0x0008B114
		public static bool MatchEndfilter(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Endfilter;
		}

		// Token: 0x06002A2E RID: 10798 RVA: 0x0008CF30 File Offset: 0x0008B130
		public static bool MatchEndfinally(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Endfinally;
		}

		// Token: 0x06002A2F RID: 10799 RVA: 0x0008CF4C File Offset: 0x0008B14C
		public static bool MatchInitblk(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Initblk;
		}

		// Token: 0x06002A30 RID: 10800 RVA: 0x0008CF68 File Offset: 0x0008B168
		public static bool MatchInitobj(this Instruction instr, [MaybeNullWhen(false)] out TypeReference value)
		{
			if (Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Initobj)
			{
				TypeReference typeReference = instr.Operand as TypeReference;
				if (typeReference != null)
				{
					value = typeReference;
					return true;
				}
			}
			value = null;
			return false;
		}

		// Token: 0x06002A31 RID: 10801 RVA: 0x0008CFAC File Offset: 0x0008B1AC
		public static bool MatchInitobj(this Instruction instr, TypeReference value)
		{
			TypeReference typeReference;
			return instr.MatchInitobj(out typeReference) && ILPatternMatchingExt.IsEquivalent(typeReference, value);
		}

		// Token: 0x06002A32 RID: 10802 RVA: 0x0008CFCC File Offset: 0x0008B1CC
		public static bool MatchInitobj(this Instruction instr, Type value)
		{
			TypeReference typeReference;
			return instr.MatchInitobj(out typeReference) && ILPatternMatchingExt.IsEquivalent(typeReference, value);
		}

		// Token: 0x06002A33 RID: 10803 RVA: 0x0008CFEC File Offset: 0x0008B1EC
		public static bool MatchInitobj<[Nullable(2)] T>(this Instruction instr)
		{
			return instr.MatchInitobj(typeof(T));
		}

		// Token: 0x06002A34 RID: 10804 RVA: 0x0008D000 File Offset: 0x0008B200
		public static bool MatchInitobj(this Instruction instr, string typeFullName)
		{
			TypeReference typeReference;
			return instr.MatchInitobj(out typeReference) && typeReference.Is(typeFullName);
		}

		// Token: 0x06002A35 RID: 10805 RVA: 0x0008D020 File Offset: 0x0008B220
		public static bool MatchIsinst(this Instruction instr, [MaybeNullWhen(false)] out TypeReference value)
		{
			if (Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Isinst)
			{
				TypeReference typeReference = instr.Operand as TypeReference;
				if (typeReference != null)
				{
					value = typeReference;
					return true;
				}
			}
			value = null;
			return false;
		}

		// Token: 0x06002A36 RID: 10806 RVA: 0x0008D064 File Offset: 0x0008B264
		public static bool MatchIsinst(this Instruction instr, TypeReference value)
		{
			TypeReference typeReference;
			return instr.MatchIsinst(out typeReference) && ILPatternMatchingExt.IsEquivalent(typeReference, value);
		}

		// Token: 0x06002A37 RID: 10807 RVA: 0x0008D084 File Offset: 0x0008B284
		public static bool MatchIsinst(this Instruction instr, Type value)
		{
			TypeReference typeReference;
			return instr.MatchIsinst(out typeReference) && ILPatternMatchingExt.IsEquivalent(typeReference, value);
		}

		// Token: 0x06002A38 RID: 10808 RVA: 0x0008D0A4 File Offset: 0x0008B2A4
		public static bool MatchIsinst<[Nullable(2)] T>(this Instruction instr)
		{
			return instr.MatchIsinst(typeof(T));
		}

		// Token: 0x06002A39 RID: 10809 RVA: 0x0008D0B8 File Offset: 0x0008B2B8
		public static bool MatchIsinst(this Instruction instr, string typeFullName)
		{
			TypeReference typeReference;
			return instr.MatchIsinst(out typeReference) && typeReference.Is(typeFullName);
		}

		// Token: 0x06002A3A RID: 10810 RVA: 0x0008D0D8 File Offset: 0x0008B2D8
		public static bool MatchJmp(this Instruction instr, [MaybeNullWhen(false)] out MethodReference value)
		{
			if (Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Jmp)
			{
				MethodReference methodReference = instr.Operand as MethodReference;
				if (methodReference != null)
				{
					value = methodReference;
					return true;
				}
			}
			value = null;
			return false;
		}

		// Token: 0x06002A3B RID: 10811 RVA: 0x0008D11C File Offset: 0x0008B31C
		public static bool MatchJmp(this Instruction instr, MethodReference value)
		{
			MethodReference methodReference;
			return instr.MatchJmp(out methodReference) && ILPatternMatchingExt.IsEquivalent(methodReference, value);
		}

		// Token: 0x06002A3C RID: 10812 RVA: 0x0008D13C File Offset: 0x0008B33C
		public static bool MatchJmp(this Instruction instr, MethodBase value)
		{
			MethodReference methodReference;
			return instr.MatchJmp(out methodReference) && ILPatternMatchingExt.IsEquivalent(methodReference, value);
		}

		// Token: 0x06002A3D RID: 10813 RVA: 0x0008D15C File Offset: 0x0008B35C
		public static bool MatchJmp(this Instruction instr, Type type, string name)
		{
			MethodReference methodReference;
			return instr.MatchJmp(out methodReference) && ILPatternMatchingExt.IsEquivalent(methodReference, type, name);
		}

		// Token: 0x06002A3E RID: 10814 RVA: 0x0008D17D File Offset: 0x0008B37D
		public static bool MatchJmp<[Nullable(2)] T>(this Instruction instr, string name)
		{
			return instr.MatchJmp(typeof(T), name);
		}

		// Token: 0x06002A3F RID: 10815 RVA: 0x0008D190 File Offset: 0x0008B390
		public static bool MatchJmp(this Instruction instr, string typeFullName, string name)
		{
			MethodReference methodReference;
			return instr.MatchJmp(out methodReference) && methodReference.Is(typeFullName, name);
		}

		// Token: 0x06002A40 RID: 10816 RVA: 0x0008D1B1 File Offset: 0x0008B3B1
		public static bool MatchLdarg0(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Ldarg_0;
		}

		// Token: 0x06002A41 RID: 10817 RVA: 0x0008D1CD File Offset: 0x0008B3CD
		public static bool MatchLdarg1(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Ldarg_1;
		}

		// Token: 0x06002A42 RID: 10818 RVA: 0x0008D1E9 File Offset: 0x0008B3E9
		public static bool MatchLdarg2(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Ldarg_2;
		}

		// Token: 0x06002A43 RID: 10819 RVA: 0x0008D205 File Offset: 0x0008B405
		public static bool MatchLdarg3(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Ldarg_3;
		}

		// Token: 0x06002A44 RID: 10820 RVA: 0x0008D224 File Offset: 0x0008B424
		public static bool MatchLdarg(this Instruction instr, int value)
		{
			int num;
			return instr.MatchLdarg(out num) && ILPatternMatchingExt.IsEquivalent(num, value);
		}

		// Token: 0x06002A45 RID: 10821 RVA: 0x0008D244 File Offset: 0x0008B444
		public static bool MatchLdarg(this Instruction instr, uint value)
		{
			int num;
			return instr.MatchLdarg(out num) && ILPatternMatchingExt.IsEquivalent(num, value);
		}

		// Token: 0x06002A46 RID: 10822 RVA: 0x0008D264 File Offset: 0x0008B464
		public static bool MatchLdarga(this Instruction instr, int value)
		{
			int num;
			return instr.MatchLdarga(out num) && ILPatternMatchingExt.IsEquivalent(num, value);
		}

		// Token: 0x06002A47 RID: 10823 RVA: 0x0008D284 File Offset: 0x0008B484
		public static bool MatchLdarga(this Instruction instr, uint value)
		{
			int num;
			return instr.MatchLdarga(out num) && ILPatternMatchingExt.IsEquivalent(num, value);
		}

		// Token: 0x06002A48 RID: 10824 RVA: 0x0008D2A4 File Offset: 0x0008B4A4
		public static bool MatchLdcI4(this Instruction instr, int value)
		{
			int num;
			return instr.MatchLdcI4(out num) && ILPatternMatchingExt.IsEquivalent(num, value);
		}

		// Token: 0x06002A49 RID: 10825 RVA: 0x0008D2C4 File Offset: 0x0008B4C4
		public static bool MatchLdcI4(this Instruction instr, uint value)
		{
			int num;
			return instr.MatchLdcI4(out num) && ILPatternMatchingExt.IsEquivalent(num, value);
		}

		// Token: 0x06002A4A RID: 10826 RVA: 0x0008D2E4 File Offset: 0x0008B4E4
		public static bool MatchLdcI8(this Instruction instr, [MaybeNullWhen(false)] out long value)
		{
			if (Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Ldc_I8)
			{
				object operand = instr.Operand;
				if (operand is long)
				{
					long num = (long)operand;
					value = num;
					return true;
				}
			}
			value = 0L;
			return false;
		}

		// Token: 0x06002A4B RID: 10827 RVA: 0x0008D330 File Offset: 0x0008B530
		public static bool MatchLdcI8(this Instruction instr, long value)
		{
			long num;
			return instr.MatchLdcI8(out num) && ILPatternMatchingExt.IsEquivalent(num, value);
		}

		// Token: 0x06002A4C RID: 10828 RVA: 0x0008D350 File Offset: 0x0008B550
		public static bool MatchLdcI8(this Instruction instr, ulong value)
		{
			long num;
			return instr.MatchLdcI8(out num) && ILPatternMatchingExt.IsEquivalent(num, value);
		}

		// Token: 0x06002A4D RID: 10829 RVA: 0x0008D370 File Offset: 0x0008B570
		public static bool MatchLdcR4(this Instruction instr, [MaybeNullWhen(false)] out float value)
		{
			if (Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Ldc_R4)
			{
				object operand = instr.Operand;
				if (operand is float)
				{
					float num = (float)operand;
					value = num;
					return true;
				}
			}
			value = 0f;
			return false;
		}

		// Token: 0x06002A4E RID: 10830 RVA: 0x0008D3BC File Offset: 0x0008B5BC
		public static bool MatchLdcR4(this Instruction instr, float value)
		{
			float num;
			return instr.MatchLdcR4(out num) && ILPatternMatchingExt.IsEquivalent(num, value);
		}

		// Token: 0x06002A4F RID: 10831 RVA: 0x0008D3DC File Offset: 0x0008B5DC
		public static bool MatchLdcR8(this Instruction instr, [MaybeNullWhen(false)] out double value)
		{
			if (Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Ldc_R8)
			{
				object operand = instr.Operand;
				if (operand is double)
				{
					double num = (double)operand;
					value = num;
					return true;
				}
			}
			value = 0.0;
			return false;
		}

		// Token: 0x06002A50 RID: 10832 RVA: 0x0008D42C File Offset: 0x0008B62C
		public static bool MatchLdcR8(this Instruction instr, double value)
		{
			double num;
			return instr.MatchLdcR8(out num) && ILPatternMatchingExt.IsEquivalent(num, value);
		}

		// Token: 0x06002A51 RID: 10833 RVA: 0x0008D44C File Offset: 0x0008B64C
		public static bool MatchLdelemAny(this Instruction instr, [MaybeNullWhen(false)] out TypeReference value)
		{
			if (Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Ldelem_Any)
			{
				TypeReference typeReference = instr.Operand as TypeReference;
				if (typeReference != null)
				{
					value = typeReference;
					return true;
				}
			}
			value = null;
			return false;
		}

		// Token: 0x06002A52 RID: 10834 RVA: 0x0008D490 File Offset: 0x0008B690
		public static bool MatchLdelemAny(this Instruction instr, TypeReference value)
		{
			TypeReference typeReference;
			return instr.MatchLdelemAny(out typeReference) && ILPatternMatchingExt.IsEquivalent(typeReference, value);
		}

		// Token: 0x06002A53 RID: 10835 RVA: 0x0008D4B0 File Offset: 0x0008B6B0
		public static bool MatchLdelemAny(this Instruction instr, Type value)
		{
			TypeReference typeReference;
			return instr.MatchLdelemAny(out typeReference) && ILPatternMatchingExt.IsEquivalent(typeReference, value);
		}

		// Token: 0x06002A54 RID: 10836 RVA: 0x0008D4D0 File Offset: 0x0008B6D0
		public static bool MatchLdelemAny<[Nullable(2)] T>(this Instruction instr)
		{
			return instr.MatchLdelemAny(typeof(T));
		}

		// Token: 0x06002A55 RID: 10837 RVA: 0x0008D4E4 File Offset: 0x0008B6E4
		public static bool MatchLdelemAny(this Instruction instr, string typeFullName)
		{
			TypeReference typeReference;
			return instr.MatchLdelemAny(out typeReference) && typeReference.Is(typeFullName);
		}

		// Token: 0x06002A56 RID: 10838 RVA: 0x0008D504 File Offset: 0x0008B704
		public static bool MatchLdelemI(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Ldelem_I;
		}

		// Token: 0x06002A57 RID: 10839 RVA: 0x0008D520 File Offset: 0x0008B720
		public static bool MatchLdelemI1(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Ldelem_I1;
		}

		// Token: 0x06002A58 RID: 10840 RVA: 0x0008D53C File Offset: 0x0008B73C
		public static bool MatchLdelemI2(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Ldelem_I2;
		}

		// Token: 0x06002A59 RID: 10841 RVA: 0x0008D558 File Offset: 0x0008B758
		public static bool MatchLdelemI4(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Ldelem_I4;
		}

		// Token: 0x06002A5A RID: 10842 RVA: 0x0008D574 File Offset: 0x0008B774
		public static bool MatchLdelemI8(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Ldelem_I8;
		}

		// Token: 0x06002A5B RID: 10843 RVA: 0x0008D590 File Offset: 0x0008B790
		public static bool MatchLdelemR4(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Ldelem_R4;
		}

		// Token: 0x06002A5C RID: 10844 RVA: 0x0008D5AC File Offset: 0x0008B7AC
		public static bool MatchLdelemR8(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Ldelem_R8;
		}

		// Token: 0x06002A5D RID: 10845 RVA: 0x0008D5C8 File Offset: 0x0008B7C8
		public static bool MatchLdelemRef(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Ldelem_Ref;
		}

		// Token: 0x06002A5E RID: 10846 RVA: 0x0008D5E4 File Offset: 0x0008B7E4
		public static bool MatchLdelemU1(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Ldelem_U1;
		}

		// Token: 0x06002A5F RID: 10847 RVA: 0x0008D600 File Offset: 0x0008B800
		public static bool MatchLdelemU2(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Ldelem_U2;
		}

		// Token: 0x06002A60 RID: 10848 RVA: 0x0008D61C File Offset: 0x0008B81C
		public static bool MatchLdelemU4(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Ldelem_U4;
		}

		// Token: 0x06002A61 RID: 10849 RVA: 0x0008D638 File Offset: 0x0008B838
		public static bool MatchLdelema(this Instruction instr, [MaybeNullWhen(false)] out TypeReference value)
		{
			if (Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Ldelema)
			{
				TypeReference typeReference = instr.Operand as TypeReference;
				if (typeReference != null)
				{
					value = typeReference;
					return true;
				}
			}
			value = null;
			return false;
		}

		// Token: 0x06002A62 RID: 10850 RVA: 0x0008D67C File Offset: 0x0008B87C
		public static bool MatchLdelema(this Instruction instr, TypeReference value)
		{
			TypeReference typeReference;
			return instr.MatchLdelema(out typeReference) && ILPatternMatchingExt.IsEquivalent(typeReference, value);
		}

		// Token: 0x06002A63 RID: 10851 RVA: 0x0008D69C File Offset: 0x0008B89C
		public static bool MatchLdelema(this Instruction instr, Type value)
		{
			TypeReference typeReference;
			return instr.MatchLdelema(out typeReference) && ILPatternMatchingExt.IsEquivalent(typeReference, value);
		}

		// Token: 0x06002A64 RID: 10852 RVA: 0x0008D6BC File Offset: 0x0008B8BC
		public static bool MatchLdelema<[Nullable(2)] T>(this Instruction instr)
		{
			return instr.MatchLdelema(typeof(T));
		}

		// Token: 0x06002A65 RID: 10853 RVA: 0x0008D6D0 File Offset: 0x0008B8D0
		public static bool MatchLdelema(this Instruction instr, string typeFullName)
		{
			TypeReference typeReference;
			return instr.MatchLdelema(out typeReference) && typeReference.Is(typeFullName);
		}

		// Token: 0x06002A66 RID: 10854 RVA: 0x0008D6F0 File Offset: 0x0008B8F0
		public static bool MatchLdfld(this Instruction instr, [MaybeNullWhen(false)] out FieldReference value)
		{
			if (Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Ldfld)
			{
				FieldReference fieldReference = instr.Operand as FieldReference;
				if (fieldReference != null)
				{
					value = fieldReference;
					return true;
				}
			}
			value = null;
			return false;
		}

		// Token: 0x06002A67 RID: 10855 RVA: 0x0008D734 File Offset: 0x0008B934
		public static bool MatchLdfld(this Instruction instr, FieldReference value)
		{
			FieldReference fieldReference;
			return instr.MatchLdfld(out fieldReference) && ILPatternMatchingExt.IsEquivalent(fieldReference, value);
		}

		// Token: 0x06002A68 RID: 10856 RVA: 0x0008D754 File Offset: 0x0008B954
		public static bool MatchLdfld(this Instruction instr, FieldInfo value)
		{
			FieldReference fieldReference;
			return instr.MatchLdfld(out fieldReference) && ILPatternMatchingExt.IsEquivalent(fieldReference, value);
		}

		// Token: 0x06002A69 RID: 10857 RVA: 0x0008D774 File Offset: 0x0008B974
		public static bool MatchLdfld(this Instruction instr, Type type, string name)
		{
			FieldReference fieldReference;
			return instr.MatchLdfld(out fieldReference) && ILPatternMatchingExt.IsEquivalent(fieldReference, type, name);
		}

		// Token: 0x06002A6A RID: 10858 RVA: 0x0008D795 File Offset: 0x0008B995
		public static bool MatchLdfld<[Nullable(2)] T>(this Instruction instr, string name)
		{
			return instr.MatchLdfld(typeof(T), name);
		}

		// Token: 0x06002A6B RID: 10859 RVA: 0x0008D7A8 File Offset: 0x0008B9A8
		public static bool MatchLdfld(this Instruction instr, string typeFullName, string name)
		{
			FieldReference fieldReference;
			return instr.MatchLdfld(out fieldReference) && fieldReference.Is(typeFullName, name);
		}

		// Token: 0x06002A6C RID: 10860 RVA: 0x0008D7CC File Offset: 0x0008B9CC
		public static bool MatchLdflda(this Instruction instr, [MaybeNullWhen(false)] out FieldReference value)
		{
			if (Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Ldflda)
			{
				FieldReference fieldReference = instr.Operand as FieldReference;
				if (fieldReference != null)
				{
					value = fieldReference;
					return true;
				}
			}
			value = null;
			return false;
		}

		// Token: 0x06002A6D RID: 10861 RVA: 0x0008D810 File Offset: 0x0008BA10
		public static bool MatchLdflda(this Instruction instr, FieldReference value)
		{
			FieldReference fieldReference;
			return instr.MatchLdflda(out fieldReference) && ILPatternMatchingExt.IsEquivalent(fieldReference, value);
		}

		// Token: 0x06002A6E RID: 10862 RVA: 0x0008D830 File Offset: 0x0008BA30
		public static bool MatchLdflda(this Instruction instr, FieldInfo value)
		{
			FieldReference fieldReference;
			return instr.MatchLdflda(out fieldReference) && ILPatternMatchingExt.IsEquivalent(fieldReference, value);
		}

		// Token: 0x06002A6F RID: 10863 RVA: 0x0008D850 File Offset: 0x0008BA50
		public static bool MatchLdflda(this Instruction instr, Type type, string name)
		{
			FieldReference fieldReference;
			return instr.MatchLdflda(out fieldReference) && ILPatternMatchingExt.IsEquivalent(fieldReference, type, name);
		}

		// Token: 0x06002A70 RID: 10864 RVA: 0x0008D871 File Offset: 0x0008BA71
		public static bool MatchLdflda<[Nullable(2)] T>(this Instruction instr, string name)
		{
			return instr.MatchLdflda(typeof(T), name);
		}

		// Token: 0x06002A71 RID: 10865 RVA: 0x0008D884 File Offset: 0x0008BA84
		public static bool MatchLdflda(this Instruction instr, string typeFullName, string name)
		{
			FieldReference fieldReference;
			return instr.MatchLdflda(out fieldReference) && fieldReference.Is(typeFullName, name);
		}

		// Token: 0x06002A72 RID: 10866 RVA: 0x0008D8A8 File Offset: 0x0008BAA8
		public static bool MatchLdftn(this Instruction instr, [MaybeNullWhen(false)] out MethodReference value)
		{
			if (Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Ldftn)
			{
				MethodReference methodReference = instr.Operand as MethodReference;
				if (methodReference != null)
				{
					value = methodReference;
					return true;
				}
			}
			value = null;
			return false;
		}

		// Token: 0x06002A73 RID: 10867 RVA: 0x0008D8EC File Offset: 0x0008BAEC
		public static bool MatchLdftn(this Instruction instr, MethodReference value)
		{
			MethodReference methodReference;
			return instr.MatchLdftn(out methodReference) && ILPatternMatchingExt.IsEquivalent(methodReference, value);
		}

		// Token: 0x06002A74 RID: 10868 RVA: 0x0008D90C File Offset: 0x0008BB0C
		public static bool MatchLdftn(this Instruction instr, MethodBase value)
		{
			MethodReference methodReference;
			return instr.MatchLdftn(out methodReference) && ILPatternMatchingExt.IsEquivalent(methodReference, value);
		}

		// Token: 0x06002A75 RID: 10869 RVA: 0x0008D92C File Offset: 0x0008BB2C
		public static bool MatchLdftn(this Instruction instr, Type type, string name)
		{
			MethodReference methodReference;
			return instr.MatchLdftn(out methodReference) && ILPatternMatchingExt.IsEquivalent(methodReference, type, name);
		}

		// Token: 0x06002A76 RID: 10870 RVA: 0x0008D94D File Offset: 0x0008BB4D
		public static bool MatchLdftn<[Nullable(2)] T>(this Instruction instr, string name)
		{
			return instr.MatchLdftn(typeof(T), name);
		}

		// Token: 0x06002A77 RID: 10871 RVA: 0x0008D960 File Offset: 0x0008BB60
		public static bool MatchLdftn(this Instruction instr, string typeFullName, string name)
		{
			MethodReference methodReference;
			return instr.MatchLdftn(out methodReference) && methodReference.Is(typeFullName, name);
		}

		// Token: 0x06002A78 RID: 10872 RVA: 0x0008D981 File Offset: 0x0008BB81
		public static bool MatchLdindI(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Ldind_I;
		}

		// Token: 0x06002A79 RID: 10873 RVA: 0x0008D99D File Offset: 0x0008BB9D
		public static bool MatchLdindI1(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Ldind_I1;
		}

		// Token: 0x06002A7A RID: 10874 RVA: 0x0008D9B9 File Offset: 0x0008BBB9
		public static bool MatchLdindI2(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Ldind_I2;
		}

		// Token: 0x06002A7B RID: 10875 RVA: 0x0008D9D5 File Offset: 0x0008BBD5
		public static bool MatchLdindI4(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Ldind_I4;
		}

		// Token: 0x06002A7C RID: 10876 RVA: 0x0008D9F1 File Offset: 0x0008BBF1
		public static bool MatchLdindI8(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Ldind_I8;
		}

		// Token: 0x06002A7D RID: 10877 RVA: 0x0008DA0D File Offset: 0x0008BC0D
		public static bool MatchLdindR4(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Ldind_R4;
		}

		// Token: 0x06002A7E RID: 10878 RVA: 0x0008DA29 File Offset: 0x0008BC29
		public static bool MatchLdindR8(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Ldind_R8;
		}

		// Token: 0x06002A7F RID: 10879 RVA: 0x0008DA45 File Offset: 0x0008BC45
		public static bool MatchLdindRef(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Ldind_Ref;
		}

		// Token: 0x06002A80 RID: 10880 RVA: 0x0008DA61 File Offset: 0x0008BC61
		public static bool MatchLdindU1(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Ldind_U1;
		}

		// Token: 0x06002A81 RID: 10881 RVA: 0x0008DA7D File Offset: 0x0008BC7D
		public static bool MatchLdindU2(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Ldind_U2;
		}

		// Token: 0x06002A82 RID: 10882 RVA: 0x0008DA99 File Offset: 0x0008BC99
		public static bool MatchLdindU4(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Ldind_U4;
		}

		// Token: 0x06002A83 RID: 10883 RVA: 0x0008DAB5 File Offset: 0x0008BCB5
		public static bool MatchLdlen(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Ldlen;
		}

		// Token: 0x06002A84 RID: 10884 RVA: 0x0008DAD1 File Offset: 0x0008BCD1
		public static bool MatchLdloc0(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Ldloc_0;
		}

		// Token: 0x06002A85 RID: 10885 RVA: 0x0008DAED File Offset: 0x0008BCED
		public static bool MatchLdloc1(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Ldloc_1;
		}

		// Token: 0x06002A86 RID: 10886 RVA: 0x0008DB09 File Offset: 0x0008BD09
		public static bool MatchLdloc2(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Ldloc_2;
		}

		// Token: 0x06002A87 RID: 10887 RVA: 0x0008DB25 File Offset: 0x0008BD25
		public static bool MatchLdloc3(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Ldloc_3;
		}

		// Token: 0x06002A88 RID: 10888 RVA: 0x0008DB44 File Offset: 0x0008BD44
		public static bool MatchLdloc(this Instruction instr, int value)
		{
			int num;
			return instr.MatchLdloc(out num) && ILPatternMatchingExt.IsEquivalent(num, value);
		}

		// Token: 0x06002A89 RID: 10889 RVA: 0x0008DB64 File Offset: 0x0008BD64
		public static bool MatchLdloc(this Instruction instr, uint value)
		{
			int num;
			return instr.MatchLdloc(out num) && ILPatternMatchingExt.IsEquivalent(num, value);
		}

		// Token: 0x06002A8A RID: 10890 RVA: 0x0008DB84 File Offset: 0x0008BD84
		public static bool MatchLdloca(this Instruction instr, int value)
		{
			int num;
			return instr.MatchLdloca(out num) && ILPatternMatchingExt.IsEquivalent(num, value);
		}

		// Token: 0x06002A8B RID: 10891 RVA: 0x0008DBA4 File Offset: 0x0008BDA4
		public static bool MatchLdloca(this Instruction instr, uint value)
		{
			int num;
			return instr.MatchLdloca(out num) && ILPatternMatchingExt.IsEquivalent(num, value);
		}

		// Token: 0x06002A8C RID: 10892 RVA: 0x0008DBC4 File Offset: 0x0008BDC4
		public static bool MatchLdnull(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Ldnull;
		}

		// Token: 0x06002A8D RID: 10893 RVA: 0x0008DBE0 File Offset: 0x0008BDE0
		public static bool MatchLdobj(this Instruction instr, [MaybeNullWhen(false)] out TypeReference value)
		{
			if (Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Ldobj)
			{
				TypeReference typeReference = instr.Operand as TypeReference;
				if (typeReference != null)
				{
					value = typeReference;
					return true;
				}
			}
			value = null;
			return false;
		}

		// Token: 0x06002A8E RID: 10894 RVA: 0x0008DC24 File Offset: 0x0008BE24
		public static bool MatchLdobj(this Instruction instr, TypeReference value)
		{
			TypeReference typeReference;
			return instr.MatchLdobj(out typeReference) && ILPatternMatchingExt.IsEquivalent(typeReference, value);
		}

		// Token: 0x06002A8F RID: 10895 RVA: 0x0008DC44 File Offset: 0x0008BE44
		public static bool MatchLdobj(this Instruction instr, Type value)
		{
			TypeReference typeReference;
			return instr.MatchLdobj(out typeReference) && ILPatternMatchingExt.IsEquivalent(typeReference, value);
		}

		// Token: 0x06002A90 RID: 10896 RVA: 0x0008DC64 File Offset: 0x0008BE64
		public static bool MatchLdobj<[Nullable(2)] T>(this Instruction instr)
		{
			return instr.MatchLdobj(typeof(T));
		}

		// Token: 0x06002A91 RID: 10897 RVA: 0x0008DC78 File Offset: 0x0008BE78
		public static bool MatchLdobj(this Instruction instr, string typeFullName)
		{
			TypeReference typeReference;
			return instr.MatchLdobj(out typeReference) && typeReference.Is(typeFullName);
		}

		// Token: 0x06002A92 RID: 10898 RVA: 0x0008DC98 File Offset: 0x0008BE98
		public static bool MatchLdsfld(this Instruction instr, [MaybeNullWhen(false)] out FieldReference value)
		{
			if (Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Ldsfld)
			{
				FieldReference fieldReference = instr.Operand as FieldReference;
				if (fieldReference != null)
				{
					value = fieldReference;
					return true;
				}
			}
			value = null;
			return false;
		}

		// Token: 0x06002A93 RID: 10899 RVA: 0x0008DCDC File Offset: 0x0008BEDC
		public static bool MatchLdsfld(this Instruction instr, FieldReference value)
		{
			FieldReference fieldReference;
			return instr.MatchLdsfld(out fieldReference) && ILPatternMatchingExt.IsEquivalent(fieldReference, value);
		}

		// Token: 0x06002A94 RID: 10900 RVA: 0x0008DCFC File Offset: 0x0008BEFC
		public static bool MatchLdsfld(this Instruction instr, FieldInfo value)
		{
			FieldReference fieldReference;
			return instr.MatchLdsfld(out fieldReference) && ILPatternMatchingExt.IsEquivalent(fieldReference, value);
		}

		// Token: 0x06002A95 RID: 10901 RVA: 0x0008DD1C File Offset: 0x0008BF1C
		public static bool MatchLdsfld(this Instruction instr, Type type, string name)
		{
			FieldReference fieldReference;
			return instr.MatchLdsfld(out fieldReference) && ILPatternMatchingExt.IsEquivalent(fieldReference, type, name);
		}

		// Token: 0x06002A96 RID: 10902 RVA: 0x0008DD3D File Offset: 0x0008BF3D
		public static bool MatchLdsfld<[Nullable(2)] T>(this Instruction instr, string name)
		{
			return instr.MatchLdsfld(typeof(T), name);
		}

		// Token: 0x06002A97 RID: 10903 RVA: 0x0008DD50 File Offset: 0x0008BF50
		public static bool MatchLdsfld(this Instruction instr, string typeFullName, string name)
		{
			FieldReference fieldReference;
			return instr.MatchLdsfld(out fieldReference) && fieldReference.Is(typeFullName, name);
		}

		// Token: 0x06002A98 RID: 10904 RVA: 0x0008DD74 File Offset: 0x0008BF74
		public static bool MatchLdsflda(this Instruction instr, [MaybeNullWhen(false)] out FieldReference value)
		{
			if (Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Ldsflda)
			{
				FieldReference fieldReference = instr.Operand as FieldReference;
				if (fieldReference != null)
				{
					value = fieldReference;
					return true;
				}
			}
			value = null;
			return false;
		}

		// Token: 0x06002A99 RID: 10905 RVA: 0x0008DDB8 File Offset: 0x0008BFB8
		public static bool MatchLdsflda(this Instruction instr, FieldReference value)
		{
			FieldReference fieldReference;
			return instr.MatchLdsflda(out fieldReference) && ILPatternMatchingExt.IsEquivalent(fieldReference, value);
		}

		// Token: 0x06002A9A RID: 10906 RVA: 0x0008DDD8 File Offset: 0x0008BFD8
		public static bool MatchLdsflda(this Instruction instr, FieldInfo value)
		{
			FieldReference fieldReference;
			return instr.MatchLdsflda(out fieldReference) && ILPatternMatchingExt.IsEquivalent(fieldReference, value);
		}

		// Token: 0x06002A9B RID: 10907 RVA: 0x0008DDF8 File Offset: 0x0008BFF8
		public static bool MatchLdsflda(this Instruction instr, Type type, string name)
		{
			FieldReference fieldReference;
			return instr.MatchLdsflda(out fieldReference) && ILPatternMatchingExt.IsEquivalent(fieldReference, type, name);
		}

		// Token: 0x06002A9C RID: 10908 RVA: 0x0008DE19 File Offset: 0x0008C019
		public static bool MatchLdsflda<[Nullable(2)] T>(this Instruction instr, string name)
		{
			return instr.MatchLdsflda(typeof(T), name);
		}

		// Token: 0x06002A9D RID: 10909 RVA: 0x0008DE2C File Offset: 0x0008C02C
		public static bool MatchLdsflda(this Instruction instr, string typeFullName, string name)
		{
			FieldReference fieldReference;
			return instr.MatchLdsflda(out fieldReference) && fieldReference.Is(typeFullName, name);
		}

		// Token: 0x06002A9E RID: 10910 RVA: 0x0008DE50 File Offset: 0x0008C050
		public static bool MatchLdstr(this Instruction instr, [MaybeNullWhen(false)] out string value)
		{
			if (Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Ldstr)
			{
				string text = instr.Operand as string;
				if (text != null)
				{
					value = text;
					return true;
				}
			}
			value = null;
			return false;
		}

		// Token: 0x06002A9F RID: 10911 RVA: 0x0008DE94 File Offset: 0x0008C094
		public static bool MatchLdstr(this Instruction instr, string value)
		{
			string text;
			return instr.MatchLdstr(out text) && ILPatternMatchingExt.IsEquivalent(text, value);
		}

		// Token: 0x06002AA0 RID: 10912 RVA: 0x0008DEB4 File Offset: 0x0008C0B4
		public static bool MatchLdtoken(this Instruction instr, [MaybeNullWhen(false)] out IMetadataTokenProvider value)
		{
			if (Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Ldtoken)
			{
				IMetadataTokenProvider metadataTokenProvider = instr.Operand as IMetadataTokenProvider;
				if (metadataTokenProvider != null)
				{
					value = metadataTokenProvider;
					return true;
				}
			}
			value = null;
			return false;
		}

		// Token: 0x06002AA1 RID: 10913 RVA: 0x0008DEF8 File Offset: 0x0008C0F8
		public static bool MatchLdtoken(this Instruction instr, IMetadataTokenProvider value)
		{
			IMetadataTokenProvider metadataTokenProvider;
			return instr.MatchLdtoken(out metadataTokenProvider) && ILPatternMatchingExt.IsEquivalent(metadataTokenProvider, value);
		}

		// Token: 0x06002AA2 RID: 10914 RVA: 0x0008DF18 File Offset: 0x0008C118
		public static bool MatchLdtoken(this Instruction instr, Type value)
		{
			IMetadataTokenProvider metadataTokenProvider;
			return instr.MatchLdtoken(out metadataTokenProvider) && ILPatternMatchingExt.IsEquivalent(metadataTokenProvider, value);
		}

		// Token: 0x06002AA3 RID: 10915 RVA: 0x0008DF38 File Offset: 0x0008C138
		public static bool MatchLdtoken<[Nullable(2)] T>(this Instruction instr)
		{
			return instr.MatchLdtoken(typeof(T));
		}

		// Token: 0x06002AA4 RID: 10916 RVA: 0x0008DF4C File Offset: 0x0008C14C
		public static bool MatchLdtoken(this Instruction instr, FieldInfo value)
		{
			IMetadataTokenProvider metadataTokenProvider;
			return instr.MatchLdtoken(out metadataTokenProvider) && ILPatternMatchingExt.IsEquivalent(metadataTokenProvider, value);
		}

		// Token: 0x06002AA5 RID: 10917 RVA: 0x0008DF6C File Offset: 0x0008C16C
		public static bool MatchLdtoken(this Instruction instr, MethodBase value)
		{
			IMetadataTokenProvider metadataTokenProvider;
			return instr.MatchLdtoken(out metadataTokenProvider) && ILPatternMatchingExt.IsEquivalent(metadataTokenProvider, value);
		}

		// Token: 0x06002AA6 RID: 10918 RVA: 0x0008DF8C File Offset: 0x0008C18C
		public static bool MatchLdvirtftn(this Instruction instr, [MaybeNullWhen(false)] out MethodReference value)
		{
			if (Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Ldvirtftn)
			{
				MethodReference methodReference = instr.Operand as MethodReference;
				if (methodReference != null)
				{
					value = methodReference;
					return true;
				}
			}
			value = null;
			return false;
		}

		// Token: 0x06002AA7 RID: 10919 RVA: 0x0008DFD0 File Offset: 0x0008C1D0
		public static bool MatchLdvirtftn(this Instruction instr, MethodReference value)
		{
			MethodReference methodReference;
			return instr.MatchLdvirtftn(out methodReference) && ILPatternMatchingExt.IsEquivalent(methodReference, value);
		}

		// Token: 0x06002AA8 RID: 10920 RVA: 0x0008DFF0 File Offset: 0x0008C1F0
		public static bool MatchLdvirtftn(this Instruction instr, MethodBase value)
		{
			MethodReference methodReference;
			return instr.MatchLdvirtftn(out methodReference) && ILPatternMatchingExt.IsEquivalent(methodReference, value);
		}

		// Token: 0x06002AA9 RID: 10921 RVA: 0x0008E010 File Offset: 0x0008C210
		public static bool MatchLdvirtftn(this Instruction instr, Type type, string name)
		{
			MethodReference methodReference;
			return instr.MatchLdvirtftn(out methodReference) && ILPatternMatchingExt.IsEquivalent(methodReference, type, name);
		}

		// Token: 0x06002AAA RID: 10922 RVA: 0x0008E031 File Offset: 0x0008C231
		public static bool MatchLdvirtftn<[Nullable(2)] T>(this Instruction instr, string name)
		{
			return instr.MatchLdvirtftn(typeof(T), name);
		}

		// Token: 0x06002AAB RID: 10923 RVA: 0x0008E044 File Offset: 0x0008C244
		public static bool MatchLdvirtftn(this Instruction instr, string typeFullName, string name)
		{
			MethodReference methodReference;
			return instr.MatchLdvirtftn(out methodReference) && methodReference.Is(typeFullName, name);
		}

		// Token: 0x06002AAC RID: 10924 RVA: 0x0008E068 File Offset: 0x0008C268
		public static bool MatchLeave(this Instruction instr, [MaybeNullWhen(false)] out ILLabel value)
		{
			if (Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Leave || instr.OpCode == OpCodes.Leave_S)
			{
				ILLabel illabel = instr.Operand as ILLabel;
				if (illabel != null)
				{
					value = illabel;
					return true;
				}
			}
			value = null;
			return false;
		}

		// Token: 0x06002AAD RID: 10925 RVA: 0x0008E0BC File Offset: 0x0008C2BC
		public static bool MatchLeave(this Instruction instr, ILLabel value)
		{
			ILLabel illabel;
			return instr.MatchLeave(out illabel) && ILPatternMatchingExt.IsEquivalent(illabel, value);
		}

		// Token: 0x06002AAE RID: 10926 RVA: 0x0008E0DC File Offset: 0x0008C2DC
		public static bool MatchLeave(this Instruction instr, Instruction value)
		{
			ILLabel illabel;
			return instr.MatchLeave(out illabel) && ILPatternMatchingExt.IsEquivalent(illabel, value);
		}

		// Token: 0x06002AAF RID: 10927 RVA: 0x0008E0FC File Offset: 0x0008C2FC
		public static bool MatchLocalloc(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Localloc;
		}

		// Token: 0x06002AB0 RID: 10928 RVA: 0x0008E118 File Offset: 0x0008C318
		public static bool MatchMkrefany(this Instruction instr, [MaybeNullWhen(false)] out TypeReference value)
		{
			if (Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Mkrefany)
			{
				TypeReference typeReference = instr.Operand as TypeReference;
				if (typeReference != null)
				{
					value = typeReference;
					return true;
				}
			}
			value = null;
			return false;
		}

		// Token: 0x06002AB1 RID: 10929 RVA: 0x0008E15C File Offset: 0x0008C35C
		public static bool MatchMkrefany(this Instruction instr, TypeReference value)
		{
			TypeReference typeReference;
			return instr.MatchMkrefany(out typeReference) && ILPatternMatchingExt.IsEquivalent(typeReference, value);
		}

		// Token: 0x06002AB2 RID: 10930 RVA: 0x0008E17C File Offset: 0x0008C37C
		public static bool MatchMkrefany(this Instruction instr, Type value)
		{
			TypeReference typeReference;
			return instr.MatchMkrefany(out typeReference) && ILPatternMatchingExt.IsEquivalent(typeReference, value);
		}

		// Token: 0x06002AB3 RID: 10931 RVA: 0x0008E19C File Offset: 0x0008C39C
		public static bool MatchMkrefany<[Nullable(2)] T>(this Instruction instr)
		{
			return instr.MatchMkrefany(typeof(T));
		}

		// Token: 0x06002AB4 RID: 10932 RVA: 0x0008E1B0 File Offset: 0x0008C3B0
		public static bool MatchMkrefany(this Instruction instr, string typeFullName)
		{
			TypeReference typeReference;
			return instr.MatchMkrefany(out typeReference) && typeReference.Is(typeFullName);
		}

		// Token: 0x06002AB5 RID: 10933 RVA: 0x0008E1D0 File Offset: 0x0008C3D0
		public static bool MatchMul(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Mul;
		}

		// Token: 0x06002AB6 RID: 10934 RVA: 0x0008E1EC File Offset: 0x0008C3EC
		public static bool MatchMulOvf(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Mul_Ovf;
		}

		// Token: 0x06002AB7 RID: 10935 RVA: 0x0008E208 File Offset: 0x0008C408
		public static bool MatchMulOvfUn(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Mul_Ovf_Un;
		}

		// Token: 0x06002AB8 RID: 10936 RVA: 0x0008E224 File Offset: 0x0008C424
		public static bool MatchNeg(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Neg;
		}

		// Token: 0x06002AB9 RID: 10937 RVA: 0x0008E240 File Offset: 0x0008C440
		public static bool MatchNewarr(this Instruction instr, [MaybeNullWhen(false)] out TypeReference value)
		{
			if (Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Newarr)
			{
				TypeReference typeReference = instr.Operand as TypeReference;
				if (typeReference != null)
				{
					value = typeReference;
					return true;
				}
			}
			value = null;
			return false;
		}

		// Token: 0x06002ABA RID: 10938 RVA: 0x0008E284 File Offset: 0x0008C484
		public static bool MatchNewarr(this Instruction instr, TypeReference value)
		{
			TypeReference typeReference;
			return instr.MatchNewarr(out typeReference) && ILPatternMatchingExt.IsEquivalent(typeReference, value);
		}

		// Token: 0x06002ABB RID: 10939 RVA: 0x0008E2A4 File Offset: 0x0008C4A4
		public static bool MatchNewarr(this Instruction instr, Type value)
		{
			TypeReference typeReference;
			return instr.MatchNewarr(out typeReference) && ILPatternMatchingExt.IsEquivalent(typeReference, value);
		}

		// Token: 0x06002ABC RID: 10940 RVA: 0x0008E2C4 File Offset: 0x0008C4C4
		public static bool MatchNewarr<[Nullable(2)] T>(this Instruction instr)
		{
			return instr.MatchNewarr(typeof(T));
		}

		// Token: 0x06002ABD RID: 10941 RVA: 0x0008E2D8 File Offset: 0x0008C4D8
		public static bool MatchNewarr(this Instruction instr, string typeFullName)
		{
			TypeReference typeReference;
			return instr.MatchNewarr(out typeReference) && typeReference.Is(typeFullName);
		}

		// Token: 0x06002ABE RID: 10942 RVA: 0x0008E2F8 File Offset: 0x0008C4F8
		public static bool MatchNewobj(this Instruction instr, [MaybeNullWhen(false)] out MethodReference value)
		{
			if (Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Newobj)
			{
				MethodReference methodReference = instr.Operand as MethodReference;
				if (methodReference != null)
				{
					value = methodReference;
					return true;
				}
			}
			value = null;
			return false;
		}

		// Token: 0x06002ABF RID: 10943 RVA: 0x0008E33C File Offset: 0x0008C53C
		public static bool MatchNewobj(this Instruction instr, MethodReference value)
		{
			MethodReference methodReference;
			return instr.MatchNewobj(out methodReference) && ILPatternMatchingExt.IsEquivalent(methodReference, value);
		}

		// Token: 0x06002AC0 RID: 10944 RVA: 0x0008E35C File Offset: 0x0008C55C
		public static bool MatchNewobj(this Instruction instr, MethodBase value)
		{
			MethodReference methodReference;
			return instr.MatchNewobj(out methodReference) && ILPatternMatchingExt.IsEquivalent(methodReference, value);
		}

		// Token: 0x06002AC1 RID: 10945 RVA: 0x0008E37C File Offset: 0x0008C57C
		public static bool MatchNewobj(this Instruction instr, Type type, string name)
		{
			MethodReference methodReference;
			return instr.MatchNewobj(out methodReference) && ILPatternMatchingExt.IsEquivalent(methodReference, type, name);
		}

		// Token: 0x06002AC2 RID: 10946 RVA: 0x0008E39D File Offset: 0x0008C59D
		public static bool MatchNewobj<[Nullable(2)] T>(this Instruction instr, string name)
		{
			return instr.MatchNewobj(typeof(T), name);
		}

		// Token: 0x06002AC3 RID: 10947 RVA: 0x0008E3B0 File Offset: 0x0008C5B0
		public static bool MatchNewobj(this Instruction instr, string typeFullName, string name)
		{
			MethodReference methodReference;
			return instr.MatchNewobj(out methodReference) && methodReference.Is(typeFullName, name);
		}

		// Token: 0x06002AC4 RID: 10948 RVA: 0x0008E3D1 File Offset: 0x0008C5D1
		public static bool MatchNop(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Nop;
		}

		// Token: 0x06002AC5 RID: 10949 RVA: 0x0008E3ED File Offset: 0x0008C5ED
		public static bool MatchNot(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Not;
		}

		// Token: 0x06002AC6 RID: 10950 RVA: 0x0008E409 File Offset: 0x0008C609
		public static bool MatchOr(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Or;
		}

		// Token: 0x06002AC7 RID: 10951 RVA: 0x0008E425 File Offset: 0x0008C625
		public static bool MatchPop(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Pop;
		}

		// Token: 0x06002AC8 RID: 10952 RVA: 0x0008E441 File Offset: 0x0008C641
		public static bool MatchReadonly(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Readonly;
		}

		// Token: 0x06002AC9 RID: 10953 RVA: 0x0008E45D File Offset: 0x0008C65D
		public static bool MatchRefanytype(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Refanytype;
		}

		// Token: 0x06002ACA RID: 10954 RVA: 0x0008E47C File Offset: 0x0008C67C
		public static bool MatchRefanyval(this Instruction instr, [MaybeNullWhen(false)] out TypeReference value)
		{
			if (Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Refanyval)
			{
				TypeReference typeReference = instr.Operand as TypeReference;
				if (typeReference != null)
				{
					value = typeReference;
					return true;
				}
			}
			value = null;
			return false;
		}

		// Token: 0x06002ACB RID: 10955 RVA: 0x0008E4C0 File Offset: 0x0008C6C0
		public static bool MatchRefanyval(this Instruction instr, TypeReference value)
		{
			TypeReference typeReference;
			return instr.MatchRefanyval(out typeReference) && ILPatternMatchingExt.IsEquivalent(typeReference, value);
		}

		// Token: 0x06002ACC RID: 10956 RVA: 0x0008E4E0 File Offset: 0x0008C6E0
		public static bool MatchRefanyval(this Instruction instr, Type value)
		{
			TypeReference typeReference;
			return instr.MatchRefanyval(out typeReference) && ILPatternMatchingExt.IsEquivalent(typeReference, value);
		}

		// Token: 0x06002ACD RID: 10957 RVA: 0x0008E500 File Offset: 0x0008C700
		public static bool MatchRefanyval<[Nullable(2)] T>(this Instruction instr)
		{
			return instr.MatchRefanyval(typeof(T));
		}

		// Token: 0x06002ACE RID: 10958 RVA: 0x0008E514 File Offset: 0x0008C714
		public static bool MatchRefanyval(this Instruction instr, string typeFullName)
		{
			TypeReference typeReference;
			return instr.MatchRefanyval(out typeReference) && typeReference.Is(typeFullName);
		}

		// Token: 0x06002ACF RID: 10959 RVA: 0x0008E534 File Offset: 0x0008C734
		public static bool MatchRem(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Rem;
		}

		// Token: 0x06002AD0 RID: 10960 RVA: 0x0008E550 File Offset: 0x0008C750
		public static bool MatchRemUn(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Rem_Un;
		}

		// Token: 0x06002AD1 RID: 10961 RVA: 0x0008E56C File Offset: 0x0008C76C
		public static bool MatchRet(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Ret;
		}

		// Token: 0x06002AD2 RID: 10962 RVA: 0x0008E588 File Offset: 0x0008C788
		public static bool MatchRethrow(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Rethrow;
		}

		// Token: 0x06002AD3 RID: 10963 RVA: 0x0008E5A4 File Offset: 0x0008C7A4
		public static bool MatchShl(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Shl;
		}

		// Token: 0x06002AD4 RID: 10964 RVA: 0x0008E5C0 File Offset: 0x0008C7C0
		public static bool MatchShr(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Shr;
		}

		// Token: 0x06002AD5 RID: 10965 RVA: 0x0008E5DC File Offset: 0x0008C7DC
		public static bool MatchShrUn(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Shr_Un;
		}

		// Token: 0x06002AD6 RID: 10966 RVA: 0x0008E5F8 File Offset: 0x0008C7F8
		public static bool MatchSizeof(this Instruction instr, [MaybeNullWhen(false)] out TypeReference value)
		{
			if (Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Sizeof)
			{
				TypeReference typeReference = instr.Operand as TypeReference;
				if (typeReference != null)
				{
					value = typeReference;
					return true;
				}
			}
			value = null;
			return false;
		}

		// Token: 0x06002AD7 RID: 10967 RVA: 0x0008E63C File Offset: 0x0008C83C
		public static bool MatchSizeof(this Instruction instr, TypeReference value)
		{
			TypeReference typeReference;
			return instr.MatchSizeof(out typeReference) && ILPatternMatchingExt.IsEquivalent(typeReference, value);
		}

		// Token: 0x06002AD8 RID: 10968 RVA: 0x0008E65C File Offset: 0x0008C85C
		public static bool MatchSizeof(this Instruction instr, Type value)
		{
			TypeReference typeReference;
			return instr.MatchSizeof(out typeReference) && ILPatternMatchingExt.IsEquivalent(typeReference, value);
		}

		// Token: 0x06002AD9 RID: 10969 RVA: 0x0008E67C File Offset: 0x0008C87C
		public static bool MatchSizeof<[Nullable(2)] T>(this Instruction instr)
		{
			return instr.MatchSizeof(typeof(T));
		}

		// Token: 0x06002ADA RID: 10970 RVA: 0x0008E690 File Offset: 0x0008C890
		public static bool MatchSizeof(this Instruction instr, string typeFullName)
		{
			TypeReference typeReference;
			return instr.MatchSizeof(out typeReference) && typeReference.Is(typeFullName);
		}

		// Token: 0x06002ADB RID: 10971 RVA: 0x0008E6B0 File Offset: 0x0008C8B0
		public static bool MatchStarg(this Instruction instr, int value)
		{
			int num;
			return instr.MatchStarg(out num) && ILPatternMatchingExt.IsEquivalent(num, value);
		}

		// Token: 0x06002ADC RID: 10972 RVA: 0x0008E6D0 File Offset: 0x0008C8D0
		public static bool MatchStarg(this Instruction instr, uint value)
		{
			int num;
			return instr.MatchStarg(out num) && ILPatternMatchingExt.IsEquivalent(num, value);
		}

		// Token: 0x06002ADD RID: 10973 RVA: 0x0008E6F0 File Offset: 0x0008C8F0
		public static bool MatchStelemAny(this Instruction instr, [MaybeNullWhen(false)] out TypeReference value)
		{
			if (Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Stelem_Any)
			{
				TypeReference typeReference = instr.Operand as TypeReference;
				if (typeReference != null)
				{
					value = typeReference;
					return true;
				}
			}
			value = null;
			return false;
		}

		// Token: 0x06002ADE RID: 10974 RVA: 0x0008E734 File Offset: 0x0008C934
		public static bool MatchStelemAny(this Instruction instr, TypeReference value)
		{
			TypeReference typeReference;
			return instr.MatchStelemAny(out typeReference) && ILPatternMatchingExt.IsEquivalent(typeReference, value);
		}

		// Token: 0x06002ADF RID: 10975 RVA: 0x0008E754 File Offset: 0x0008C954
		public static bool MatchStelemAny(this Instruction instr, Type value)
		{
			TypeReference typeReference;
			return instr.MatchStelemAny(out typeReference) && ILPatternMatchingExt.IsEquivalent(typeReference, value);
		}

		// Token: 0x06002AE0 RID: 10976 RVA: 0x0008E774 File Offset: 0x0008C974
		public static bool MatchStelemAny<[Nullable(2)] T>(this Instruction instr)
		{
			return instr.MatchStelemAny(typeof(T));
		}

		// Token: 0x06002AE1 RID: 10977 RVA: 0x0008E788 File Offset: 0x0008C988
		public static bool MatchStelemAny(this Instruction instr, string typeFullName)
		{
			TypeReference typeReference;
			return instr.MatchStelemAny(out typeReference) && typeReference.Is(typeFullName);
		}

		// Token: 0x06002AE2 RID: 10978 RVA: 0x0008E7A8 File Offset: 0x0008C9A8
		public static bool MatchStelemI(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Stelem_I;
		}

		// Token: 0x06002AE3 RID: 10979 RVA: 0x0008E7C4 File Offset: 0x0008C9C4
		public static bool MatchStelemI1(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Stelem_I1;
		}

		// Token: 0x06002AE4 RID: 10980 RVA: 0x0008E7E0 File Offset: 0x0008C9E0
		public static bool MatchStelemI2(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Stelem_I2;
		}

		// Token: 0x06002AE5 RID: 10981 RVA: 0x0008E7FC File Offset: 0x0008C9FC
		public static bool MatchStelemI4(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Stelem_I4;
		}

		// Token: 0x06002AE6 RID: 10982 RVA: 0x0008E818 File Offset: 0x0008CA18
		public static bool MatchStelemI8(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Stelem_I8;
		}

		// Token: 0x06002AE7 RID: 10983 RVA: 0x0008E834 File Offset: 0x0008CA34
		public static bool MatchStelemR4(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Stelem_R4;
		}

		// Token: 0x06002AE8 RID: 10984 RVA: 0x0008E850 File Offset: 0x0008CA50
		public static bool MatchStelemR8(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Stelem_R8;
		}

		// Token: 0x06002AE9 RID: 10985 RVA: 0x0008E86C File Offset: 0x0008CA6C
		public static bool MatchStelemRef(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Stelem_Ref;
		}

		// Token: 0x06002AEA RID: 10986 RVA: 0x0008E888 File Offset: 0x0008CA88
		public static bool MatchStfld(this Instruction instr, [MaybeNullWhen(false)] out FieldReference value)
		{
			if (Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Stfld)
			{
				FieldReference fieldReference = instr.Operand as FieldReference;
				if (fieldReference != null)
				{
					value = fieldReference;
					return true;
				}
			}
			value = null;
			return false;
		}

		// Token: 0x06002AEB RID: 10987 RVA: 0x0008E8CC File Offset: 0x0008CACC
		public static bool MatchStfld(this Instruction instr, FieldReference value)
		{
			FieldReference fieldReference;
			return instr.MatchStfld(out fieldReference) && ILPatternMatchingExt.IsEquivalent(fieldReference, value);
		}

		// Token: 0x06002AEC RID: 10988 RVA: 0x0008E8EC File Offset: 0x0008CAEC
		public static bool MatchStfld(this Instruction instr, FieldInfo value)
		{
			FieldReference fieldReference;
			return instr.MatchStfld(out fieldReference) && ILPatternMatchingExt.IsEquivalent(fieldReference, value);
		}

		// Token: 0x06002AED RID: 10989 RVA: 0x0008E90C File Offset: 0x0008CB0C
		public static bool MatchStfld(this Instruction instr, Type type, string name)
		{
			FieldReference fieldReference;
			return instr.MatchStfld(out fieldReference) && ILPatternMatchingExt.IsEquivalent(fieldReference, type, name);
		}

		// Token: 0x06002AEE RID: 10990 RVA: 0x0008E92D File Offset: 0x0008CB2D
		public static bool MatchStfld<[Nullable(2)] T>(this Instruction instr, string name)
		{
			return instr.MatchStfld(typeof(T), name);
		}

		// Token: 0x06002AEF RID: 10991 RVA: 0x0008E940 File Offset: 0x0008CB40
		public static bool MatchStfld(this Instruction instr, string typeFullName, string name)
		{
			FieldReference fieldReference;
			return instr.MatchStfld(out fieldReference) && fieldReference.Is(typeFullName, name);
		}

		// Token: 0x06002AF0 RID: 10992 RVA: 0x0008E961 File Offset: 0x0008CB61
		public static bool MatchStindI(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Stind_I;
		}

		// Token: 0x06002AF1 RID: 10993 RVA: 0x0008E97D File Offset: 0x0008CB7D
		public static bool MatchStindI1(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Stind_I1;
		}

		// Token: 0x06002AF2 RID: 10994 RVA: 0x0008E999 File Offset: 0x0008CB99
		public static bool MatchStindI2(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Stind_I2;
		}

		// Token: 0x06002AF3 RID: 10995 RVA: 0x0008E9B5 File Offset: 0x0008CBB5
		public static bool MatchStindI4(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Stind_I4;
		}

		// Token: 0x06002AF4 RID: 10996 RVA: 0x0008E9D1 File Offset: 0x0008CBD1
		public static bool MatchStindI8(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Stind_I8;
		}

		// Token: 0x06002AF5 RID: 10997 RVA: 0x0008E9ED File Offset: 0x0008CBED
		public static bool MatchStindR4(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Stind_R4;
		}

		// Token: 0x06002AF6 RID: 10998 RVA: 0x0008EA09 File Offset: 0x0008CC09
		public static bool MatchStindR8(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Stind_R8;
		}

		// Token: 0x06002AF7 RID: 10999 RVA: 0x0008EA25 File Offset: 0x0008CC25
		public static bool MatchStindRef(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Stind_Ref;
		}

		// Token: 0x06002AF8 RID: 11000 RVA: 0x0008EA41 File Offset: 0x0008CC41
		public static bool MatchStloc0(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Stloc_0;
		}

		// Token: 0x06002AF9 RID: 11001 RVA: 0x0008EA5D File Offset: 0x0008CC5D
		public static bool MatchStloc1(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Stloc_1;
		}

		// Token: 0x06002AFA RID: 11002 RVA: 0x0008EA79 File Offset: 0x0008CC79
		public static bool MatchStloc2(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Stloc_2;
		}

		// Token: 0x06002AFB RID: 11003 RVA: 0x0008EA95 File Offset: 0x0008CC95
		public static bool MatchStloc3(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Stloc_3;
		}

		// Token: 0x06002AFC RID: 11004 RVA: 0x0008EAB4 File Offset: 0x0008CCB4
		public static bool MatchStloc(this Instruction instr, int value)
		{
			int num;
			return instr.MatchStloc(out num) && ILPatternMatchingExt.IsEquivalent(num, value);
		}

		// Token: 0x06002AFD RID: 11005 RVA: 0x0008EAD4 File Offset: 0x0008CCD4
		public static bool MatchStloc(this Instruction instr, uint value)
		{
			int num;
			return instr.MatchStloc(out num) && ILPatternMatchingExt.IsEquivalent(num, value);
		}

		// Token: 0x06002AFE RID: 11006 RVA: 0x0008EAF4 File Offset: 0x0008CCF4
		public static bool MatchStobj(this Instruction instr, [MaybeNullWhen(false)] out TypeReference value)
		{
			if (Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Stobj)
			{
				TypeReference typeReference = instr.Operand as TypeReference;
				if (typeReference != null)
				{
					value = typeReference;
					return true;
				}
			}
			value = null;
			return false;
		}

		// Token: 0x06002AFF RID: 11007 RVA: 0x0008EB38 File Offset: 0x0008CD38
		public static bool MatchStobj(this Instruction instr, TypeReference value)
		{
			TypeReference typeReference;
			return instr.MatchStobj(out typeReference) && ILPatternMatchingExt.IsEquivalent(typeReference, value);
		}

		// Token: 0x06002B00 RID: 11008 RVA: 0x0008EB58 File Offset: 0x0008CD58
		public static bool MatchStobj(this Instruction instr, Type value)
		{
			TypeReference typeReference;
			return instr.MatchStobj(out typeReference) && ILPatternMatchingExt.IsEquivalent(typeReference, value);
		}

		// Token: 0x06002B01 RID: 11009 RVA: 0x0008EB78 File Offset: 0x0008CD78
		public static bool MatchStobj<[Nullable(2)] T>(this Instruction instr)
		{
			return instr.MatchStobj(typeof(T));
		}

		// Token: 0x06002B02 RID: 11010 RVA: 0x0008EB8C File Offset: 0x0008CD8C
		public static bool MatchStobj(this Instruction instr, string typeFullName)
		{
			TypeReference typeReference;
			return instr.MatchStobj(out typeReference) && typeReference.Is(typeFullName);
		}

		// Token: 0x06002B03 RID: 11011 RVA: 0x0008EBAC File Offset: 0x0008CDAC
		public static bool MatchStsfld(this Instruction instr, [MaybeNullWhen(false)] out FieldReference value)
		{
			if (Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Stsfld)
			{
				FieldReference fieldReference = instr.Operand as FieldReference;
				if (fieldReference != null)
				{
					value = fieldReference;
					return true;
				}
			}
			value = null;
			return false;
		}

		// Token: 0x06002B04 RID: 11012 RVA: 0x0008EBF0 File Offset: 0x0008CDF0
		public static bool MatchStsfld(this Instruction instr, FieldReference value)
		{
			FieldReference fieldReference;
			return instr.MatchStsfld(out fieldReference) && ILPatternMatchingExt.IsEquivalent(fieldReference, value);
		}

		// Token: 0x06002B05 RID: 11013 RVA: 0x0008EC10 File Offset: 0x0008CE10
		public static bool MatchStsfld(this Instruction instr, FieldInfo value)
		{
			FieldReference fieldReference;
			return instr.MatchStsfld(out fieldReference) && ILPatternMatchingExt.IsEquivalent(fieldReference, value);
		}

		// Token: 0x06002B06 RID: 11014 RVA: 0x0008EC30 File Offset: 0x0008CE30
		public static bool MatchStsfld(this Instruction instr, Type type, string name)
		{
			FieldReference fieldReference;
			return instr.MatchStsfld(out fieldReference) && ILPatternMatchingExt.IsEquivalent(fieldReference, type, name);
		}

		// Token: 0x06002B07 RID: 11015 RVA: 0x0008EC51 File Offset: 0x0008CE51
		public static bool MatchStsfld<[Nullable(2)] T>(this Instruction instr, string name)
		{
			return instr.MatchStsfld(typeof(T), name);
		}

		// Token: 0x06002B08 RID: 11016 RVA: 0x0008EC64 File Offset: 0x0008CE64
		public static bool MatchStsfld(this Instruction instr, string typeFullName, string name)
		{
			FieldReference fieldReference;
			return instr.MatchStsfld(out fieldReference) && fieldReference.Is(typeFullName, name);
		}

		// Token: 0x06002B09 RID: 11017 RVA: 0x0008EC85 File Offset: 0x0008CE85
		public static bool MatchSub(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Sub;
		}

		// Token: 0x06002B0A RID: 11018 RVA: 0x0008ECA1 File Offset: 0x0008CEA1
		public static bool MatchSubOvf(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Sub_Ovf;
		}

		// Token: 0x06002B0B RID: 11019 RVA: 0x0008ECBD File Offset: 0x0008CEBD
		public static bool MatchSubOvfUn(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Sub_Ovf_Un;
		}

		// Token: 0x06002B0C RID: 11020 RVA: 0x0008ECDC File Offset: 0x0008CEDC
		public static bool MatchSwitch(this Instruction instr, [MaybeNullWhen(false)] out ILLabel[] value)
		{
			if (Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Switch)
			{
				ILLabel[] array = instr.Operand as ILLabel[];
				if (array != null)
				{
					value = array;
					return true;
				}
			}
			value = null;
			return false;
		}

		// Token: 0x06002B0D RID: 11021 RVA: 0x0008ED20 File Offset: 0x0008CF20
		public static bool MatchSwitch(this Instruction instr, ILLabel[] value)
		{
			ILLabel[] array;
			return instr.MatchSwitch(out array) && ILPatternMatchingExt.IsEquivalent(array, value);
		}

		// Token: 0x06002B0E RID: 11022 RVA: 0x0008ED40 File Offset: 0x0008CF40
		public static bool MatchSwitch(this Instruction instr, Instruction[] value)
		{
			ILLabel[] array;
			return instr.MatchSwitch(out array) && ILPatternMatchingExt.IsEquivalent(array, value);
		}

		// Token: 0x06002B0F RID: 11023 RVA: 0x0008ED60 File Offset: 0x0008CF60
		public static bool MatchTail(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Tail;
		}

		// Token: 0x06002B10 RID: 11024 RVA: 0x0008ED7C File Offset: 0x0008CF7C
		public static bool MatchThrow(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Throw;
		}

		// Token: 0x06002B11 RID: 11025 RVA: 0x0008ED98 File Offset: 0x0008CF98
		public static bool MatchUnaligned(this Instruction instr, [MaybeNullWhen(false)] out byte value)
		{
			if (Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Unaligned)
			{
				object operand = instr.Operand;
				if (operand is byte)
				{
					byte b = (byte)operand;
					value = b;
					return true;
				}
			}
			value = 0;
			return false;
		}

		// Token: 0x06002B12 RID: 11026 RVA: 0x0008EDE0 File Offset: 0x0008CFE0
		public static bool MatchUnaligned(this Instruction instr, byte value)
		{
			byte b;
			return instr.MatchUnaligned(out b) && ILPatternMatchingExt.IsEquivalent((int)b, (int)value);
		}

		// Token: 0x06002B13 RID: 11027 RVA: 0x0008EE00 File Offset: 0x0008D000
		public static bool MatchUnbox(this Instruction instr, [MaybeNullWhen(false)] out TypeReference value)
		{
			if (Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Unbox)
			{
				TypeReference typeReference = instr.Operand as TypeReference;
				if (typeReference != null)
				{
					value = typeReference;
					return true;
				}
			}
			value = null;
			return false;
		}

		// Token: 0x06002B14 RID: 11028 RVA: 0x0008EE44 File Offset: 0x0008D044
		public static bool MatchUnbox(this Instruction instr, TypeReference value)
		{
			TypeReference typeReference;
			return instr.MatchUnbox(out typeReference) && ILPatternMatchingExt.IsEquivalent(typeReference, value);
		}

		// Token: 0x06002B15 RID: 11029 RVA: 0x0008EE64 File Offset: 0x0008D064
		public static bool MatchUnbox(this Instruction instr, Type value)
		{
			TypeReference typeReference;
			return instr.MatchUnbox(out typeReference) && ILPatternMatchingExt.IsEquivalent(typeReference, value);
		}

		// Token: 0x06002B16 RID: 11030 RVA: 0x0008EE84 File Offset: 0x0008D084
		public static bool MatchUnbox<[Nullable(2)] T>(this Instruction instr)
		{
			return instr.MatchUnbox(typeof(T));
		}

		// Token: 0x06002B17 RID: 11031 RVA: 0x0008EE98 File Offset: 0x0008D098
		public static bool MatchUnbox(this Instruction instr, string typeFullName)
		{
			TypeReference typeReference;
			return instr.MatchUnbox(out typeReference) && typeReference.Is(typeFullName);
		}

		// Token: 0x06002B18 RID: 11032 RVA: 0x0008EEB8 File Offset: 0x0008D0B8
		public static bool MatchUnboxAny(this Instruction instr, [MaybeNullWhen(false)] out TypeReference value)
		{
			if (Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Unbox_Any)
			{
				TypeReference typeReference = instr.Operand as TypeReference;
				if (typeReference != null)
				{
					value = typeReference;
					return true;
				}
			}
			value = null;
			return false;
		}

		// Token: 0x06002B19 RID: 11033 RVA: 0x0008EEFC File Offset: 0x0008D0FC
		public static bool MatchUnboxAny(this Instruction instr, TypeReference value)
		{
			TypeReference typeReference;
			return instr.MatchUnboxAny(out typeReference) && ILPatternMatchingExt.IsEquivalent(typeReference, value);
		}

		// Token: 0x06002B1A RID: 11034 RVA: 0x0008EF1C File Offset: 0x0008D11C
		public static bool MatchUnboxAny(this Instruction instr, Type value)
		{
			TypeReference typeReference;
			return instr.MatchUnboxAny(out typeReference) && ILPatternMatchingExt.IsEquivalent(typeReference, value);
		}

		// Token: 0x06002B1B RID: 11035 RVA: 0x0008EF3C File Offset: 0x0008D13C
		public static bool MatchUnboxAny<[Nullable(2)] T>(this Instruction instr)
		{
			return instr.MatchUnboxAny(typeof(T));
		}

		// Token: 0x06002B1C RID: 11036 RVA: 0x0008EF50 File Offset: 0x0008D150
		public static bool MatchUnboxAny(this Instruction instr, string typeFullName)
		{
			TypeReference typeReference;
			return instr.MatchUnboxAny(out typeReference) && typeReference.Is(typeFullName);
		}

		// Token: 0x06002B1D RID: 11037 RVA: 0x0008EF70 File Offset: 0x0008D170
		public static bool MatchVolatile(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Volatile;
		}

		// Token: 0x06002B1E RID: 11038 RVA: 0x0008EF8C File Offset: 0x0008D18C
		public static bool MatchXor(this Instruction instr)
		{
			return Helpers.ThrowIfNull<Instruction>(instr, "instr").OpCode == OpCodes.Xor;
		}

		// Token: 0x02000849 RID: 2121
		[Nullable(0)]
		private sealed class ParameterRefEqualityComparer : IEqualityComparer<ParameterReference>
		{
			// Token: 0x06002B1F RID: 11039 RVA: 0x0008EFA8 File Offset: 0x0008D1A8
			[NullableContext(2)]
			public bool Equals(ParameterReference x, ParameterReference y)
			{
				if (x == null)
				{
					return y == null;
				}
				return y != null && ILPatternMatchingExt.IsEquivalent(x.ParameterType, y.ParameterType);
			}

			// Token: 0x06002B20 RID: 11040 RVA: 0x0008EFC8 File Offset: 0x0008D1C8
			public int GetHashCode([DisallowNull] ParameterReference obj)
			{
				return obj.ParameterType.GetHashCode();
			}

			// Token: 0x0400397D RID: 14717
			public static readonly ILPatternMatchingExt.ParameterRefEqualityComparer Instance = new ILPatternMatchingExt.ParameterRefEqualityComparer();
		}
	}
}
