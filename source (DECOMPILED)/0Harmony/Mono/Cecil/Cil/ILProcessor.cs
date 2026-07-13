using System;
using Mono.Collections.Generic;

namespace Mono.Cecil.Cil
{
	// Token: 0x020002D1 RID: 721
	internal sealed class ILProcessor
	{
		// Token: 0x170004C3 RID: 1219
		// (get) Token: 0x06001244 RID: 4676 RVA: 0x0003A46C File Offset: 0x0003866C
		public MethodBody Body
		{
			get
			{
				return this.body;
			}
		}

		// Token: 0x06001245 RID: 4677 RVA: 0x0003A474 File Offset: 0x00038674
		internal ILProcessor(MethodBody body)
		{
			this.body = body;
			this.instructions = body.Instructions;
		}

		// Token: 0x06001246 RID: 4678 RVA: 0x0003A48F File Offset: 0x0003868F
		public Instruction Create(OpCode opcode)
		{
			return Instruction.Create(opcode);
		}

		// Token: 0x06001247 RID: 4679 RVA: 0x0003A497 File Offset: 0x00038697
		public Instruction Create(OpCode opcode, TypeReference type)
		{
			return Instruction.Create(opcode, type);
		}

		// Token: 0x06001248 RID: 4680 RVA: 0x0003A4A0 File Offset: 0x000386A0
		public Instruction Create(OpCode opcode, CallSite site)
		{
			return Instruction.Create(opcode, site);
		}

		// Token: 0x06001249 RID: 4681 RVA: 0x0003A4A9 File Offset: 0x000386A9
		public Instruction Create(OpCode opcode, MethodReference method)
		{
			return Instruction.Create(opcode, method);
		}

		// Token: 0x0600124A RID: 4682 RVA: 0x0003A4B2 File Offset: 0x000386B2
		public Instruction Create(OpCode opcode, FieldReference field)
		{
			return Instruction.Create(opcode, field);
		}

		// Token: 0x0600124B RID: 4683 RVA: 0x0003A4BB File Offset: 0x000386BB
		public Instruction Create(OpCode opcode, string value)
		{
			return Instruction.Create(opcode, value);
		}

		// Token: 0x0600124C RID: 4684 RVA: 0x0003A4C4 File Offset: 0x000386C4
		public Instruction Create(OpCode opcode, sbyte value)
		{
			return Instruction.Create(opcode, value);
		}

		// Token: 0x0600124D RID: 4685 RVA: 0x0003A4D0 File Offset: 0x000386D0
		public Instruction Create(OpCode opcode, byte value)
		{
			if (opcode.OperandType == OperandType.ShortInlineVar)
			{
				return Instruction.Create(opcode, this.body.Variables[(int)value]);
			}
			if (opcode.OperandType == OperandType.ShortInlineArg)
			{
				return Instruction.Create(opcode, this.body.GetParameter((int)value));
			}
			return Instruction.Create(opcode, value);
		}

		// Token: 0x0600124E RID: 4686 RVA: 0x0003A528 File Offset: 0x00038728
		public Instruction Create(OpCode opcode, int value)
		{
			if (opcode.OperandType == OperandType.InlineVar)
			{
				return Instruction.Create(opcode, this.body.Variables[value]);
			}
			if (opcode.OperandType == OperandType.InlineArg)
			{
				return Instruction.Create(opcode, this.body.GetParameter(value));
			}
			return Instruction.Create(opcode, value);
		}

		// Token: 0x0600124F RID: 4687 RVA: 0x0003A57D File Offset: 0x0003877D
		public Instruction Create(OpCode opcode, long value)
		{
			return Instruction.Create(opcode, value);
		}

		// Token: 0x06001250 RID: 4688 RVA: 0x0003A586 File Offset: 0x00038786
		public Instruction Create(OpCode opcode, float value)
		{
			return Instruction.Create(opcode, value);
		}

		// Token: 0x06001251 RID: 4689 RVA: 0x0003A58F File Offset: 0x0003878F
		public Instruction Create(OpCode opcode, double value)
		{
			return Instruction.Create(opcode, value);
		}

		// Token: 0x06001252 RID: 4690 RVA: 0x0003A598 File Offset: 0x00038798
		public Instruction Create(OpCode opcode, Instruction target)
		{
			return Instruction.Create(opcode, target);
		}

		// Token: 0x06001253 RID: 4691 RVA: 0x0003A5A1 File Offset: 0x000387A1
		public Instruction Create(OpCode opcode, Instruction[] targets)
		{
			return Instruction.Create(opcode, targets);
		}

		// Token: 0x06001254 RID: 4692 RVA: 0x0003A5AA File Offset: 0x000387AA
		public Instruction Create(OpCode opcode, VariableDefinition variable)
		{
			return Instruction.Create(opcode, variable);
		}

		// Token: 0x06001255 RID: 4693 RVA: 0x0003A5B3 File Offset: 0x000387B3
		public Instruction Create(OpCode opcode, ParameterDefinition parameter)
		{
			return Instruction.Create(opcode, parameter);
		}

		// Token: 0x06001256 RID: 4694 RVA: 0x0003A5BC File Offset: 0x000387BC
		public void Emit(OpCode opcode)
		{
			this.Append(this.Create(opcode));
		}

		// Token: 0x06001257 RID: 4695 RVA: 0x0003A5CB File Offset: 0x000387CB
		public void Emit(OpCode opcode, TypeReference type)
		{
			this.Append(this.Create(opcode, type));
		}

		// Token: 0x06001258 RID: 4696 RVA: 0x0003A5DB File Offset: 0x000387DB
		public void Emit(OpCode opcode, MethodReference method)
		{
			this.Append(this.Create(opcode, method));
		}

		// Token: 0x06001259 RID: 4697 RVA: 0x0003A5EB File Offset: 0x000387EB
		public void Emit(OpCode opcode, CallSite site)
		{
			this.Append(this.Create(opcode, site));
		}

		// Token: 0x0600125A RID: 4698 RVA: 0x0003A5FB File Offset: 0x000387FB
		public void Emit(OpCode opcode, FieldReference field)
		{
			this.Append(this.Create(opcode, field));
		}

		// Token: 0x0600125B RID: 4699 RVA: 0x0003A60B File Offset: 0x0003880B
		public void Emit(OpCode opcode, string value)
		{
			this.Append(this.Create(opcode, value));
		}

		// Token: 0x0600125C RID: 4700 RVA: 0x0003A61B File Offset: 0x0003881B
		public void Emit(OpCode opcode, byte value)
		{
			this.Append(this.Create(opcode, value));
		}

		// Token: 0x0600125D RID: 4701 RVA: 0x0003A62B File Offset: 0x0003882B
		public void Emit(OpCode opcode, sbyte value)
		{
			this.Append(this.Create(opcode, value));
		}

		// Token: 0x0600125E RID: 4702 RVA: 0x0003A63B File Offset: 0x0003883B
		public void Emit(OpCode opcode, int value)
		{
			this.Append(this.Create(opcode, value));
		}

		// Token: 0x0600125F RID: 4703 RVA: 0x0003A64B File Offset: 0x0003884B
		public void Emit(OpCode opcode, long value)
		{
			this.Append(this.Create(opcode, value));
		}

		// Token: 0x06001260 RID: 4704 RVA: 0x0003A65B File Offset: 0x0003885B
		public void Emit(OpCode opcode, float value)
		{
			this.Append(this.Create(opcode, value));
		}

		// Token: 0x06001261 RID: 4705 RVA: 0x0003A66B File Offset: 0x0003886B
		public void Emit(OpCode opcode, double value)
		{
			this.Append(this.Create(opcode, value));
		}

		// Token: 0x06001262 RID: 4706 RVA: 0x0003A67B File Offset: 0x0003887B
		public void Emit(OpCode opcode, Instruction target)
		{
			this.Append(this.Create(opcode, target));
		}

		// Token: 0x06001263 RID: 4707 RVA: 0x0003A68B File Offset: 0x0003888B
		public void Emit(OpCode opcode, Instruction[] targets)
		{
			this.Append(this.Create(opcode, targets));
		}

		// Token: 0x06001264 RID: 4708 RVA: 0x0003A69B File Offset: 0x0003889B
		public void Emit(OpCode opcode, VariableDefinition variable)
		{
			this.Append(this.Create(opcode, variable));
		}

		// Token: 0x06001265 RID: 4709 RVA: 0x0003A6AB File Offset: 0x000388AB
		public void Emit(OpCode opcode, ParameterDefinition parameter)
		{
			this.Append(this.Create(opcode, parameter));
		}

		// Token: 0x06001266 RID: 4710 RVA: 0x0003A6BC File Offset: 0x000388BC
		public void InsertBefore(Instruction target, Instruction instruction)
		{
			if (target == null)
			{
				throw new ArgumentNullException("target");
			}
			if (instruction == null)
			{
				throw new ArgumentNullException("instruction");
			}
			int num = this.instructions.IndexOf(target);
			if (num == -1)
			{
				throw new ArgumentOutOfRangeException("target");
			}
			this.instructions.Insert(num, instruction);
		}

		// Token: 0x06001267 RID: 4711 RVA: 0x0003A710 File Offset: 0x00038910
		public void InsertAfter(Instruction target, Instruction instruction)
		{
			if (target == null)
			{
				throw new ArgumentNullException("target");
			}
			if (instruction == null)
			{
				throw new ArgumentNullException("instruction");
			}
			int num = this.instructions.IndexOf(target);
			if (num == -1)
			{
				throw new ArgumentOutOfRangeException("target");
			}
			this.instructions.Insert(num + 1, instruction);
		}

		// Token: 0x06001268 RID: 4712 RVA: 0x0003A764 File Offset: 0x00038964
		public void InsertAfter(int index, Instruction instruction)
		{
			if (index < 0 || index >= this.instructions.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (instruction == null)
			{
				throw new ArgumentNullException("instruction");
			}
			this.instructions.Insert(index + 1, instruction);
		}

		// Token: 0x06001269 RID: 4713 RVA: 0x0003A7A0 File Offset: 0x000389A0
		public void Append(Instruction instruction)
		{
			if (instruction == null)
			{
				throw new ArgumentNullException("instruction");
			}
			this.instructions.Add(instruction);
		}

		// Token: 0x0600126A RID: 4714 RVA: 0x0003A7BC File Offset: 0x000389BC
		public void Replace(Instruction target, Instruction instruction)
		{
			if (target == null)
			{
				throw new ArgumentNullException("target");
			}
			if (instruction == null)
			{
				throw new ArgumentNullException("instruction");
			}
			this.InsertAfter(target, instruction);
			this.Remove(target);
		}

		// Token: 0x0600126B RID: 4715 RVA: 0x0003A7E9 File Offset: 0x000389E9
		public void Replace(int index, Instruction instruction)
		{
			if (instruction == null)
			{
				throw new ArgumentNullException("instruction");
			}
			this.InsertAfter(index, instruction);
			this.RemoveAt(index);
		}

		// Token: 0x0600126C RID: 4716 RVA: 0x0003A808 File Offset: 0x00038A08
		public void Remove(Instruction instruction)
		{
			if (instruction == null)
			{
				throw new ArgumentNullException("instruction");
			}
			if (!this.instructions.Remove(instruction))
			{
				throw new ArgumentOutOfRangeException("instruction");
			}
		}

		// Token: 0x0600126D RID: 4717 RVA: 0x0003A831 File Offset: 0x00038A31
		public void RemoveAt(int index)
		{
			if (index < 0 || index >= this.instructions.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			this.instructions.RemoveAt(index);
		}

		// Token: 0x0600126E RID: 4718 RVA: 0x0003A85C File Offset: 0x00038A5C
		public void Clear()
		{
			this.instructions.Clear();
		}

		// Token: 0x04000814 RID: 2068
		private readonly MethodBody body;

		// Token: 0x04000815 RID: 2069
		private readonly Collection<Instruction> instructions;
	}
}
