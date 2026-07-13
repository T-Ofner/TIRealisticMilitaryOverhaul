using System;
using System.Globalization;
using System.Text;

namespace Mono.Cecil.Cil
{
	// Token: 0x020002D2 RID: 722
	internal sealed class Instruction
	{
		// Token: 0x170004C4 RID: 1220
		// (get) Token: 0x0600126F RID: 4719 RVA: 0x0003A869 File Offset: 0x00038A69
		// (set) Token: 0x06001270 RID: 4720 RVA: 0x0003A871 File Offset: 0x00038A71
		public int Offset
		{
			get
			{
				return this.offset;
			}
			set
			{
				this.offset = value;
			}
		}

		// Token: 0x170004C5 RID: 1221
		// (get) Token: 0x06001271 RID: 4721 RVA: 0x0003A87A File Offset: 0x00038A7A
		// (set) Token: 0x06001272 RID: 4722 RVA: 0x0003A882 File Offset: 0x00038A82
		public OpCode OpCode
		{
			get
			{
				return this.opcode;
			}
			set
			{
				this.opcode = value;
			}
		}

		// Token: 0x170004C6 RID: 1222
		// (get) Token: 0x06001273 RID: 4723 RVA: 0x0003A88B File Offset: 0x00038A8B
		// (set) Token: 0x06001274 RID: 4724 RVA: 0x0003A893 File Offset: 0x00038A93
		public object Operand
		{
			get
			{
				return this.operand;
			}
			set
			{
				this.operand = value;
			}
		}

		// Token: 0x170004C7 RID: 1223
		// (get) Token: 0x06001275 RID: 4725 RVA: 0x0003A89C File Offset: 0x00038A9C
		// (set) Token: 0x06001276 RID: 4726 RVA: 0x0003A8A4 File Offset: 0x00038AA4
		public Instruction Previous
		{
			get
			{
				return this.previous;
			}
			set
			{
				this.previous = value;
			}
		}

		// Token: 0x170004C8 RID: 1224
		// (get) Token: 0x06001277 RID: 4727 RVA: 0x0003A8AD File Offset: 0x00038AAD
		// (set) Token: 0x06001278 RID: 4728 RVA: 0x0003A8B5 File Offset: 0x00038AB5
		public Instruction Next
		{
			get
			{
				return this.next;
			}
			set
			{
				this.next = value;
			}
		}

		// Token: 0x06001279 RID: 4729 RVA: 0x0003A8BE File Offset: 0x00038ABE
		internal Instruction(int offset, OpCode opCode)
		{
			this.offset = offset;
			this.opcode = opCode;
		}

		// Token: 0x0600127A RID: 4730 RVA: 0x0003A8D4 File Offset: 0x00038AD4
		internal Instruction(OpCode opcode, object operand)
		{
			this.opcode = opcode;
			this.operand = operand;
		}

		// Token: 0x0600127B RID: 4731 RVA: 0x0003A8EC File Offset: 0x00038AEC
		public int GetSize()
		{
			int size = this.opcode.Size;
			switch (this.opcode.OperandType)
			{
			case OperandType.InlineBrTarget:
			case OperandType.InlineField:
			case OperandType.InlineI:
			case OperandType.InlineMethod:
			case OperandType.InlineSig:
			case OperandType.InlineString:
			case OperandType.InlineTok:
			case OperandType.InlineType:
			case OperandType.ShortInlineR:
				return size + 4;
			case OperandType.InlineI8:
			case OperandType.InlineR:
				return size + 8;
			case OperandType.InlineSwitch:
				return size + (1 + ((Instruction[])this.operand).Length) * 4;
			case OperandType.InlineVar:
			case OperandType.InlineArg:
				return size + 2;
			case OperandType.ShortInlineBrTarget:
			case OperandType.ShortInlineI:
			case OperandType.ShortInlineVar:
			case OperandType.ShortInlineArg:
				return size + 1;
			}
			return size;
		}

		// Token: 0x0600127C RID: 4732 RVA: 0x0003A990 File Offset: 0x00038B90
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			Instruction.AppendLabel(stringBuilder, this);
			stringBuilder.Append(':');
			stringBuilder.Append(' ');
			stringBuilder.Append(this.opcode.Name);
			if (this.operand == null)
			{
				return stringBuilder.ToString();
			}
			stringBuilder.Append(' ');
			OperandType operandType = this.opcode.OperandType;
			if (operandType <= OperandType.InlineString)
			{
				if (operandType != OperandType.InlineBrTarget)
				{
					if (operandType != OperandType.InlineString)
					{
						goto IL_00D4;
					}
					stringBuilder.Append('"');
					stringBuilder.Append(this.operand);
					stringBuilder.Append('"');
					goto IL_00EB;
				}
			}
			else
			{
				if (operandType == OperandType.InlineSwitch)
				{
					Instruction[] array = (Instruction[])this.operand;
					for (int i = 0; i < array.Length; i++)
					{
						if (i > 0)
						{
							stringBuilder.Append(',');
						}
						Instruction.AppendLabel(stringBuilder, array[i]);
					}
					goto IL_00EB;
				}
				if (operandType != OperandType.ShortInlineBrTarget)
				{
					goto IL_00D4;
				}
			}
			Instruction.AppendLabel(stringBuilder, (Instruction)this.operand);
			goto IL_00EB;
			IL_00D4:
			stringBuilder.Append(Convert.ToString(this.operand, CultureInfo.InvariantCulture));
			IL_00EB:
			return stringBuilder.ToString();
		}

		// Token: 0x0600127D RID: 4733 RVA: 0x0003AA8E File Offset: 0x00038C8E
		private static void AppendLabel(StringBuilder builder, Instruction instruction)
		{
			builder.Append("IL_");
			builder.Append(instruction.offset.ToString("x4"));
		}

		// Token: 0x0600127E RID: 4734 RVA: 0x0003AAB3 File Offset: 0x00038CB3
		public static Instruction Create(OpCode opcode)
		{
			if (opcode.OperandType != OperandType.InlineNone)
			{
				throw new ArgumentException("opcode");
			}
			return new Instruction(opcode, null);
		}

		// Token: 0x0600127F RID: 4735 RVA: 0x0003AAD1 File Offset: 0x00038CD1
		public static Instruction Create(OpCode opcode, TypeReference type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			if (opcode.OperandType != OperandType.InlineType && opcode.OperandType != OperandType.InlineTok)
			{
				throw new ArgumentException("opcode");
			}
			return new Instruction(opcode, type);
		}

		// Token: 0x06001280 RID: 4736 RVA: 0x0003AB09 File Offset: 0x00038D09
		public static Instruction Create(OpCode opcode, CallSite site)
		{
			if (site == null)
			{
				throw new ArgumentNullException("site");
			}
			if (opcode.Code != Code.Calli)
			{
				throw new ArgumentException("code");
			}
			return new Instruction(opcode, site);
		}

		// Token: 0x06001281 RID: 4737 RVA: 0x0003AB36 File Offset: 0x00038D36
		public static Instruction Create(OpCode opcode, MethodReference method)
		{
			if (method == null)
			{
				throw new ArgumentNullException("method");
			}
			if (opcode.OperandType != OperandType.InlineMethod && opcode.OperandType != OperandType.InlineTok)
			{
				throw new ArgumentException("opcode");
			}
			return new Instruction(opcode, method);
		}

		// Token: 0x06001282 RID: 4738 RVA: 0x0003AB6D File Offset: 0x00038D6D
		public static Instruction Create(OpCode opcode, FieldReference field)
		{
			if (field == null)
			{
				throw new ArgumentNullException("field");
			}
			if (opcode.OperandType != OperandType.InlineField && opcode.OperandType != OperandType.InlineTok)
			{
				throw new ArgumentException("opcode");
			}
			return new Instruction(opcode, field);
		}

		// Token: 0x06001283 RID: 4739 RVA: 0x0003ABA4 File Offset: 0x00038DA4
		public static Instruction Create(OpCode opcode, string value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (opcode.OperandType != OperandType.InlineString)
			{
				throw new ArgumentException("opcode");
			}
			return new Instruction(opcode, value);
		}

		// Token: 0x06001284 RID: 4740 RVA: 0x0003ABD1 File Offset: 0x00038DD1
		public static Instruction Create(OpCode opcode, sbyte value)
		{
			if (opcode.OperandType != OperandType.ShortInlineI && opcode != OpCodes.Ldc_I4_S)
			{
				throw new ArgumentException("opcode");
			}
			return new Instruction(opcode, value);
		}

		// Token: 0x06001285 RID: 4741 RVA: 0x0003AC02 File Offset: 0x00038E02
		public static Instruction Create(OpCode opcode, byte value)
		{
			if (opcode.OperandType != OperandType.ShortInlineI || opcode == OpCodes.Ldc_I4_S)
			{
				throw new ArgumentException("opcode");
			}
			return new Instruction(opcode, value);
		}

		// Token: 0x06001286 RID: 4742 RVA: 0x0003AC33 File Offset: 0x00038E33
		public static Instruction Create(OpCode opcode, int value)
		{
			if (opcode.OperandType != OperandType.InlineI)
			{
				throw new ArgumentException("opcode");
			}
			return new Instruction(opcode, value);
		}

		// Token: 0x06001287 RID: 4743 RVA: 0x0003AC56 File Offset: 0x00038E56
		public static Instruction Create(OpCode opcode, long value)
		{
			if (opcode.OperandType != OperandType.InlineI8)
			{
				throw new ArgumentException("opcode");
			}
			return new Instruction(opcode, value);
		}

		// Token: 0x06001288 RID: 4744 RVA: 0x0003AC79 File Offset: 0x00038E79
		public static Instruction Create(OpCode opcode, float value)
		{
			if (opcode.OperandType != OperandType.ShortInlineR)
			{
				throw new ArgumentException("opcode");
			}
			return new Instruction(opcode, value);
		}

		// Token: 0x06001289 RID: 4745 RVA: 0x0003AC9D File Offset: 0x00038E9D
		public static Instruction Create(OpCode opcode, double value)
		{
			if (opcode.OperandType != OperandType.InlineR)
			{
				throw new ArgumentException("opcode");
			}
			return new Instruction(opcode, value);
		}

		// Token: 0x0600128A RID: 4746 RVA: 0x0003ACC0 File Offset: 0x00038EC0
		public static Instruction Create(OpCode opcode, Instruction target)
		{
			if (target == null)
			{
				throw new ArgumentNullException("target");
			}
			if (opcode.OperandType != OperandType.InlineBrTarget && opcode.OperandType != OperandType.ShortInlineBrTarget)
			{
				throw new ArgumentException("opcode");
			}
			return new Instruction(opcode, target);
		}

		// Token: 0x0600128B RID: 4747 RVA: 0x0003ACF6 File Offset: 0x00038EF6
		public static Instruction Create(OpCode opcode, Instruction[] targets)
		{
			if (targets == null)
			{
				throw new ArgumentNullException("targets");
			}
			if (opcode.OperandType != OperandType.InlineSwitch)
			{
				throw new ArgumentException("opcode");
			}
			return new Instruction(opcode, targets);
		}

		// Token: 0x0600128C RID: 4748 RVA: 0x0003AD23 File Offset: 0x00038F23
		public static Instruction Create(OpCode opcode, VariableDefinition variable)
		{
			if (variable == null)
			{
				throw new ArgumentNullException("variable");
			}
			if (opcode.OperandType != OperandType.ShortInlineVar && opcode.OperandType != OperandType.InlineVar)
			{
				throw new ArgumentException("opcode");
			}
			return new Instruction(opcode, variable);
		}

		// Token: 0x0600128D RID: 4749 RVA: 0x0003AD5B File Offset: 0x00038F5B
		public static Instruction Create(OpCode opcode, ParameterDefinition parameter)
		{
			if (parameter == null)
			{
				throw new ArgumentNullException("parameter");
			}
			if (opcode.OperandType != OperandType.ShortInlineArg && opcode.OperandType != OperandType.InlineArg)
			{
				throw new ArgumentException("opcode");
			}
			return new Instruction(opcode, parameter);
		}

		// Token: 0x04000816 RID: 2070
		internal int offset;

		// Token: 0x04000817 RID: 2071
		internal OpCode opcode;

		// Token: 0x04000818 RID: 2072
		internal object operand;

		// Token: 0x04000819 RID: 2073
		internal Instruction previous;

		// Token: 0x0400081A RID: 2074
		internal Instruction next;
	}
}
