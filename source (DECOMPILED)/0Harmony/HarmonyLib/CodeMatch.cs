using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Reflection.Emit;

namespace HarmonyLib
{
	// Token: 0x0200018F RID: 399
	public class CodeMatch : CodeInstruction
	{
		// Token: 0x170001DD RID: 477
		// (get) Token: 0x06000657 RID: 1623 RVA: 0x00014B1A File Offset: 0x00012D1A
		// (set) Token: 0x06000658 RID: 1624 RVA: 0x00014B28 File Offset: 0x00012D28
		[Obsolete("Use opcodeSet instead")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public List<OpCode> opcodes
		{
			get
			{
				return this.opcodeSet.ToList<OpCode>();
			}
			set
			{
				HashSet<OpCode> hashSet = new HashSet<OpCode>();
				foreach (OpCode opCode in value)
				{
					hashSet.Add(opCode);
				}
				this.opcodeSet = hashSet;
			}
		}

		// Token: 0x06000659 RID: 1625 RVA: 0x00014B84 File Offset: 0x00012D84
		internal CodeMatch Set(object operand, string name)
		{
			if (this.operand == null)
			{
				this.operand = operand;
			}
			if (operand != null)
			{
				this.operands.Add(operand);
			}
			if (this.name == null)
			{
				this.name = name;
			}
			return this;
		}

		// Token: 0x0600065A RID: 1626 RVA: 0x00014BB4 File Offset: 0x00012DB4
		internal CodeMatch Set(OpCode opcode, object operand, string name)
		{
			this.opcode = opcode;
			this.opcodeSet.Add(opcode);
			if (this.operand == null)
			{
				this.operand = operand;
			}
			if (operand != null)
			{
				this.operands.Add(operand);
			}
			if (this.name == null)
			{
				this.name = name;
			}
			return this;
		}

		// Token: 0x0600065B RID: 1627 RVA: 0x00014C04 File Offset: 0x00012E04
		public CodeMatch(OpCode? opcode = null, object operand = null, string name = null)
		{
			if (opcode != null)
			{
				OpCode valueOrDefault = opcode.GetValueOrDefault();
				this.opcode = valueOrDefault;
				this.opcodeSet.Add(valueOrDefault);
			}
			if (operand != null)
			{
				this.operands.Add(operand);
			}
			this.operand = operand;
			this.name = name;
		}

		// Token: 0x0600065C RID: 1628 RVA: 0x00014C88 File Offset: 0x00012E88
		public static CodeMatch WithOpcodes(HashSet<OpCode> opcodes, object operand = null, string name = null)
		{
			return new CodeMatch(null, operand, name)
			{
				opcodeSet = opcodes
			};
		}

		// Token: 0x0600065D RID: 1629 RVA: 0x00014CAC File Offset: 0x00012EAC
		public CodeMatch(Expression<Action> expression, string name = null)
		{
			this.opcodeSet.UnionWith(CodeInstructionExtensions.opcodesCalling);
			this.operand = SymbolExtensions.GetMethodInfo(expression);
			if (this.operand != null)
			{
				this.operands.Add(this.operand);
			}
			this.name = name;
		}

		// Token: 0x0600065E RID: 1630 RVA: 0x00014D28 File Offset: 0x00012F28
		public CodeMatch(LambdaExpression expression, string name = null)
		{
			this.opcodeSet.UnionWith(CodeInstructionExtensions.opcodesCalling);
			this.operand = SymbolExtensions.GetMethodInfo(expression);
			if (this.operand != null)
			{
				this.operands.Add(this.operand);
			}
			this.name = name;
		}

		// Token: 0x0600065F RID: 1631 RVA: 0x00014DA3 File Offset: 0x00012FA3
		public CodeMatch(CodeInstruction instruction, string name = null)
			: this(new OpCode?(instruction.opcode), instruction.operand, name)
		{
		}

		// Token: 0x06000660 RID: 1632 RVA: 0x00014DC0 File Offset: 0x00012FC0
		public CodeMatch(Func<CodeInstruction, bool> predicate, string name = null)
		{
			this.predicate = predicate;
			this.name = name;
		}

		// Token: 0x06000661 RID: 1633 RVA: 0x00014E10 File Offset: 0x00013010
		internal bool Matches(List<CodeInstruction> codes, CodeInstruction instruction)
		{
			if (this.predicate != null)
			{
				return this.predicate(instruction);
			}
			if (this.opcodeSet.Count > 0 && !this.opcodeSet.Contains(instruction.opcode))
			{
				return false;
			}
			if (this.operands.Count > 0 && !this.operands.Contains(instruction.operand))
			{
				return false;
			}
			if (this.labels.Count > 0 && !this.labels.Intersect<Label>(instruction.labels).Any<Label>())
			{
				return false;
			}
			if (this.blocks.Count > 0 && !this.blocks.Intersect<ExceptionBlock>(instruction.blocks).Any<ExceptionBlock>())
			{
				return false;
			}
			if (this.jumpsFrom.Count > 0 && !this.jumpsFrom.Select<int, object>((int index) => codes[index].operand).OfType<Label>().Intersect<Label>(instruction.labels)
				.Any<Label>())
			{
				return false;
			}
			if (this.jumpsTo.Count > 0)
			{
				object operand = instruction.operand;
				if (operand == null || operand.GetType() != typeof(Label))
				{
					return false;
				}
				Label label = (Label)operand;
				IEnumerable<int> enumerable = from idx in Enumerable.Range(0, codes.Count)
					where codes[idx].labels.Contains(label)
					select idx;
				if (!this.jumpsTo.Intersect<int>(enumerable).Any<int>())
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000662 RID: 1634 RVA: 0x00014F9C File Offset: 0x0001319C
		public static CodeMatch IsLdarg(int? n = null)
		{
			return new CodeMatch((CodeInstruction instruction) => instruction.IsLdarg(n), null);
		}

		// Token: 0x06000663 RID: 1635 RVA: 0x00014FC8 File Offset: 0x000131C8
		public static CodeMatch IsLdarga(int? n = null)
		{
			return new CodeMatch((CodeInstruction instruction) => instruction.IsLdarga(n), null);
		}

		// Token: 0x06000664 RID: 1636 RVA: 0x00014FF4 File Offset: 0x000131F4
		public static CodeMatch IsStarg(int? n = null)
		{
			return new CodeMatch((CodeInstruction instruction) => instruction.IsStarg(n), null);
		}

		// Token: 0x06000665 RID: 1637 RVA: 0x00015020 File Offset: 0x00013220
		public static CodeMatch IsLdloc(LocalBuilder variable = null)
		{
			return new CodeMatch((CodeInstruction instruction) => instruction.IsLdloc(variable), null);
		}

		// Token: 0x06000666 RID: 1638 RVA: 0x0001504C File Offset: 0x0001324C
		public static CodeMatch IsStloc(LocalBuilder variable = null)
		{
			return new CodeMatch((CodeInstruction instruction) => instruction.IsStloc(variable), null);
		}

		// Token: 0x06000667 RID: 1639 RVA: 0x00015078 File Offset: 0x00013278
		public static CodeMatch Calls(MethodInfo method)
		{
			return CodeMatch.WithOpcodes(CodeInstructionExtensions.opcodesCalling, method, null);
		}

		// Token: 0x06000668 RID: 1640 RVA: 0x00015086 File Offset: 0x00013286
		public static CodeMatch LoadsConstant()
		{
			return new CodeMatch((CodeInstruction instruction) => instruction.LoadsConstant(), null);
		}

		// Token: 0x06000669 RID: 1641 RVA: 0x000150B0 File Offset: 0x000132B0
		public static CodeMatch LoadsConstant(long number)
		{
			return new CodeMatch((CodeInstruction instruction) => instruction.LoadsConstant(number), null);
		}

		// Token: 0x0600066A RID: 1642 RVA: 0x000150DC File Offset: 0x000132DC
		public static CodeMatch LoadsConstant(double number)
		{
			return new CodeMatch((CodeInstruction instruction) => instruction.LoadsConstant(number), null);
		}

		// Token: 0x0600066B RID: 1643 RVA: 0x00015108 File Offset: 0x00013308
		public static CodeMatch LoadsConstant(Enum e)
		{
			return new CodeMatch((CodeInstruction instruction) => instruction.LoadsConstant(e), null);
		}

		// Token: 0x0600066C RID: 1644 RVA: 0x00015134 File Offset: 0x00013334
		public static CodeMatch LoadsConstant(string str)
		{
			return new CodeMatch((CodeInstruction instruction) => instruction.LoadsConstant(str), null);
		}

		// Token: 0x0600066D RID: 1645 RVA: 0x00015160 File Offset: 0x00013360
		public static CodeMatch LoadsField(FieldInfo field, bool byAddress = false)
		{
			return new CodeMatch((CodeInstruction instruction) => instruction.LoadsField(field, byAddress), null);
		}

		// Token: 0x0600066E RID: 1646 RVA: 0x00015194 File Offset: 0x00013394
		public static CodeMatch StoresField(FieldInfo field)
		{
			return new CodeMatch((CodeInstruction instruction) => instruction.StoresField(field), null);
		}

		// Token: 0x0600066F RID: 1647 RVA: 0x000151C0 File Offset: 0x000133C0
		public static CodeMatch Calls(Expression<Action> expression)
		{
			return new CodeMatch(expression, null);
		}

		// Token: 0x06000670 RID: 1648 RVA: 0x000151C9 File Offset: 0x000133C9
		public static CodeMatch Calls(LambdaExpression expression)
		{
			return new CodeMatch(expression, null);
		}

		// Token: 0x06000671 RID: 1649 RVA: 0x000151D2 File Offset: 0x000133D2
		public static CodeMatch LoadsLocal(bool useAddress = false, string name = null)
		{
			return CodeMatch.WithOpcodes(useAddress ? CodeInstructionExtensions.opcodesLoadingLocalByAddress : CodeInstructionExtensions.opcodesLoadingLocalNormal, null, name);
		}

		// Token: 0x06000672 RID: 1650 RVA: 0x000151EA File Offset: 0x000133EA
		public static CodeMatch StoresLocal(string name = null)
		{
			return CodeMatch.WithOpcodes(CodeInstructionExtensions.opcodesStoringLocal, null, name);
		}

		// Token: 0x06000673 RID: 1651 RVA: 0x000151F8 File Offset: 0x000133F8
		public static CodeMatch LoadsArgument(bool useAddress = false, string name = null)
		{
			return CodeMatch.WithOpcodes(useAddress ? CodeInstructionExtensions.opcodesLoadingArgumentByAddress : CodeInstructionExtensions.opcodesLoadingArgumentNormal, null, name);
		}

		// Token: 0x06000674 RID: 1652 RVA: 0x00015210 File Offset: 0x00013410
		public static CodeMatch StoresArgument(string name = null)
		{
			return CodeMatch.WithOpcodes(CodeInstructionExtensions.opcodesStoringArgument, null, name);
		}

		// Token: 0x06000675 RID: 1653 RVA: 0x0001521E File Offset: 0x0001341E
		public static CodeMatch Branches(string name = null)
		{
			return CodeMatch.WithOpcodes(CodeInstructionExtensions.opcodesBranching, null, name);
		}

		// Token: 0x06000676 RID: 1654 RVA: 0x0001522C File Offset: 0x0001342C
		public override string ToString()
		{
			string text = "[";
			if (this.name != null)
			{
				text = text + this.name + ": ";
			}
			if (this.opcodeSet.Count > 0)
			{
				text = text + "opcodes=" + this.opcodeSet.Join<OpCode>(null, ", ") + " ";
			}
			if (this.operands.Count > 0)
			{
				text = text + "operands=" + this.operands.Join<object>(null, ", ") + " ";
			}
			if (this.labels.Count > 0)
			{
				text = text + "labels=" + this.labels.Join<Label>(null, ", ") + " ";
			}
			if (this.blocks.Count > 0)
			{
				text = text + "blocks=" + this.blocks.Join<ExceptionBlock>(null, ", ") + " ";
			}
			if (this.jumpsFrom.Count > 0)
			{
				text = text + "jumpsFrom=" + this.jumpsFrom.Join<int>(null, ", ") + " ";
			}
			if (this.jumpsTo.Count > 0)
			{
				text = text + "jumpsTo=" + this.jumpsTo.Join<int>(null, ", ") + " ";
			}
			if (this.predicate != null)
			{
				text += "predicate=yes ";
			}
			return text.TrimEnd(Array.Empty<char>()) + "]";
		}

		// Token: 0x040001F1 RID: 497
		public string name;

		// Token: 0x040001F2 RID: 498
		public HashSet<OpCode> opcodeSet = new HashSet<OpCode>();

		// Token: 0x040001F3 RID: 499
		public List<object> operands = new List<object>();

		// Token: 0x040001F4 RID: 500
		public List<int> jumpsFrom = new List<int>();

		// Token: 0x040001F5 RID: 501
		public List<int> jumpsTo = new List<int>();

		// Token: 0x040001F6 RID: 502
		public Func<CodeInstruction, bool> predicate;
	}
}
