using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;

namespace HarmonyLib
{
	// Token: 0x0200001E RID: 30
	internal class ILInstruction
	{
		// Token: 0x0600009B RID: 155 RVA: 0x00004D10 File Offset: 0x00002F10
		internal ILInstruction(OpCode opcode, object operand = null)
		{
			this.opcode = opcode;
			this.operand = operand;
			this.argument = operand;
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00004D44 File Offset: 0x00002F44
		internal CodeInstruction GetCodeInstruction()
		{
			CodeInstruction codeInstruction = new CodeInstruction(this.opcode, this.argument);
			if (this.opcode.OperandType == OperandType.InlineNone)
			{
				codeInstruction.operand = null;
			}
			codeInstruction.labels = this.labels;
			codeInstruction.blocks = this.blocks;
			return codeInstruction;
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00004D94 File Offset: 0x00002F94
		internal int GetSize()
		{
			int num = this.opcode.Size;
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
				num += 4;
				break;
			case OperandType.InlineI8:
			case OperandType.InlineR:
				num += 8;
				break;
			case OperandType.InlineSwitch:
				num += (1 + ((Array)this.operand).Length) * 4;
				break;
			case OperandType.InlineVar:
				num += 2;
				break;
			case OperandType.ShortInlineBrTarget:
			case OperandType.ShortInlineI:
			case OperandType.ShortInlineVar:
				num++;
				break;
			}
			return num;
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00004E40 File Offset: 0x00003040
		public override string ToString()
		{
			string text = "";
			ILInstruction.AppendLabel(ref text, this);
			text = text + ": " + this.opcode.Name;
			if (this.operand == null)
			{
				return text;
			}
			text += " ";
			OperandType operandType = this.opcode.OperandType;
			if (operandType <= OperandType.InlineString)
			{
				if (operandType != OperandType.InlineBrTarget)
				{
					if (operandType != OperandType.InlineString)
					{
						goto IL_00EC;
					}
					string text2 = text;
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 1);
					defaultInterpolatedStringHandler.AppendLiteral("\"");
					defaultInterpolatedStringHandler.AppendFormatted<object>(this.operand);
					defaultInterpolatedStringHandler.AppendLiteral("\"");
					return text2 + defaultInterpolatedStringHandler.ToStringAndClear();
				}
			}
			else
			{
				if (operandType == OperandType.InlineSwitch)
				{
					ILInstruction[] array = (ILInstruction[])this.operand;
					for (int i = 0; i < array.Length; i++)
					{
						if (i > 0)
						{
							text += ",";
						}
						ILInstruction.AppendLabel(ref text, array[i]);
					}
					return text;
				}
				if (operandType != OperandType.ShortInlineBrTarget)
				{
					goto IL_00EC;
				}
			}
			ILInstruction.AppendLabel(ref text, this.operand);
			return text;
			IL_00EC:
			string text3 = text;
			object obj = this.operand;
			text = text3 + ((obj != null) ? obj.ToString() : null);
			return text;
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00004F54 File Offset: 0x00003154
		private static void AppendLabel(ref string str, object argument)
		{
			ILInstruction ilinstruction = argument as ILInstruction;
			string text = str;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 1);
			defaultInterpolatedStringHandler.AppendLiteral("IL_");
			defaultInterpolatedStringHandler.AppendFormatted<object>(((ilinstruction != null) ? ilinstruction.offset.ToString("X4") : null) ?? argument);
			str = text + defaultInterpolatedStringHandler.ToStringAndClear();
		}

		// Token: 0x04000050 RID: 80
		internal int offset;

		// Token: 0x04000051 RID: 81
		internal OpCode opcode;

		// Token: 0x04000052 RID: 82
		internal object operand;

		// Token: 0x04000053 RID: 83
		internal object argument;

		// Token: 0x04000054 RID: 84
		internal List<Label> labels = new List<Label>();

		// Token: 0x04000055 RID: 85
		internal List<ExceptionBlock> blocks = new List<ExceptionBlock>();
	}
}
