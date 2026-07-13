using System;
using System.Runtime.CompilerServices;
using Iced.Intel.EncoderInternal;

namespace Iced.Intel
{
	// Token: 0x02000615 RID: 1557
	[NullableContext(1)]
	[Nullable(0)]
	internal struct Instruction : IEquatable<Instruction>
	{
		// Token: 0x0600200E RID: 8206 RVA: 0x00068C58 File Offset: 0x00066E58
		private static void InitializeSignedImmediate(ref Instruction instruction, int operand, long immediate)
		{
			OpKind immediateOpKind = Instruction.GetImmediateOpKind(instruction.Code, operand);
			instruction.SetOpKind(operand, immediateOpKind);
			switch (immediateOpKind)
			{
			case OpKind.Immediate8:
				if (-128L > immediate || immediate > 255L)
				{
					throw new ArgumentOutOfRangeException("immediate");
				}
				instruction.InternalImmediate8 = (uint)((byte)immediate);
				return;
			case OpKind.Immediate8_2nd:
				if (-128L > immediate || immediate > 255L)
				{
					throw new ArgumentOutOfRangeException("immediate");
				}
				instruction.InternalImmediate8_2nd = (uint)((byte)immediate);
				return;
			case OpKind.Immediate16:
				if (-32768L > immediate || immediate > 65535L)
				{
					throw new ArgumentOutOfRangeException("immediate");
				}
				instruction.InternalImmediate16 = (uint)((ushort)immediate);
				return;
			case OpKind.Immediate32:
				if (-2147483648L > immediate || immediate > (long)((ulong)(-1)))
				{
					throw new ArgumentOutOfRangeException("immediate");
				}
				instruction.Immediate32 = (uint)immediate;
				return;
			case OpKind.Immediate64:
				instruction.Immediate64 = (ulong)immediate;
				return;
			case OpKind.Immediate8to16:
				if (-128L > immediate || immediate > 127L)
				{
					throw new ArgumentOutOfRangeException("immediate");
				}
				instruction.InternalImmediate8 = (uint)((byte)immediate);
				return;
			case OpKind.Immediate8to32:
				if (-128L > immediate || immediate > 127L)
				{
					throw new ArgumentOutOfRangeException("immediate");
				}
				instruction.InternalImmediate8 = (uint)((byte)immediate);
				return;
			case OpKind.Immediate8to64:
				if (-128L > immediate || immediate > 127L)
				{
					throw new ArgumentOutOfRangeException("immediate");
				}
				instruction.InternalImmediate8 = (uint)((byte)immediate);
				return;
			case OpKind.Immediate32to64:
				if (-2147483648L > immediate || immediate > 2147483647L)
				{
					throw new ArgumentOutOfRangeException("immediate");
				}
				instruction.Immediate32 = (uint)immediate;
				return;
			default:
				throw new ArgumentOutOfRangeException("instruction");
			}
		}

		// Token: 0x0600200F RID: 8207 RVA: 0x00068DD4 File Offset: 0x00066FD4
		private static void InitializeUnsignedImmediate(ref Instruction instruction, int operand, ulong immediate)
		{
			OpKind immediateOpKind = Instruction.GetImmediateOpKind(instruction.Code, operand);
			instruction.SetOpKind(operand, immediateOpKind);
			switch (immediateOpKind)
			{
			case OpKind.Immediate8:
				if (immediate > 255UL)
				{
					throw new ArgumentOutOfRangeException("immediate");
				}
				instruction.InternalImmediate8 = (uint)((byte)immediate);
				return;
			case OpKind.Immediate8_2nd:
				if (immediate > 255UL)
				{
					throw new ArgumentOutOfRangeException("immediate");
				}
				instruction.InternalImmediate8_2nd = (uint)((byte)immediate);
				return;
			case OpKind.Immediate16:
				if (immediate > 65535UL)
				{
					throw new ArgumentOutOfRangeException("immediate");
				}
				instruction.InternalImmediate16 = (uint)((ushort)immediate);
				return;
			case OpKind.Immediate32:
				if (immediate > (ulong)(-1))
				{
					throw new ArgumentOutOfRangeException("immediate");
				}
				instruction.Immediate32 = (uint)immediate;
				return;
			case OpKind.Immediate64:
				instruction.Immediate64 = immediate;
				return;
			case OpKind.Immediate8to16:
				if (immediate > 127UL && (65408UL > immediate || immediate > 65535UL))
				{
					throw new ArgumentOutOfRangeException("immediate");
				}
				instruction.InternalImmediate8 = (uint)((byte)immediate);
				return;
			case OpKind.Immediate8to32:
				if (immediate > 127UL && ((ulong)(-128) > immediate || immediate > (ulong)(-1)))
				{
					throw new ArgumentOutOfRangeException("immediate");
				}
				instruction.InternalImmediate8 = (uint)((byte)immediate);
				return;
			case OpKind.Immediate8to64:
				if (immediate + 128UL > 255UL)
				{
					throw new ArgumentOutOfRangeException("immediate");
				}
				instruction.InternalImmediate8 = (uint)((byte)immediate);
				return;
			case OpKind.Immediate32to64:
				if (immediate + (ulong)(-2147483648) > (ulong)(-1))
				{
					throw new ArgumentOutOfRangeException("immediate");
				}
				instruction.Immediate32 = (uint)immediate;
				return;
			default:
				throw new ArgumentOutOfRangeException("instruction");
			}
		}

		// Token: 0x06002010 RID: 8208 RVA: 0x00068F40 File Offset: 0x00067140
		private static OpKind GetImmediateOpKind(Code code, int operand)
		{
			OpCodeHandler[] handlers = OpCodeHandlers.Handlers;
			if (code >= (Code)handlers.Length)
			{
				throw new ArgumentOutOfRangeException("code");
			}
			Op[] operands = handlers[(int)code].Operands;
			if (operand >= operands.Length)
			{
				string text = "operand";
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(32, 2);
				defaultInterpolatedStringHandler.AppendFormatted<Code>(code);
				defaultInterpolatedStringHandler.AppendLiteral(" doesn't have at least ");
				defaultInterpolatedStringHandler.AppendFormatted<int>(operand + 1);
				defaultInterpolatedStringHandler.AppendLiteral(" operands");
				throw new ArgumentOutOfRangeException(text, defaultInterpolatedStringHandler.ToStringAndClear());
			}
			OpKind opKind = operands[operand].GetImmediateOpKind();
			if (opKind == OpKind.Immediate8 && operand > 0 && operand + 1 == operands.Length)
			{
				OpKind immediateOpKind = operands[operand - 1].GetImmediateOpKind();
				if (immediateOpKind == OpKind.Immediate8 || immediateOpKind == OpKind.Immediate16)
				{
					opKind = OpKind.Immediate8_2nd;
				}
			}
			if (opKind == (OpKind)(-1))
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(32, 2);
				defaultInterpolatedStringHandler.AppendFormatted<Code>(code);
				defaultInterpolatedStringHandler.AppendLiteral("'s op");
				defaultInterpolatedStringHandler.AppendFormatted<int>(operand);
				defaultInterpolatedStringHandler.AppendLiteral(" isn't an immediate operand");
				throw new ArgumentException(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			return opKind;
		}

		// Token: 0x06002011 RID: 8209 RVA: 0x0006902C File Offset: 0x0006722C
		private static OpKind GetNearBranchOpKind(Code code, int operand)
		{
			OpCodeHandler[] handlers = OpCodeHandlers.Handlers;
			if (code >= (Code)handlers.Length)
			{
				throw new ArgumentOutOfRangeException("code");
			}
			Op[] operands = handlers[(int)code].Operands;
			if (operand >= operands.Length)
			{
				string text = "operand";
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(32, 2);
				defaultInterpolatedStringHandler.AppendFormatted<Code>(code);
				defaultInterpolatedStringHandler.AppendLiteral(" doesn't have at least ");
				defaultInterpolatedStringHandler.AppendFormatted<int>(operand + 1);
				defaultInterpolatedStringHandler.AppendLiteral(" operands");
				throw new ArgumentOutOfRangeException(text, defaultInterpolatedStringHandler.ToStringAndClear());
			}
			OpKind nearBranchOpKind = operands[operand].GetNearBranchOpKind();
			if (nearBranchOpKind == (OpKind)(-1))
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(33, 2);
				defaultInterpolatedStringHandler.AppendFormatted<Code>(code);
				defaultInterpolatedStringHandler.AppendLiteral("'s op");
				defaultInterpolatedStringHandler.AppendFormatted<int>(operand);
				defaultInterpolatedStringHandler.AppendLiteral(" isn't a near branch operand");
				throw new ArgumentException(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			return nearBranchOpKind;
		}

		// Token: 0x06002012 RID: 8210 RVA: 0x000690F0 File Offset: 0x000672F0
		private static OpKind GetFarBranchOpKind(Code code, int operand)
		{
			OpCodeHandler[] handlers = OpCodeHandlers.Handlers;
			if (code >= (Code)handlers.Length)
			{
				throw new ArgumentOutOfRangeException("code");
			}
			Op[] operands = handlers[(int)code].Operands;
			if (operand >= operands.Length)
			{
				string text = "operand";
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(32, 2);
				defaultInterpolatedStringHandler.AppendFormatted<Code>(code);
				defaultInterpolatedStringHandler.AppendLiteral(" doesn't have at least ");
				defaultInterpolatedStringHandler.AppendFormatted<int>(operand + 1);
				defaultInterpolatedStringHandler.AppendLiteral(" operands");
				throw new ArgumentOutOfRangeException(text, defaultInterpolatedStringHandler.ToStringAndClear());
			}
			OpKind farBranchOpKind = operands[operand].GetFarBranchOpKind();
			if (farBranchOpKind == (OpKind)(-1))
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(32, 2);
				defaultInterpolatedStringHandler.AppendFormatted<Code>(code);
				defaultInterpolatedStringHandler.AppendLiteral("'s op");
				defaultInterpolatedStringHandler.AppendFormatted<int>(operand);
				defaultInterpolatedStringHandler.AppendLiteral(" isn't a far branch operand");
				throw new ArgumentException(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			return farBranchOpKind;
		}

		// Token: 0x06002013 RID: 8211 RVA: 0x000691B4 File Offset: 0x000673B4
		private static Instruction CreateString_Reg_SegRSI(Code code, int addressSize, Register register, Register segmentPrefix, RepPrefixKind repPrefix)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = code;
			if (repPrefix == RepPrefixKind.Repe)
			{
				instruction.InternalSetHasRepePrefix();
			}
			else if (repPrefix == RepPrefixKind.Repne)
			{
				instruction.InternalSetHasRepnePrefix();
			}
			instruction.Op0Register = register;
			if (addressSize == 64)
			{
				instruction.Op1Kind = OpKind.MemorySegRSI;
			}
			else if (addressSize == 32)
			{
				instruction.Op1Kind = OpKind.MemorySegESI;
			}
			else
			{
				if (addressSize != 16)
				{
					throw new ArgumentOutOfRangeException("addressSize");
				}
				instruction.Op1Kind = OpKind.MemorySegSI;
			}
			instruction.SegmentPrefix = segmentPrefix;
			return instruction;
		}

		// Token: 0x06002014 RID: 8212 RVA: 0x00069238 File Offset: 0x00067438
		private static Instruction CreateString_Reg_ESRDI(Code code, int addressSize, Register register, RepPrefixKind repPrefix)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = code;
			if (repPrefix == RepPrefixKind.Repe)
			{
				instruction.InternalSetHasRepePrefix();
			}
			else if (repPrefix == RepPrefixKind.Repne)
			{
				instruction.InternalSetHasRepnePrefix();
			}
			instruction.Op0Register = register;
			if (addressSize == 64)
			{
				instruction.Op1Kind = OpKind.MemoryESRDI;
			}
			else if (addressSize == 32)
			{
				instruction.Op1Kind = OpKind.MemoryESEDI;
			}
			else
			{
				if (addressSize != 16)
				{
					throw new ArgumentOutOfRangeException("addressSize");
				}
				instruction.Op1Kind = OpKind.MemoryESDI;
			}
			return instruction;
		}

		// Token: 0x06002015 RID: 8213 RVA: 0x000692B4 File Offset: 0x000674B4
		private static Instruction CreateString_ESRDI_Reg(Code code, int addressSize, Register register, RepPrefixKind repPrefix)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = code;
			if (repPrefix == RepPrefixKind.Repe)
			{
				instruction.InternalSetHasRepePrefix();
			}
			else if (repPrefix == RepPrefixKind.Repne)
			{
				instruction.InternalSetHasRepnePrefix();
			}
			if (addressSize == 64)
			{
				instruction.Op0Kind = OpKind.MemoryESRDI;
			}
			else if (addressSize == 32)
			{
				instruction.Op0Kind = OpKind.MemoryESEDI;
			}
			else
			{
				if (addressSize != 16)
				{
					throw new ArgumentOutOfRangeException("addressSize");
				}
				instruction.Op0Kind = OpKind.MemoryESDI;
			}
			instruction.Op1Register = register;
			return instruction;
		}

		// Token: 0x06002016 RID: 8214 RVA: 0x00069330 File Offset: 0x00067530
		private static Instruction CreateString_SegRSI_ESRDI(Code code, int addressSize, Register segmentPrefix, RepPrefixKind repPrefix)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = code;
			if (repPrefix == RepPrefixKind.Repe)
			{
				instruction.InternalSetHasRepePrefix();
			}
			else if (repPrefix == RepPrefixKind.Repne)
			{
				instruction.InternalSetHasRepnePrefix();
			}
			if (addressSize == 64)
			{
				instruction.Op0Kind = OpKind.MemorySegRSI;
				instruction.Op1Kind = OpKind.MemoryESRDI;
			}
			else if (addressSize == 32)
			{
				instruction.Op0Kind = OpKind.MemorySegESI;
				instruction.Op1Kind = OpKind.MemoryESEDI;
			}
			else
			{
				if (addressSize != 16)
				{
					throw new ArgumentOutOfRangeException("addressSize");
				}
				instruction.Op0Kind = OpKind.MemorySegSI;
				instruction.Op1Kind = OpKind.MemoryESDI;
			}
			instruction.SegmentPrefix = segmentPrefix;
			return instruction;
		}

		// Token: 0x06002017 RID: 8215 RVA: 0x000693C4 File Offset: 0x000675C4
		private static Instruction CreateString_ESRDI_SegRSI(Code code, int addressSize, Register segmentPrefix, RepPrefixKind repPrefix)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = code;
			if (repPrefix == RepPrefixKind.Repe)
			{
				instruction.InternalSetHasRepePrefix();
			}
			else if (repPrefix == RepPrefixKind.Repne)
			{
				instruction.InternalSetHasRepnePrefix();
			}
			if (addressSize == 64)
			{
				instruction.Op0Kind = OpKind.MemoryESRDI;
				instruction.Op1Kind = OpKind.MemorySegRSI;
			}
			else if (addressSize == 32)
			{
				instruction.Op0Kind = OpKind.MemoryESEDI;
				instruction.Op1Kind = OpKind.MemorySegESI;
			}
			else
			{
				if (addressSize != 16)
				{
					throw new ArgumentOutOfRangeException("addressSize");
				}
				instruction.Op0Kind = OpKind.MemoryESDI;
				instruction.Op1Kind = OpKind.MemorySegSI;
			}
			instruction.SegmentPrefix = segmentPrefix;
			return instruction;
		}

		// Token: 0x06002018 RID: 8216 RVA: 0x00069458 File Offset: 0x00067658
		private static Instruction CreateMaskmov(Code code, int addressSize, Register register1, Register register2, Register segmentPrefix)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = code;
			if (addressSize == 64)
			{
				instruction.Op0Kind = OpKind.MemorySegRDI;
			}
			else if (addressSize == 32)
			{
				instruction.Op0Kind = OpKind.MemorySegEDI;
			}
			else
			{
				if (addressSize != 16)
				{
					throw new ArgumentOutOfRangeException("addressSize");
				}
				instruction.Op0Kind = OpKind.MemorySegDI;
			}
			instruction.Op1Register = register1;
			instruction.Op2Register = register2;
			instruction.SegmentPrefix = segmentPrefix;
			return instruction;
		}

		// Token: 0x06002019 RID: 8217 RVA: 0x000694CC File Offset: 0x000676CC
		private static void InitMemoryOperand(ref Instruction instruction, in MemoryOperand memory)
		{
			instruction.InternalMemoryBase = memory.Base;
			instruction.InternalMemoryIndex = memory.Index;
			instruction.MemoryIndexScale = memory.Scale;
			instruction.MemoryDisplSize = memory.DisplSize;
			instruction.MemoryDisplacement64 = (ulong)memory.Displacement;
			instruction.IsBroadcast = memory.IsBroadcast;
			instruction.SegmentPrefix = memory.SegmentPrefix;
		}

		// Token: 0x0600201A RID: 8218 RVA: 0x00069530 File Offset: 0x00067730
		public static Instruction Create(Code code)
		{
			return new Instruction
			{
				Code = code
			};
		}

		// Token: 0x0600201B RID: 8219 RVA: 0x00069550 File Offset: 0x00067750
		public static Instruction Create(Code code, Register register)
		{
			return new Instruction
			{
				Code = code,
				Op0Register = register
			};
		}

		// Token: 0x0600201C RID: 8220 RVA: 0x00069578 File Offset: 0x00067778
		public static Instruction Create(Code code, int immediate)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = code;
			Instruction.InitializeSignedImmediate(ref instruction, 0, (long)immediate);
			return instruction;
		}

		// Token: 0x0600201D RID: 8221 RVA: 0x000695A0 File Offset: 0x000677A0
		public static Instruction Create(Code code, uint immediate)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = code;
			Instruction.InitializeUnsignedImmediate(ref instruction, 0, (ulong)immediate);
			return instruction;
		}

		// Token: 0x0600201E RID: 8222 RVA: 0x000695C8 File Offset: 0x000677C8
		public static Instruction Create(Code code, in MemoryOperand memory)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = code;
			instruction.Op0Kind = OpKind.Memory;
			Instruction.InitMemoryOperand(ref instruction, in memory);
			return instruction;
		}

		// Token: 0x0600201F RID: 8223 RVA: 0x000695F8 File Offset: 0x000677F8
		public static Instruction Create(Code code, Register register1, Register register2)
		{
			return new Instruction
			{
				Code = code,
				Op0Register = register1,
				Op1Register = register2
			};
		}

		// Token: 0x06002020 RID: 8224 RVA: 0x00069628 File Offset: 0x00067828
		public static Instruction Create(Code code, Register register, int immediate)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = code;
			instruction.Op0Register = register;
			Instruction.InitializeSignedImmediate(ref instruction, 1, (long)immediate);
			return instruction;
		}

		// Token: 0x06002021 RID: 8225 RVA: 0x00069658 File Offset: 0x00067858
		public static Instruction Create(Code code, Register register, uint immediate)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = code;
			instruction.Op0Register = register;
			Instruction.InitializeUnsignedImmediate(ref instruction, 1, (ulong)immediate);
			return instruction;
		}

		// Token: 0x06002022 RID: 8226 RVA: 0x00069688 File Offset: 0x00067888
		public static Instruction Create(Code code, Register register, long immediate)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = code;
			instruction.Op0Register = register;
			Instruction.InitializeSignedImmediate(ref instruction, 1, immediate);
			return instruction;
		}

		// Token: 0x06002023 RID: 8227 RVA: 0x000696B8 File Offset: 0x000678B8
		public static Instruction Create(Code code, Register register, ulong immediate)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = code;
			instruction.Op0Register = register;
			Instruction.InitializeUnsignedImmediate(ref instruction, 1, immediate);
			return instruction;
		}

		// Token: 0x06002024 RID: 8228 RVA: 0x000696E8 File Offset: 0x000678E8
		public static Instruction Create(Code code, Register register, in MemoryOperand memory)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = code;
			instruction.Op0Register = register;
			instruction.Op1Kind = OpKind.Memory;
			Instruction.InitMemoryOperand(ref instruction, in memory);
			return instruction;
		}

		// Token: 0x06002025 RID: 8229 RVA: 0x00069720 File Offset: 0x00067920
		public static Instruction Create(Code code, int immediate, Register register)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = code;
			Instruction.InitializeSignedImmediate(ref instruction, 0, (long)immediate);
			instruction.Op1Register = register;
			return instruction;
		}

		// Token: 0x06002026 RID: 8230 RVA: 0x00069750 File Offset: 0x00067950
		public static Instruction Create(Code code, uint immediate, Register register)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = code;
			Instruction.InitializeUnsignedImmediate(ref instruction, 0, (ulong)immediate);
			instruction.Op1Register = register;
			return instruction;
		}

		// Token: 0x06002027 RID: 8231 RVA: 0x00069780 File Offset: 0x00067980
		public static Instruction Create(Code code, int immediate1, int immediate2)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = code;
			Instruction.InitializeSignedImmediate(ref instruction, 0, (long)immediate1);
			Instruction.InitializeSignedImmediate(ref instruction, 1, (long)immediate2);
			return instruction;
		}

		// Token: 0x06002028 RID: 8232 RVA: 0x000697B4 File Offset: 0x000679B4
		public static Instruction Create(Code code, uint immediate1, uint immediate2)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = code;
			Instruction.InitializeUnsignedImmediate(ref instruction, 0, (ulong)immediate1);
			Instruction.InitializeUnsignedImmediate(ref instruction, 1, (ulong)immediate2);
			return instruction;
		}

		// Token: 0x06002029 RID: 8233 RVA: 0x000697E8 File Offset: 0x000679E8
		public static Instruction Create(Code code, in MemoryOperand memory, Register register)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = code;
			instruction.Op0Kind = OpKind.Memory;
			Instruction.InitMemoryOperand(ref instruction, in memory);
			instruction.Op1Register = register;
			return instruction;
		}

		// Token: 0x0600202A RID: 8234 RVA: 0x00069820 File Offset: 0x00067A20
		public static Instruction Create(Code code, in MemoryOperand memory, int immediate)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = code;
			instruction.Op0Kind = OpKind.Memory;
			Instruction.InitMemoryOperand(ref instruction, in memory);
			Instruction.InitializeSignedImmediate(ref instruction, 1, (long)immediate);
			return instruction;
		}

		// Token: 0x0600202B RID: 8235 RVA: 0x0006985C File Offset: 0x00067A5C
		public static Instruction Create(Code code, in MemoryOperand memory, uint immediate)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = code;
			instruction.Op0Kind = OpKind.Memory;
			Instruction.InitMemoryOperand(ref instruction, in memory);
			Instruction.InitializeUnsignedImmediate(ref instruction, 1, (ulong)immediate);
			return instruction;
		}

		// Token: 0x0600202C RID: 8236 RVA: 0x00069898 File Offset: 0x00067A98
		public static Instruction Create(Code code, Register register1, Register register2, Register register3)
		{
			return new Instruction
			{
				Code = code,
				Op0Register = register1,
				Op1Register = register2,
				Op2Register = register3
			};
		}

		// Token: 0x0600202D RID: 8237 RVA: 0x000698D0 File Offset: 0x00067AD0
		public static Instruction Create(Code code, Register register1, Register register2, int immediate)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = code;
			instruction.Op0Register = register1;
			instruction.Op1Register = register2;
			Instruction.InitializeSignedImmediate(ref instruction, 2, (long)immediate);
			return instruction;
		}

		// Token: 0x0600202E RID: 8238 RVA: 0x00069908 File Offset: 0x00067B08
		public static Instruction Create(Code code, Register register1, Register register2, uint immediate)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = code;
			instruction.Op0Register = register1;
			instruction.Op1Register = register2;
			Instruction.InitializeUnsignedImmediate(ref instruction, 2, (ulong)immediate);
			return instruction;
		}

		// Token: 0x0600202F RID: 8239 RVA: 0x00069940 File Offset: 0x00067B40
		public static Instruction Create(Code code, Register register1, Register register2, in MemoryOperand memory)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = code;
			instruction.Op0Register = register1;
			instruction.Op1Register = register2;
			instruction.Op2Kind = OpKind.Memory;
			Instruction.InitMemoryOperand(ref instruction, in memory);
			return instruction;
		}

		// Token: 0x06002030 RID: 8240 RVA: 0x00069980 File Offset: 0x00067B80
		public static Instruction Create(Code code, Register register, int immediate1, int immediate2)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = code;
			instruction.Op0Register = register;
			Instruction.InitializeSignedImmediate(ref instruction, 1, (long)immediate1);
			Instruction.InitializeSignedImmediate(ref instruction, 2, (long)immediate2);
			return instruction;
		}

		// Token: 0x06002031 RID: 8241 RVA: 0x000699BC File Offset: 0x00067BBC
		public static Instruction Create(Code code, Register register, uint immediate1, uint immediate2)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = code;
			instruction.Op0Register = register;
			Instruction.InitializeUnsignedImmediate(ref instruction, 1, (ulong)immediate1);
			Instruction.InitializeUnsignedImmediate(ref instruction, 2, (ulong)immediate2);
			return instruction;
		}

		// Token: 0x06002032 RID: 8242 RVA: 0x000699F8 File Offset: 0x00067BF8
		public static Instruction Create(Code code, Register register1, in MemoryOperand memory, Register register2)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = code;
			instruction.Op0Register = register1;
			instruction.Op1Kind = OpKind.Memory;
			Instruction.InitMemoryOperand(ref instruction, in memory);
			instruction.Op2Register = register2;
			return instruction;
		}

		// Token: 0x06002033 RID: 8243 RVA: 0x00069A38 File Offset: 0x00067C38
		public static Instruction Create(Code code, Register register, in MemoryOperand memory, int immediate)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = code;
			instruction.Op0Register = register;
			instruction.Op1Kind = OpKind.Memory;
			Instruction.InitMemoryOperand(ref instruction, in memory);
			Instruction.InitializeSignedImmediate(ref instruction, 2, (long)immediate);
			return instruction;
		}

		// Token: 0x06002034 RID: 8244 RVA: 0x00069A7C File Offset: 0x00067C7C
		public static Instruction Create(Code code, Register register, in MemoryOperand memory, uint immediate)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = code;
			instruction.Op0Register = register;
			instruction.Op1Kind = OpKind.Memory;
			Instruction.InitMemoryOperand(ref instruction, in memory);
			Instruction.InitializeUnsignedImmediate(ref instruction, 2, (ulong)immediate);
			return instruction;
		}

		// Token: 0x06002035 RID: 8245 RVA: 0x00069AC0 File Offset: 0x00067CC0
		public static Instruction Create(Code code, in MemoryOperand memory, Register register1, Register register2)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = code;
			instruction.Op0Kind = OpKind.Memory;
			Instruction.InitMemoryOperand(ref instruction, in memory);
			instruction.Op1Register = register1;
			instruction.Op2Register = register2;
			return instruction;
		}

		// Token: 0x06002036 RID: 8246 RVA: 0x00069B00 File Offset: 0x00067D00
		public static Instruction Create(Code code, in MemoryOperand memory, Register register, int immediate)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = code;
			instruction.Op0Kind = OpKind.Memory;
			Instruction.InitMemoryOperand(ref instruction, in memory);
			instruction.Op1Register = register;
			Instruction.InitializeSignedImmediate(ref instruction, 2, (long)immediate);
			return instruction;
		}

		// Token: 0x06002037 RID: 8247 RVA: 0x00069B44 File Offset: 0x00067D44
		public static Instruction Create(Code code, in MemoryOperand memory, Register register, uint immediate)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = code;
			instruction.Op0Kind = OpKind.Memory;
			Instruction.InitMemoryOperand(ref instruction, in memory);
			instruction.Op1Register = register;
			Instruction.InitializeUnsignedImmediate(ref instruction, 2, (ulong)immediate);
			return instruction;
		}

		// Token: 0x06002038 RID: 8248 RVA: 0x00069B88 File Offset: 0x00067D88
		public static Instruction Create(Code code, Register register1, Register register2, Register register3, Register register4)
		{
			return new Instruction
			{
				Code = code,
				Op0Register = register1,
				Op1Register = register2,
				Op2Register = register3,
				Op3Register = register4
			};
		}

		// Token: 0x06002039 RID: 8249 RVA: 0x00069BC8 File Offset: 0x00067DC8
		public static Instruction Create(Code code, Register register1, Register register2, Register register3, int immediate)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = code;
			instruction.Op0Register = register1;
			instruction.Op1Register = register2;
			instruction.Op2Register = register3;
			Instruction.InitializeSignedImmediate(ref instruction, 3, (long)immediate);
			return instruction;
		}

		// Token: 0x0600203A RID: 8250 RVA: 0x00069C0C File Offset: 0x00067E0C
		public static Instruction Create(Code code, Register register1, Register register2, Register register3, uint immediate)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = code;
			instruction.Op0Register = register1;
			instruction.Op1Register = register2;
			instruction.Op2Register = register3;
			Instruction.InitializeUnsignedImmediate(ref instruction, 3, (ulong)immediate);
			return instruction;
		}

		// Token: 0x0600203B RID: 8251 RVA: 0x00069C50 File Offset: 0x00067E50
		public static Instruction Create(Code code, Register register1, Register register2, Register register3, in MemoryOperand memory)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = code;
			instruction.Op0Register = register1;
			instruction.Op1Register = register2;
			instruction.Op2Register = register3;
			instruction.Op3Kind = OpKind.Memory;
			Instruction.InitMemoryOperand(ref instruction, in memory);
			return instruction;
		}

		// Token: 0x0600203C RID: 8252 RVA: 0x00069C98 File Offset: 0x00067E98
		public static Instruction Create(Code code, Register register1, Register register2, int immediate1, int immediate2)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = code;
			instruction.Op0Register = register1;
			instruction.Op1Register = register2;
			Instruction.InitializeSignedImmediate(ref instruction, 2, (long)immediate1);
			Instruction.InitializeSignedImmediate(ref instruction, 3, (long)immediate2);
			return instruction;
		}

		// Token: 0x0600203D RID: 8253 RVA: 0x00069CDC File Offset: 0x00067EDC
		public static Instruction Create(Code code, Register register1, Register register2, uint immediate1, uint immediate2)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = code;
			instruction.Op0Register = register1;
			instruction.Op1Register = register2;
			Instruction.InitializeUnsignedImmediate(ref instruction, 2, (ulong)immediate1);
			Instruction.InitializeUnsignedImmediate(ref instruction, 3, (ulong)immediate2);
			return instruction;
		}

		// Token: 0x0600203E RID: 8254 RVA: 0x00069D20 File Offset: 0x00067F20
		public static Instruction Create(Code code, Register register1, Register register2, in MemoryOperand memory, Register register3)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = code;
			instruction.Op0Register = register1;
			instruction.Op1Register = register2;
			instruction.Op2Kind = OpKind.Memory;
			Instruction.InitMemoryOperand(ref instruction, in memory);
			instruction.Op3Register = register3;
			return instruction;
		}

		// Token: 0x0600203F RID: 8255 RVA: 0x00069D68 File Offset: 0x00067F68
		public static Instruction Create(Code code, Register register1, Register register2, in MemoryOperand memory, int immediate)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = code;
			instruction.Op0Register = register1;
			instruction.Op1Register = register2;
			instruction.Op2Kind = OpKind.Memory;
			Instruction.InitMemoryOperand(ref instruction, in memory);
			Instruction.InitializeSignedImmediate(ref instruction, 3, (long)immediate);
			return instruction;
		}

		// Token: 0x06002040 RID: 8256 RVA: 0x00069DB4 File Offset: 0x00067FB4
		public static Instruction Create(Code code, Register register1, Register register2, in MemoryOperand memory, uint immediate)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = code;
			instruction.Op0Register = register1;
			instruction.Op1Register = register2;
			instruction.Op2Kind = OpKind.Memory;
			Instruction.InitMemoryOperand(ref instruction, in memory);
			Instruction.InitializeUnsignedImmediate(ref instruction, 3, (ulong)immediate);
			return instruction;
		}

		// Token: 0x06002041 RID: 8257 RVA: 0x00069E00 File Offset: 0x00068000
		public static Instruction Create(Code code, Register register1, Register register2, Register register3, Register register4, int immediate)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = code;
			instruction.Op0Register = register1;
			instruction.Op1Register = register2;
			instruction.Op2Register = register3;
			instruction.Op3Register = register4;
			Instruction.InitializeSignedImmediate(ref instruction, 4, (long)immediate);
			return instruction;
		}

		// Token: 0x06002042 RID: 8258 RVA: 0x00069E4C File Offset: 0x0006804C
		public static Instruction Create(Code code, Register register1, Register register2, Register register3, Register register4, uint immediate)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = code;
			instruction.Op0Register = register1;
			instruction.Op1Register = register2;
			instruction.Op2Register = register3;
			instruction.Op3Register = register4;
			Instruction.InitializeUnsignedImmediate(ref instruction, 4, (ulong)immediate);
			return instruction;
		}

		// Token: 0x06002043 RID: 8259 RVA: 0x00069E98 File Offset: 0x00068098
		public static Instruction Create(Code code, Register register1, Register register2, Register register3, in MemoryOperand memory, int immediate)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = code;
			instruction.Op0Register = register1;
			instruction.Op1Register = register2;
			instruction.Op2Register = register3;
			instruction.Op3Kind = OpKind.Memory;
			Instruction.InitMemoryOperand(ref instruction, in memory);
			Instruction.InitializeSignedImmediate(ref instruction, 4, (long)immediate);
			return instruction;
		}

		// Token: 0x06002044 RID: 8260 RVA: 0x00069EEC File Offset: 0x000680EC
		public static Instruction Create(Code code, Register register1, Register register2, Register register3, in MemoryOperand memory, uint immediate)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = code;
			instruction.Op0Register = register1;
			instruction.Op1Register = register2;
			instruction.Op2Register = register3;
			instruction.Op3Kind = OpKind.Memory;
			Instruction.InitMemoryOperand(ref instruction, in memory);
			Instruction.InitializeUnsignedImmediate(ref instruction, 4, (ulong)immediate);
			return instruction;
		}

		// Token: 0x06002045 RID: 8261 RVA: 0x00069F40 File Offset: 0x00068140
		public static Instruction Create(Code code, Register register1, Register register2, in MemoryOperand memory, Register register3, int immediate)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = code;
			instruction.Op0Register = register1;
			instruction.Op1Register = register2;
			instruction.Op2Kind = OpKind.Memory;
			Instruction.InitMemoryOperand(ref instruction, in memory);
			instruction.Op3Register = register3;
			Instruction.InitializeSignedImmediate(ref instruction, 4, (long)immediate);
			return instruction;
		}

		// Token: 0x06002046 RID: 8262 RVA: 0x00069F94 File Offset: 0x00068194
		public static Instruction Create(Code code, Register register1, Register register2, in MemoryOperand memory, Register register3, uint immediate)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = code;
			instruction.Op0Register = register1;
			instruction.Op1Register = register2;
			instruction.Op2Kind = OpKind.Memory;
			Instruction.InitMemoryOperand(ref instruction, in memory);
			instruction.Op3Register = register3;
			Instruction.InitializeUnsignedImmediate(ref instruction, 4, (ulong)immediate);
			return instruction;
		}

		// Token: 0x06002047 RID: 8263 RVA: 0x00069FE8 File Offset: 0x000681E8
		public static Instruction CreateBranch(Code code, ulong target)
		{
			return new Instruction
			{
				Code = code,
				Op0Kind = Instruction.GetNearBranchOpKind(code, 0),
				NearBranch64 = target
			};
		}

		// Token: 0x06002048 RID: 8264 RVA: 0x0006A01C File Offset: 0x0006821C
		public static Instruction CreateBranch(Code code, ushort selector, uint offset)
		{
			return new Instruction
			{
				Code = code,
				Op0Kind = Instruction.GetFarBranchOpKind(code, 0),
				FarBranchSelector = selector,
				FarBranch32 = offset
			};
		}

		// Token: 0x06002049 RID: 8265 RVA: 0x0006A058 File Offset: 0x00068258
		public static Instruction CreateXbegin(int bitness, ulong target)
		{
			Instruction instruction = default(Instruction);
			if (bitness != 16)
			{
				if (bitness != 32)
				{
					if (bitness != 64)
					{
						throw new ArgumentOutOfRangeException("bitness");
					}
					instruction.Code = Code.Xbegin_rel32;
					instruction.Op0Kind = OpKind.NearBranch64;
					instruction.NearBranch64 = target;
				}
				else
				{
					instruction.Code = Code.Xbegin_rel32;
					instruction.Op0Kind = OpKind.NearBranch32;
					instruction.NearBranch32 = (uint)target;
				}
			}
			else
			{
				instruction.Code = Code.Xbegin_rel16;
				instruction.Op0Kind = OpKind.NearBranch32;
				instruction.NearBranch32 = (uint)target;
			}
			return instruction;
		}

		// Token: 0x0600204A RID: 8266 RVA: 0x0006A0E6 File Offset: 0x000682E6
		public static Instruction CreateOutsb(int addressSize, Register segmentPrefix = Register.None, RepPrefixKind repPrefix = RepPrefixKind.None)
		{
			return Instruction.CreateString_Reg_SegRSI(Code.Outsb_DX_m8, addressSize, Register.DX, segmentPrefix, repPrefix);
		}

		// Token: 0x0600204B RID: 8267 RVA: 0x0006A0F7 File Offset: 0x000682F7
		public static Instruction CreateRepOutsb(int addressSize)
		{
			return Instruction.CreateString_Reg_SegRSI(Code.Outsb_DX_m8, addressSize, Register.DX, Register.None, RepPrefixKind.Repe);
		}

		// Token: 0x0600204C RID: 8268 RVA: 0x0006A108 File Offset: 0x00068308
		public static Instruction CreateOutsw(int addressSize, Register segmentPrefix = Register.None, RepPrefixKind repPrefix = RepPrefixKind.None)
		{
			return Instruction.CreateString_Reg_SegRSI(Code.Outsw_DX_m16, addressSize, Register.DX, segmentPrefix, repPrefix);
		}

		// Token: 0x0600204D RID: 8269 RVA: 0x0006A119 File Offset: 0x00068319
		public static Instruction CreateRepOutsw(int addressSize)
		{
			return Instruction.CreateString_Reg_SegRSI(Code.Outsw_DX_m16, addressSize, Register.DX, Register.None, RepPrefixKind.Repe);
		}

		// Token: 0x0600204E RID: 8270 RVA: 0x0006A12A File Offset: 0x0006832A
		public static Instruction CreateOutsd(int addressSize, Register segmentPrefix = Register.None, RepPrefixKind repPrefix = RepPrefixKind.None)
		{
			return Instruction.CreateString_Reg_SegRSI(Code.Outsd_DX_m32, addressSize, Register.DX, segmentPrefix, repPrefix);
		}

		// Token: 0x0600204F RID: 8271 RVA: 0x0006A13B File Offset: 0x0006833B
		public static Instruction CreateRepOutsd(int addressSize)
		{
			return Instruction.CreateString_Reg_SegRSI(Code.Outsd_DX_m32, addressSize, Register.DX, Register.None, RepPrefixKind.Repe);
		}

		// Token: 0x06002050 RID: 8272 RVA: 0x0006A14C File Offset: 0x0006834C
		public static Instruction CreateLodsb(int addressSize, Register segmentPrefix = Register.None, RepPrefixKind repPrefix = RepPrefixKind.None)
		{
			return Instruction.CreateString_Reg_SegRSI(Code.Lodsb_AL_m8, addressSize, Register.AL, segmentPrefix, repPrefix);
		}

		// Token: 0x06002051 RID: 8273 RVA: 0x0006A15C File Offset: 0x0006835C
		public static Instruction CreateRepLodsb(int addressSize)
		{
			return Instruction.CreateString_Reg_SegRSI(Code.Lodsb_AL_m8, addressSize, Register.AL, Register.None, RepPrefixKind.Repe);
		}

		// Token: 0x06002052 RID: 8274 RVA: 0x0006A16C File Offset: 0x0006836C
		public static Instruction CreateLodsw(int addressSize, Register segmentPrefix = Register.None, RepPrefixKind repPrefix = RepPrefixKind.None)
		{
			return Instruction.CreateString_Reg_SegRSI(Code.Lodsw_AX_m16, addressSize, Register.AX, segmentPrefix, repPrefix);
		}

		// Token: 0x06002053 RID: 8275 RVA: 0x0006A17D File Offset: 0x0006837D
		public static Instruction CreateRepLodsw(int addressSize)
		{
			return Instruction.CreateString_Reg_SegRSI(Code.Lodsw_AX_m16, addressSize, Register.AX, Register.None, RepPrefixKind.Repe);
		}

		// Token: 0x06002054 RID: 8276 RVA: 0x0006A18E File Offset: 0x0006838E
		public static Instruction CreateLodsd(int addressSize, Register segmentPrefix = Register.None, RepPrefixKind repPrefix = RepPrefixKind.None)
		{
			return Instruction.CreateString_Reg_SegRSI(Code.Lodsd_EAX_m32, addressSize, Register.EAX, segmentPrefix, repPrefix);
		}

		// Token: 0x06002055 RID: 8277 RVA: 0x0006A19F File Offset: 0x0006839F
		public static Instruction CreateRepLodsd(int addressSize)
		{
			return Instruction.CreateString_Reg_SegRSI(Code.Lodsd_EAX_m32, addressSize, Register.EAX, Register.None, RepPrefixKind.Repe);
		}

		// Token: 0x06002056 RID: 8278 RVA: 0x0006A1B0 File Offset: 0x000683B0
		public static Instruction CreateLodsq(int addressSize, Register segmentPrefix = Register.None, RepPrefixKind repPrefix = RepPrefixKind.None)
		{
			return Instruction.CreateString_Reg_SegRSI(Code.Lodsq_RAX_m64, addressSize, Register.RAX, segmentPrefix, repPrefix);
		}

		// Token: 0x06002057 RID: 8279 RVA: 0x0006A1C1 File Offset: 0x000683C1
		public static Instruction CreateRepLodsq(int addressSize)
		{
			return Instruction.CreateString_Reg_SegRSI(Code.Lodsq_RAX_m64, addressSize, Register.RAX, Register.None, RepPrefixKind.Repe);
		}

		// Token: 0x06002058 RID: 8280 RVA: 0x0006A1D2 File Offset: 0x000683D2
		public static Instruction CreateScasb(int addressSize, RepPrefixKind repPrefix = RepPrefixKind.None)
		{
			return Instruction.CreateString_Reg_ESRDI(Code.Scasb_AL_m8, addressSize, Register.AL, repPrefix);
		}

		// Token: 0x06002059 RID: 8281 RVA: 0x0006A1E1 File Offset: 0x000683E1
		public static Instruction CreateRepeScasb(int addressSize)
		{
			return Instruction.CreateString_Reg_ESRDI(Code.Scasb_AL_m8, addressSize, Register.AL, RepPrefixKind.Repe);
		}

		// Token: 0x0600205A RID: 8282 RVA: 0x0006A1F0 File Offset: 0x000683F0
		public static Instruction CreateRepneScasb(int addressSize)
		{
			return Instruction.CreateString_Reg_ESRDI(Code.Scasb_AL_m8, addressSize, Register.AL, RepPrefixKind.Repne);
		}

		// Token: 0x0600205B RID: 8283 RVA: 0x0006A1FF File Offset: 0x000683FF
		public static Instruction CreateScasw(int addressSize, RepPrefixKind repPrefix = RepPrefixKind.None)
		{
			return Instruction.CreateString_Reg_ESRDI(Code.Scasw_AX_m16, addressSize, Register.AX, repPrefix);
		}

		// Token: 0x0600205C RID: 8284 RVA: 0x0006A20F File Offset: 0x0006840F
		public static Instruction CreateRepeScasw(int addressSize)
		{
			return Instruction.CreateString_Reg_ESRDI(Code.Scasw_AX_m16, addressSize, Register.AX, RepPrefixKind.Repe);
		}

		// Token: 0x0600205D RID: 8285 RVA: 0x0006A21F File Offset: 0x0006841F
		public static Instruction CreateRepneScasw(int addressSize)
		{
			return Instruction.CreateString_Reg_ESRDI(Code.Scasw_AX_m16, addressSize, Register.AX, RepPrefixKind.Repne);
		}

		// Token: 0x0600205E RID: 8286 RVA: 0x0006A22F File Offset: 0x0006842F
		public static Instruction CreateScasd(int addressSize, RepPrefixKind repPrefix = RepPrefixKind.None)
		{
			return Instruction.CreateString_Reg_ESRDI(Code.Scasd_EAX_m32, addressSize, Register.EAX, repPrefix);
		}

		// Token: 0x0600205F RID: 8287 RVA: 0x0006A23F File Offset: 0x0006843F
		public static Instruction CreateRepeScasd(int addressSize)
		{
			return Instruction.CreateString_Reg_ESRDI(Code.Scasd_EAX_m32, addressSize, Register.EAX, RepPrefixKind.Repe);
		}

		// Token: 0x06002060 RID: 8288 RVA: 0x0006A24F File Offset: 0x0006844F
		public static Instruction CreateRepneScasd(int addressSize)
		{
			return Instruction.CreateString_Reg_ESRDI(Code.Scasd_EAX_m32, addressSize, Register.EAX, RepPrefixKind.Repne);
		}

		// Token: 0x06002061 RID: 8289 RVA: 0x0006A25F File Offset: 0x0006845F
		public static Instruction CreateScasq(int addressSize, RepPrefixKind repPrefix = RepPrefixKind.None)
		{
			return Instruction.CreateString_Reg_ESRDI(Code.Scasq_RAX_m64, addressSize, Register.RAX, repPrefix);
		}

		// Token: 0x06002062 RID: 8290 RVA: 0x0006A26F File Offset: 0x0006846F
		public static Instruction CreateRepeScasq(int addressSize)
		{
			return Instruction.CreateString_Reg_ESRDI(Code.Scasq_RAX_m64, addressSize, Register.RAX, RepPrefixKind.Repe);
		}

		// Token: 0x06002063 RID: 8291 RVA: 0x0006A27F File Offset: 0x0006847F
		public static Instruction CreateRepneScasq(int addressSize)
		{
			return Instruction.CreateString_Reg_ESRDI(Code.Scasq_RAX_m64, addressSize, Register.RAX, RepPrefixKind.Repne);
		}

		// Token: 0x06002064 RID: 8292 RVA: 0x0006A28F File Offset: 0x0006848F
		public static Instruction CreateInsb(int addressSize, RepPrefixKind repPrefix = RepPrefixKind.None)
		{
			return Instruction.CreateString_ESRDI_Reg(Code.Insb_m8_DX, addressSize, Register.DX, repPrefix);
		}

		// Token: 0x06002065 RID: 8293 RVA: 0x0006A29F File Offset: 0x0006849F
		public static Instruction CreateRepInsb(int addressSize)
		{
			return Instruction.CreateString_ESRDI_Reg(Code.Insb_m8_DX, addressSize, Register.DX, RepPrefixKind.Repe);
		}

		// Token: 0x06002066 RID: 8294 RVA: 0x0006A2AF File Offset: 0x000684AF
		public static Instruction CreateInsw(int addressSize, RepPrefixKind repPrefix = RepPrefixKind.None)
		{
			return Instruction.CreateString_ESRDI_Reg(Code.Insw_m16_DX, addressSize, Register.DX, repPrefix);
		}

		// Token: 0x06002067 RID: 8295 RVA: 0x0006A2BF File Offset: 0x000684BF
		public static Instruction CreateRepInsw(int addressSize)
		{
			return Instruction.CreateString_ESRDI_Reg(Code.Insw_m16_DX, addressSize, Register.DX, RepPrefixKind.Repe);
		}

		// Token: 0x06002068 RID: 8296 RVA: 0x0006A2CF File Offset: 0x000684CF
		public static Instruction CreateInsd(int addressSize, RepPrefixKind repPrefix = RepPrefixKind.None)
		{
			return Instruction.CreateString_ESRDI_Reg(Code.Insd_m32_DX, addressSize, Register.DX, repPrefix);
		}

		// Token: 0x06002069 RID: 8297 RVA: 0x0006A2DF File Offset: 0x000684DF
		public static Instruction CreateRepInsd(int addressSize)
		{
			return Instruction.CreateString_ESRDI_Reg(Code.Insd_m32_DX, addressSize, Register.DX, RepPrefixKind.Repe);
		}

		// Token: 0x0600206A RID: 8298 RVA: 0x0006A2EF File Offset: 0x000684EF
		public static Instruction CreateStosb(int addressSize, RepPrefixKind repPrefix = RepPrefixKind.None)
		{
			return Instruction.CreateString_ESRDI_Reg(Code.Stosb_m8_AL, addressSize, Register.AL, repPrefix);
		}

		// Token: 0x0600206B RID: 8299 RVA: 0x0006A2FE File Offset: 0x000684FE
		public static Instruction CreateRepStosb(int addressSize)
		{
			return Instruction.CreateString_ESRDI_Reg(Code.Stosb_m8_AL, addressSize, Register.AL, RepPrefixKind.Repe);
		}

		// Token: 0x0600206C RID: 8300 RVA: 0x0006A30D File Offset: 0x0006850D
		public static Instruction CreateStosw(int addressSize, RepPrefixKind repPrefix = RepPrefixKind.None)
		{
			return Instruction.CreateString_ESRDI_Reg(Code.Stosw_m16_AX, addressSize, Register.AX, repPrefix);
		}

		// Token: 0x0600206D RID: 8301 RVA: 0x0006A31D File Offset: 0x0006851D
		public static Instruction CreateRepStosw(int addressSize)
		{
			return Instruction.CreateString_ESRDI_Reg(Code.Stosw_m16_AX, addressSize, Register.AX, RepPrefixKind.Repe);
		}

		// Token: 0x0600206E RID: 8302 RVA: 0x0006A32D File Offset: 0x0006852D
		public static Instruction CreateStosd(int addressSize, RepPrefixKind repPrefix = RepPrefixKind.None)
		{
			return Instruction.CreateString_ESRDI_Reg(Code.Stosd_m32_EAX, addressSize, Register.EAX, repPrefix);
		}

		// Token: 0x0600206F RID: 8303 RVA: 0x0006A33D File Offset: 0x0006853D
		public static Instruction CreateRepStosd(int addressSize)
		{
			return Instruction.CreateString_ESRDI_Reg(Code.Stosd_m32_EAX, addressSize, Register.EAX, RepPrefixKind.Repe);
		}

		// Token: 0x06002070 RID: 8304 RVA: 0x0006A34D File Offset: 0x0006854D
		public static Instruction CreateStosq(int addressSize, RepPrefixKind repPrefix = RepPrefixKind.None)
		{
			return Instruction.CreateString_ESRDI_Reg(Code.Stosq_m64_RAX, addressSize, Register.RAX, repPrefix);
		}

		// Token: 0x06002071 RID: 8305 RVA: 0x0006A35D File Offset: 0x0006855D
		public static Instruction CreateRepStosq(int addressSize)
		{
			return Instruction.CreateString_ESRDI_Reg(Code.Stosq_m64_RAX, addressSize, Register.RAX, RepPrefixKind.Repe);
		}

		// Token: 0x06002072 RID: 8306 RVA: 0x0006A36D File Offset: 0x0006856D
		public static Instruction CreateCmpsb(int addressSize, Register segmentPrefix = Register.None, RepPrefixKind repPrefix = RepPrefixKind.None)
		{
			return Instruction.CreateString_SegRSI_ESRDI(Code.Cmpsb_m8_m8, addressSize, segmentPrefix, repPrefix);
		}

		// Token: 0x06002073 RID: 8307 RVA: 0x0006A37C File Offset: 0x0006857C
		public static Instruction CreateRepeCmpsb(int addressSize)
		{
			return Instruction.CreateString_SegRSI_ESRDI(Code.Cmpsb_m8_m8, addressSize, Register.None, RepPrefixKind.Repe);
		}

		// Token: 0x06002074 RID: 8308 RVA: 0x0006A38B File Offset: 0x0006858B
		public static Instruction CreateRepneCmpsb(int addressSize)
		{
			return Instruction.CreateString_SegRSI_ESRDI(Code.Cmpsb_m8_m8, addressSize, Register.None, RepPrefixKind.Repne);
		}

		// Token: 0x06002075 RID: 8309 RVA: 0x0006A39A File Offset: 0x0006859A
		public static Instruction CreateCmpsw(int addressSize, Register segmentPrefix = Register.None, RepPrefixKind repPrefix = RepPrefixKind.None)
		{
			return Instruction.CreateString_SegRSI_ESRDI(Code.Cmpsw_m16_m16, addressSize, segmentPrefix, repPrefix);
		}

		// Token: 0x06002076 RID: 8310 RVA: 0x0006A3A9 File Offset: 0x000685A9
		public static Instruction CreateRepeCmpsw(int addressSize)
		{
			return Instruction.CreateString_SegRSI_ESRDI(Code.Cmpsw_m16_m16, addressSize, Register.None, RepPrefixKind.Repe);
		}

		// Token: 0x06002077 RID: 8311 RVA: 0x0006A3B8 File Offset: 0x000685B8
		public static Instruction CreateRepneCmpsw(int addressSize)
		{
			return Instruction.CreateString_SegRSI_ESRDI(Code.Cmpsw_m16_m16, addressSize, Register.None, RepPrefixKind.Repne);
		}

		// Token: 0x06002078 RID: 8312 RVA: 0x0006A3C7 File Offset: 0x000685C7
		public static Instruction CreateCmpsd(int addressSize, Register segmentPrefix = Register.None, RepPrefixKind repPrefix = RepPrefixKind.None)
		{
			return Instruction.CreateString_SegRSI_ESRDI(Code.Cmpsd_m32_m32, addressSize, segmentPrefix, repPrefix);
		}

		// Token: 0x06002079 RID: 8313 RVA: 0x0006A3D6 File Offset: 0x000685D6
		public static Instruction CreateRepeCmpsd(int addressSize)
		{
			return Instruction.CreateString_SegRSI_ESRDI(Code.Cmpsd_m32_m32, addressSize, Register.None, RepPrefixKind.Repe);
		}

		// Token: 0x0600207A RID: 8314 RVA: 0x0006A3E5 File Offset: 0x000685E5
		public static Instruction CreateRepneCmpsd(int addressSize)
		{
			return Instruction.CreateString_SegRSI_ESRDI(Code.Cmpsd_m32_m32, addressSize, Register.None, RepPrefixKind.Repne);
		}

		// Token: 0x0600207B RID: 8315 RVA: 0x0006A3F4 File Offset: 0x000685F4
		public static Instruction CreateCmpsq(int addressSize, Register segmentPrefix = Register.None, RepPrefixKind repPrefix = RepPrefixKind.None)
		{
			return Instruction.CreateString_SegRSI_ESRDI(Code.Cmpsq_m64_m64, addressSize, segmentPrefix, repPrefix);
		}

		// Token: 0x0600207C RID: 8316 RVA: 0x0006A403 File Offset: 0x00068603
		public static Instruction CreateRepeCmpsq(int addressSize)
		{
			return Instruction.CreateString_SegRSI_ESRDI(Code.Cmpsq_m64_m64, addressSize, Register.None, RepPrefixKind.Repe);
		}

		// Token: 0x0600207D RID: 8317 RVA: 0x0006A412 File Offset: 0x00068612
		public static Instruction CreateRepneCmpsq(int addressSize)
		{
			return Instruction.CreateString_SegRSI_ESRDI(Code.Cmpsq_m64_m64, addressSize, Register.None, RepPrefixKind.Repne);
		}

		// Token: 0x0600207E RID: 8318 RVA: 0x0006A421 File Offset: 0x00068621
		public static Instruction CreateMovsb(int addressSize, Register segmentPrefix = Register.None, RepPrefixKind repPrefix = RepPrefixKind.None)
		{
			return Instruction.CreateString_ESRDI_SegRSI(Code.Movsb_m8_m8, addressSize, segmentPrefix, repPrefix);
		}

		// Token: 0x0600207F RID: 8319 RVA: 0x0006A430 File Offset: 0x00068630
		public static Instruction CreateRepMovsb(int addressSize)
		{
			return Instruction.CreateString_ESRDI_SegRSI(Code.Movsb_m8_m8, addressSize, Register.None, RepPrefixKind.Repe);
		}

		// Token: 0x06002080 RID: 8320 RVA: 0x0006A43F File Offset: 0x0006863F
		public static Instruction CreateMovsw(int addressSize, Register segmentPrefix = Register.None, RepPrefixKind repPrefix = RepPrefixKind.None)
		{
			return Instruction.CreateString_ESRDI_SegRSI(Code.Movsw_m16_m16, addressSize, segmentPrefix, repPrefix);
		}

		// Token: 0x06002081 RID: 8321 RVA: 0x0006A44E File Offset: 0x0006864E
		public static Instruction CreateRepMovsw(int addressSize)
		{
			return Instruction.CreateString_ESRDI_SegRSI(Code.Movsw_m16_m16, addressSize, Register.None, RepPrefixKind.Repe);
		}

		// Token: 0x06002082 RID: 8322 RVA: 0x0006A45D File Offset: 0x0006865D
		public static Instruction CreateMovsd(int addressSize, Register segmentPrefix = Register.None, RepPrefixKind repPrefix = RepPrefixKind.None)
		{
			return Instruction.CreateString_ESRDI_SegRSI(Code.Movsd_m32_m32, addressSize, segmentPrefix, repPrefix);
		}

		// Token: 0x06002083 RID: 8323 RVA: 0x0006A46C File Offset: 0x0006866C
		public static Instruction CreateRepMovsd(int addressSize)
		{
			return Instruction.CreateString_ESRDI_SegRSI(Code.Movsd_m32_m32, addressSize, Register.None, RepPrefixKind.Repe);
		}

		// Token: 0x06002084 RID: 8324 RVA: 0x0006A47B File Offset: 0x0006867B
		public static Instruction CreateMovsq(int addressSize, Register segmentPrefix = Register.None, RepPrefixKind repPrefix = RepPrefixKind.None)
		{
			return Instruction.CreateString_ESRDI_SegRSI(Code.Movsq_m64_m64, addressSize, segmentPrefix, repPrefix);
		}

		// Token: 0x06002085 RID: 8325 RVA: 0x0006A48A File Offset: 0x0006868A
		public static Instruction CreateRepMovsq(int addressSize)
		{
			return Instruction.CreateString_ESRDI_SegRSI(Code.Movsq_m64_m64, addressSize, Register.None, RepPrefixKind.Repe);
		}

		// Token: 0x06002086 RID: 8326 RVA: 0x0006A499 File Offset: 0x00068699
		public static Instruction CreateMaskmovq(int addressSize, Register register1, Register register2, Register segmentPrefix = Register.None)
		{
			return Instruction.CreateMaskmov(Code.Maskmovq_rDI_mm_mm, addressSize, register1, register2, segmentPrefix);
		}

		// Token: 0x06002087 RID: 8327 RVA: 0x0006A4A9 File Offset: 0x000686A9
		public static Instruction CreateMaskmovdqu(int addressSize, Register register1, Register register2, Register segmentPrefix = Register.None)
		{
			return Instruction.CreateMaskmov(Code.Maskmovdqu_rDI_xmm_xmm, addressSize, register1, register2, segmentPrefix);
		}

		// Token: 0x06002088 RID: 8328 RVA: 0x0006A4B9 File Offset: 0x000686B9
		public static Instruction CreateVmaskmovdqu(int addressSize, Register register1, Register register2, Register segmentPrefix = Register.None)
		{
			return Instruction.CreateMaskmov(Code.VEX_Vmaskmovdqu_rDI_xmm_xmm, addressSize, register1, register2, segmentPrefix);
		}

		// Token: 0x06002089 RID: 8329 RVA: 0x0006A4CC File Offset: 0x000686CC
		public static Instruction CreateDeclareByte(byte b0)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = Code.DeclareByte;
			instruction.InternalDeclareDataCount = 1U;
			instruction.SetDeclareByteValue(0, b0);
			return instruction;
		}

		// Token: 0x0600208A RID: 8330 RVA: 0x0006A4FC File Offset: 0x000686FC
		public static Instruction CreateDeclareByte(byte b0, byte b1)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = Code.DeclareByte;
			instruction.InternalDeclareDataCount = 2U;
			instruction.SetDeclareByteValue(0, b0);
			instruction.SetDeclareByteValue(1, b1);
			return instruction;
		}

		// Token: 0x0600208B RID: 8331 RVA: 0x0006A534 File Offset: 0x00068734
		public static Instruction CreateDeclareByte(byte b0, byte b1, byte b2)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = Code.DeclareByte;
			instruction.InternalDeclareDataCount = 3U;
			instruction.SetDeclareByteValue(0, b0);
			instruction.SetDeclareByteValue(1, b1);
			instruction.SetDeclareByteValue(2, b2);
			return instruction;
		}

		// Token: 0x0600208C RID: 8332 RVA: 0x0006A578 File Offset: 0x00068778
		public static Instruction CreateDeclareByte(byte b0, byte b1, byte b2, byte b3)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = Code.DeclareByte;
			instruction.InternalDeclareDataCount = 4U;
			instruction.SetDeclareByteValue(0, b0);
			instruction.SetDeclareByteValue(1, b1);
			instruction.SetDeclareByteValue(2, b2);
			instruction.SetDeclareByteValue(3, b3);
			return instruction;
		}

		// Token: 0x0600208D RID: 8333 RVA: 0x0006A5C4 File Offset: 0x000687C4
		public static Instruction CreateDeclareByte(byte b0, byte b1, byte b2, byte b3, byte b4)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = Code.DeclareByte;
			instruction.InternalDeclareDataCount = 5U;
			instruction.SetDeclareByteValue(0, b0);
			instruction.SetDeclareByteValue(1, b1);
			instruction.SetDeclareByteValue(2, b2);
			instruction.SetDeclareByteValue(3, b3);
			instruction.SetDeclareByteValue(4, b4);
			return instruction;
		}

		// Token: 0x0600208E RID: 8334 RVA: 0x0006A618 File Offset: 0x00068818
		public static Instruction CreateDeclareByte(byte b0, byte b1, byte b2, byte b3, byte b4, byte b5)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = Code.DeclareByte;
			instruction.InternalDeclareDataCount = 6U;
			instruction.SetDeclareByteValue(0, b0);
			instruction.SetDeclareByteValue(1, b1);
			instruction.SetDeclareByteValue(2, b2);
			instruction.SetDeclareByteValue(3, b3);
			instruction.SetDeclareByteValue(4, b4);
			instruction.SetDeclareByteValue(5, b5);
			return instruction;
		}

		// Token: 0x0600208F RID: 8335 RVA: 0x0006A678 File Offset: 0x00068878
		public static Instruction CreateDeclareByte(byte b0, byte b1, byte b2, byte b3, byte b4, byte b5, byte b6)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = Code.DeclareByte;
			instruction.InternalDeclareDataCount = 7U;
			instruction.SetDeclareByteValue(0, b0);
			instruction.SetDeclareByteValue(1, b1);
			instruction.SetDeclareByteValue(2, b2);
			instruction.SetDeclareByteValue(3, b3);
			instruction.SetDeclareByteValue(4, b4);
			instruction.SetDeclareByteValue(5, b5);
			instruction.SetDeclareByteValue(6, b6);
			return instruction;
		}

		// Token: 0x06002090 RID: 8336 RVA: 0x0006A6E0 File Offset: 0x000688E0
		public static Instruction CreateDeclareByte(byte b0, byte b1, byte b2, byte b3, byte b4, byte b5, byte b6, byte b7)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = Code.DeclareByte;
			instruction.InternalDeclareDataCount = 8U;
			instruction.SetDeclareByteValue(0, b0);
			instruction.SetDeclareByteValue(1, b1);
			instruction.SetDeclareByteValue(2, b2);
			instruction.SetDeclareByteValue(3, b3);
			instruction.SetDeclareByteValue(4, b4);
			instruction.SetDeclareByteValue(5, b5);
			instruction.SetDeclareByteValue(6, b6);
			instruction.SetDeclareByteValue(7, b7);
			return instruction;
		}

		// Token: 0x06002091 RID: 8337 RVA: 0x0006A754 File Offset: 0x00068954
		public static Instruction CreateDeclareByte(byte b0, byte b1, byte b2, byte b3, byte b4, byte b5, byte b6, byte b7, byte b8)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = Code.DeclareByte;
			instruction.InternalDeclareDataCount = 9U;
			instruction.SetDeclareByteValue(0, b0);
			instruction.SetDeclareByteValue(1, b1);
			instruction.SetDeclareByteValue(2, b2);
			instruction.SetDeclareByteValue(3, b3);
			instruction.SetDeclareByteValue(4, b4);
			instruction.SetDeclareByteValue(5, b5);
			instruction.SetDeclareByteValue(6, b6);
			instruction.SetDeclareByteValue(7, b7);
			instruction.SetDeclareByteValue(8, b8);
			return instruction;
		}

		// Token: 0x06002092 RID: 8338 RVA: 0x0006A7D4 File Offset: 0x000689D4
		public static Instruction CreateDeclareByte(byte b0, byte b1, byte b2, byte b3, byte b4, byte b5, byte b6, byte b7, byte b8, byte b9)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = Code.DeclareByte;
			instruction.InternalDeclareDataCount = 10U;
			instruction.SetDeclareByteValue(0, b0);
			instruction.SetDeclareByteValue(1, b1);
			instruction.SetDeclareByteValue(2, b2);
			instruction.SetDeclareByteValue(3, b3);
			instruction.SetDeclareByteValue(4, b4);
			instruction.SetDeclareByteValue(5, b5);
			instruction.SetDeclareByteValue(6, b6);
			instruction.SetDeclareByteValue(7, b7);
			instruction.SetDeclareByteValue(8, b8);
			instruction.SetDeclareByteValue(9, b9);
			return instruction;
		}

		// Token: 0x06002093 RID: 8339 RVA: 0x0006A85C File Offset: 0x00068A5C
		public static Instruction CreateDeclareByte(byte b0, byte b1, byte b2, byte b3, byte b4, byte b5, byte b6, byte b7, byte b8, byte b9, byte b10)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = Code.DeclareByte;
			instruction.InternalDeclareDataCount = 11U;
			instruction.SetDeclareByteValue(0, b0);
			instruction.SetDeclareByteValue(1, b1);
			instruction.SetDeclareByteValue(2, b2);
			instruction.SetDeclareByteValue(3, b3);
			instruction.SetDeclareByteValue(4, b4);
			instruction.SetDeclareByteValue(5, b5);
			instruction.SetDeclareByteValue(6, b6);
			instruction.SetDeclareByteValue(7, b7);
			instruction.SetDeclareByteValue(8, b8);
			instruction.SetDeclareByteValue(9, b9);
			instruction.SetDeclareByteValue(10, b10);
			return instruction;
		}

		// Token: 0x06002094 RID: 8340 RVA: 0x0006A8F0 File Offset: 0x00068AF0
		public static Instruction CreateDeclareByte(byte b0, byte b1, byte b2, byte b3, byte b4, byte b5, byte b6, byte b7, byte b8, byte b9, byte b10, byte b11)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = Code.DeclareByte;
			instruction.InternalDeclareDataCount = 12U;
			instruction.SetDeclareByteValue(0, b0);
			instruction.SetDeclareByteValue(1, b1);
			instruction.SetDeclareByteValue(2, b2);
			instruction.SetDeclareByteValue(3, b3);
			instruction.SetDeclareByteValue(4, b4);
			instruction.SetDeclareByteValue(5, b5);
			instruction.SetDeclareByteValue(6, b6);
			instruction.SetDeclareByteValue(7, b7);
			instruction.SetDeclareByteValue(8, b8);
			instruction.SetDeclareByteValue(9, b9);
			instruction.SetDeclareByteValue(10, b10);
			instruction.SetDeclareByteValue(11, b11);
			return instruction;
		}

		// Token: 0x06002095 RID: 8341 RVA: 0x0006A990 File Offset: 0x00068B90
		public static Instruction CreateDeclareByte(byte b0, byte b1, byte b2, byte b3, byte b4, byte b5, byte b6, byte b7, byte b8, byte b9, byte b10, byte b11, byte b12)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = Code.DeclareByte;
			instruction.InternalDeclareDataCount = 13U;
			instruction.SetDeclareByteValue(0, b0);
			instruction.SetDeclareByteValue(1, b1);
			instruction.SetDeclareByteValue(2, b2);
			instruction.SetDeclareByteValue(3, b3);
			instruction.SetDeclareByteValue(4, b4);
			instruction.SetDeclareByteValue(5, b5);
			instruction.SetDeclareByteValue(6, b6);
			instruction.SetDeclareByteValue(7, b7);
			instruction.SetDeclareByteValue(8, b8);
			instruction.SetDeclareByteValue(9, b9);
			instruction.SetDeclareByteValue(10, b10);
			instruction.SetDeclareByteValue(11, b11);
			instruction.SetDeclareByteValue(12, b12);
			return instruction;
		}

		// Token: 0x06002096 RID: 8342 RVA: 0x0006AA3C File Offset: 0x00068C3C
		public static Instruction CreateDeclareByte(byte b0, byte b1, byte b2, byte b3, byte b4, byte b5, byte b6, byte b7, byte b8, byte b9, byte b10, byte b11, byte b12, byte b13)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = Code.DeclareByte;
			instruction.InternalDeclareDataCount = 14U;
			instruction.SetDeclareByteValue(0, b0);
			instruction.SetDeclareByteValue(1, b1);
			instruction.SetDeclareByteValue(2, b2);
			instruction.SetDeclareByteValue(3, b3);
			instruction.SetDeclareByteValue(4, b4);
			instruction.SetDeclareByteValue(5, b5);
			instruction.SetDeclareByteValue(6, b6);
			instruction.SetDeclareByteValue(7, b7);
			instruction.SetDeclareByteValue(8, b8);
			instruction.SetDeclareByteValue(9, b9);
			instruction.SetDeclareByteValue(10, b10);
			instruction.SetDeclareByteValue(11, b11);
			instruction.SetDeclareByteValue(12, b12);
			instruction.SetDeclareByteValue(13, b13);
			return instruction;
		}

		// Token: 0x06002097 RID: 8343 RVA: 0x0006AAF0 File Offset: 0x00068CF0
		public static Instruction CreateDeclareByte(byte b0, byte b1, byte b2, byte b3, byte b4, byte b5, byte b6, byte b7, byte b8, byte b9, byte b10, byte b11, byte b12, byte b13, byte b14)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = Code.DeclareByte;
			instruction.InternalDeclareDataCount = 15U;
			instruction.SetDeclareByteValue(0, b0);
			instruction.SetDeclareByteValue(1, b1);
			instruction.SetDeclareByteValue(2, b2);
			instruction.SetDeclareByteValue(3, b3);
			instruction.SetDeclareByteValue(4, b4);
			instruction.SetDeclareByteValue(5, b5);
			instruction.SetDeclareByteValue(6, b6);
			instruction.SetDeclareByteValue(7, b7);
			instruction.SetDeclareByteValue(8, b8);
			instruction.SetDeclareByteValue(9, b9);
			instruction.SetDeclareByteValue(10, b10);
			instruction.SetDeclareByteValue(11, b11);
			instruction.SetDeclareByteValue(12, b12);
			instruction.SetDeclareByteValue(13, b13);
			instruction.SetDeclareByteValue(14, b14);
			return instruction;
		}

		// Token: 0x06002098 RID: 8344 RVA: 0x0006ABB0 File Offset: 0x00068DB0
		public static Instruction CreateDeclareByte(byte b0, byte b1, byte b2, byte b3, byte b4, byte b5, byte b6, byte b7, byte b8, byte b9, byte b10, byte b11, byte b12, byte b13, byte b14, byte b15)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = Code.DeclareByte;
			instruction.InternalDeclareDataCount = 16U;
			instruction.SetDeclareByteValue(0, b0);
			instruction.SetDeclareByteValue(1, b1);
			instruction.SetDeclareByteValue(2, b2);
			instruction.SetDeclareByteValue(3, b3);
			instruction.SetDeclareByteValue(4, b4);
			instruction.SetDeclareByteValue(5, b5);
			instruction.SetDeclareByteValue(6, b6);
			instruction.SetDeclareByteValue(7, b7);
			instruction.SetDeclareByteValue(8, b8);
			instruction.SetDeclareByteValue(9, b9);
			instruction.SetDeclareByteValue(10, b10);
			instruction.SetDeclareByteValue(11, b11);
			instruction.SetDeclareByteValue(12, b12);
			instruction.SetDeclareByteValue(13, b13);
			instruction.SetDeclareByteValue(14, b14);
			instruction.SetDeclareByteValue(15, b15);
			return instruction;
		}

		// Token: 0x06002099 RID: 8345 RVA: 0x0006AC7C File Offset: 0x00068E7C
		[NullableContext(0)]
		public unsafe static Instruction CreateDeclareByte(global::System.ReadOnlySpan<byte> data)
		{
			if (data.Length - 1 > 15)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException_data();
			}
			Instruction instruction = default(Instruction);
			instruction.Code = Code.DeclareByte;
			instruction.InternalDeclareDataCount = (uint)data.Length;
			for (int i = 0; i < data.Length; i++)
			{
				instruction.SetDeclareByteValue(i, *data[i]);
			}
			return instruction;
		}

		// Token: 0x0600209A RID: 8346 RVA: 0x0006ACDD File Offset: 0x00068EDD
		public static Instruction CreateDeclareByte(byte[] data)
		{
			if (data == null)
			{
				ThrowHelper.ThrowArgumentNullException_data();
			}
			return Instruction.CreateDeclareByte(data, 0, data.Length);
		}

		// Token: 0x0600209B RID: 8347 RVA: 0x0006ACF4 File Offset: 0x00068EF4
		public static Instruction CreateDeclareByte(byte[] data, int index, int length)
		{
			if (data == null)
			{
				ThrowHelper.ThrowArgumentNullException_data();
			}
			if (length - 1 > 15)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException_length();
			}
			if ((ulong)index + (ulong)length > (ulong)data.Length)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException_index();
			}
			Instruction instruction = default(Instruction);
			instruction.Code = Code.DeclareByte;
			instruction.InternalDeclareDataCount = (uint)length;
			for (int i = 0; i < length; i++)
			{
				instruction.SetDeclareByteValue(i, data[index + i]);
			}
			return instruction;
		}

		// Token: 0x0600209C RID: 8348 RVA: 0x0006AD58 File Offset: 0x00068F58
		public static Instruction CreateDeclareWord(ushort w0)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = Code.DeclareWord;
			instruction.InternalDeclareDataCount = 1U;
			instruction.SetDeclareWordValue(0, w0);
			return instruction;
		}

		// Token: 0x0600209D RID: 8349 RVA: 0x0006AD88 File Offset: 0x00068F88
		public static Instruction CreateDeclareWord(ushort w0, ushort w1)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = Code.DeclareWord;
			instruction.InternalDeclareDataCount = 2U;
			instruction.SetDeclareWordValue(0, w0);
			instruction.SetDeclareWordValue(1, w1);
			return instruction;
		}

		// Token: 0x0600209E RID: 8350 RVA: 0x0006ADC0 File Offset: 0x00068FC0
		public static Instruction CreateDeclareWord(ushort w0, ushort w1, ushort w2)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = Code.DeclareWord;
			instruction.InternalDeclareDataCount = 3U;
			instruction.SetDeclareWordValue(0, w0);
			instruction.SetDeclareWordValue(1, w1);
			instruction.SetDeclareWordValue(2, w2);
			return instruction;
		}

		// Token: 0x0600209F RID: 8351 RVA: 0x0006AE04 File Offset: 0x00069004
		public static Instruction CreateDeclareWord(ushort w0, ushort w1, ushort w2, ushort w3)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = Code.DeclareWord;
			instruction.InternalDeclareDataCount = 4U;
			instruction.SetDeclareWordValue(0, w0);
			instruction.SetDeclareWordValue(1, w1);
			instruction.SetDeclareWordValue(2, w2);
			instruction.SetDeclareWordValue(3, w3);
			return instruction;
		}

		// Token: 0x060020A0 RID: 8352 RVA: 0x0006AE50 File Offset: 0x00069050
		public static Instruction CreateDeclareWord(ushort w0, ushort w1, ushort w2, ushort w3, ushort w4)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = Code.DeclareWord;
			instruction.InternalDeclareDataCount = 5U;
			instruction.SetDeclareWordValue(0, w0);
			instruction.SetDeclareWordValue(1, w1);
			instruction.SetDeclareWordValue(2, w2);
			instruction.SetDeclareWordValue(3, w3);
			instruction.SetDeclareWordValue(4, w4);
			return instruction;
		}

		// Token: 0x060020A1 RID: 8353 RVA: 0x0006AEA4 File Offset: 0x000690A4
		public static Instruction CreateDeclareWord(ushort w0, ushort w1, ushort w2, ushort w3, ushort w4, ushort w5)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = Code.DeclareWord;
			instruction.InternalDeclareDataCount = 6U;
			instruction.SetDeclareWordValue(0, w0);
			instruction.SetDeclareWordValue(1, w1);
			instruction.SetDeclareWordValue(2, w2);
			instruction.SetDeclareWordValue(3, w3);
			instruction.SetDeclareWordValue(4, w4);
			instruction.SetDeclareWordValue(5, w5);
			return instruction;
		}

		// Token: 0x060020A2 RID: 8354 RVA: 0x0006AF04 File Offset: 0x00069104
		public static Instruction CreateDeclareWord(ushort w0, ushort w1, ushort w2, ushort w3, ushort w4, ushort w5, ushort w6)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = Code.DeclareWord;
			instruction.InternalDeclareDataCount = 7U;
			instruction.SetDeclareWordValue(0, w0);
			instruction.SetDeclareWordValue(1, w1);
			instruction.SetDeclareWordValue(2, w2);
			instruction.SetDeclareWordValue(3, w3);
			instruction.SetDeclareWordValue(4, w4);
			instruction.SetDeclareWordValue(5, w5);
			instruction.SetDeclareWordValue(6, w6);
			return instruction;
		}

		// Token: 0x060020A3 RID: 8355 RVA: 0x0006AF6C File Offset: 0x0006916C
		public static Instruction CreateDeclareWord(ushort w0, ushort w1, ushort w2, ushort w3, ushort w4, ushort w5, ushort w6, ushort w7)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = Code.DeclareWord;
			instruction.InternalDeclareDataCount = 8U;
			instruction.SetDeclareWordValue(0, w0);
			instruction.SetDeclareWordValue(1, w1);
			instruction.SetDeclareWordValue(2, w2);
			instruction.SetDeclareWordValue(3, w3);
			instruction.SetDeclareWordValue(4, w4);
			instruction.SetDeclareWordValue(5, w5);
			instruction.SetDeclareWordValue(6, w6);
			instruction.SetDeclareWordValue(7, w7);
			return instruction;
		}

		// Token: 0x060020A4 RID: 8356 RVA: 0x0006AFE0 File Offset: 0x000691E0
		[NullableContext(0)]
		public unsafe static Instruction CreateDeclareWord(global::System.ReadOnlySpan<byte> data)
		{
			if (data.Length - 1 > 15 || (data.Length & 1) != 0)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException_data();
			}
			Instruction instruction = default(Instruction);
			instruction.Code = Code.DeclareWord;
			instruction.InternalDeclareDataCount = (uint)(data.Length / 2);
			for (int i = 0; i < data.Length; i += 2)
			{
				uint num = (uint)((int)(*data[i]) | ((int)(*data[i + 1]) << 8));
				instruction.SetDeclareWordValue(i / 2, (ushort)num);
			}
			return instruction;
		}

		// Token: 0x060020A5 RID: 8357 RVA: 0x0006B061 File Offset: 0x00069261
		public static Instruction CreateDeclareWord(byte[] data)
		{
			if (data == null)
			{
				ThrowHelper.ThrowArgumentNullException_data();
			}
			return Instruction.CreateDeclareWord(data, 0, data.Length);
		}

		// Token: 0x060020A6 RID: 8358 RVA: 0x0006B078 File Offset: 0x00069278
		public static Instruction CreateDeclareWord(byte[] data, int index, int length)
		{
			if (data == null)
			{
				ThrowHelper.ThrowArgumentNullException_data();
			}
			if (length - 1 > 15 || (length & 1) != 0)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException_length();
			}
			if ((ulong)index + (ulong)length > (ulong)data.Length)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException_index();
			}
			Instruction instruction = default(Instruction);
			instruction.Code = Code.DeclareWord;
			instruction.InternalDeclareDataCount = (uint)(length / 2);
			for (int i = 0; i < length; i += 2)
			{
				uint num = (uint)((int)data[index + i] | ((int)data[index + i + 1] << 8));
				instruction.SetDeclareWordValue(i / 2, (ushort)num);
			}
			return instruction;
		}

		// Token: 0x060020A7 RID: 8359 RVA: 0x0006B0F4 File Offset: 0x000692F4
		[NullableContext(0)]
		public unsafe static Instruction CreateDeclareWord(global::System.ReadOnlySpan<ushort> data)
		{
			if (data.Length - 1 > 7)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException_data();
			}
			Instruction instruction = default(Instruction);
			instruction.Code = Code.DeclareWord;
			instruction.InternalDeclareDataCount = (uint)data.Length;
			for (int i = 0; i < data.Length; i++)
			{
				instruction.SetDeclareWordValue(i, *data[i]);
			}
			return instruction;
		}

		// Token: 0x060020A8 RID: 8360 RVA: 0x0006B154 File Offset: 0x00069354
		public static Instruction CreateDeclareWord(ushort[] data)
		{
			if (data == null)
			{
				ThrowHelper.ThrowArgumentNullException_data();
			}
			return Instruction.CreateDeclareWord(data, 0, data.Length);
		}

		// Token: 0x060020A9 RID: 8361 RVA: 0x0006B168 File Offset: 0x00069368
		public static Instruction CreateDeclareWord(ushort[] data, int index, int length)
		{
			if (data == null)
			{
				ThrowHelper.ThrowArgumentNullException_data();
			}
			if (length - 1 > 7)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException_length();
			}
			if ((ulong)index + (ulong)length > (ulong)data.Length)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException_index();
			}
			Instruction instruction = default(Instruction);
			instruction.Code = Code.DeclareWord;
			instruction.InternalDeclareDataCount = (uint)length;
			for (int i = 0; i < length; i++)
			{
				instruction.SetDeclareWordValue(i, data[index + i]);
			}
			return instruction;
		}

		// Token: 0x060020AA RID: 8362 RVA: 0x0006B1CC File Offset: 0x000693CC
		public static Instruction CreateDeclareDword(uint d0)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = Code.DeclareDword;
			instruction.InternalDeclareDataCount = 1U;
			instruction.SetDeclareDwordValue(0, d0);
			return instruction;
		}

		// Token: 0x060020AB RID: 8363 RVA: 0x0006B1FC File Offset: 0x000693FC
		public static Instruction CreateDeclareDword(uint d0, uint d1)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = Code.DeclareDword;
			instruction.InternalDeclareDataCount = 2U;
			instruction.SetDeclareDwordValue(0, d0);
			instruction.SetDeclareDwordValue(1, d1);
			return instruction;
		}

		// Token: 0x060020AC RID: 8364 RVA: 0x0006B234 File Offset: 0x00069434
		public static Instruction CreateDeclareDword(uint d0, uint d1, uint d2)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = Code.DeclareDword;
			instruction.InternalDeclareDataCount = 3U;
			instruction.SetDeclareDwordValue(0, d0);
			instruction.SetDeclareDwordValue(1, d1);
			instruction.SetDeclareDwordValue(2, d2);
			return instruction;
		}

		// Token: 0x060020AD RID: 8365 RVA: 0x0006B278 File Offset: 0x00069478
		public static Instruction CreateDeclareDword(uint d0, uint d1, uint d2, uint d3)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = Code.DeclareDword;
			instruction.InternalDeclareDataCount = 4U;
			instruction.SetDeclareDwordValue(0, d0);
			instruction.SetDeclareDwordValue(1, d1);
			instruction.SetDeclareDwordValue(2, d2);
			instruction.SetDeclareDwordValue(3, d3);
			return instruction;
		}

		// Token: 0x060020AE RID: 8366 RVA: 0x0006B2C4 File Offset: 0x000694C4
		[NullableContext(0)]
		public unsafe static Instruction CreateDeclareDword(global::System.ReadOnlySpan<byte> data)
		{
			if (data.Length - 1 > 15 || (data.Length & 3) != 0)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException_data();
			}
			Instruction instruction = default(Instruction);
			instruction.Code = Code.DeclareDword;
			instruction.InternalDeclareDataCount = (uint)(data.Length / 4);
			for (int i = 0; i < data.Length; i += 4)
			{
				uint num = (uint)((int)(*data[i]) | ((int)(*data[i + 1]) << 8) | ((int)(*data[i + 2]) << 16) | ((int)(*data[i + 3]) << 24));
				instruction.SetDeclareDwordValue(i / 4, num);
			}
			return instruction;
		}

		// Token: 0x060020AF RID: 8367 RVA: 0x0006B362 File Offset: 0x00069562
		public static Instruction CreateDeclareDword(byte[] data)
		{
			if (data == null)
			{
				ThrowHelper.ThrowArgumentNullException_data();
			}
			return Instruction.CreateDeclareDword(data, 0, data.Length);
		}

		// Token: 0x060020B0 RID: 8368 RVA: 0x0006B378 File Offset: 0x00069578
		public static Instruction CreateDeclareDword(byte[] data, int index, int length)
		{
			if (data == null)
			{
				ThrowHelper.ThrowArgumentNullException_data();
			}
			if (length - 1 > 15 || (length & 3) != 0)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException_length();
			}
			if ((ulong)index + (ulong)length > (ulong)data.Length)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException_index();
			}
			Instruction instruction = default(Instruction);
			instruction.Code = Code.DeclareDword;
			instruction.InternalDeclareDataCount = (uint)(length / 4);
			for (int i = 0; i < length; i += 4)
			{
				uint num = (uint)((int)data[index + i] | ((int)data[index + i + 1] << 8) | ((int)data[index + i + 2] << 16) | ((int)data[index + i + 3] << 24));
				instruction.SetDeclareDwordValue(i / 4, num);
			}
			return instruction;
		}

		// Token: 0x060020B1 RID: 8369 RVA: 0x0006B408 File Offset: 0x00069608
		[NullableContext(0)]
		public unsafe static Instruction CreateDeclareDword(global::System.ReadOnlySpan<uint> data)
		{
			if (data.Length - 1 > 3)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException_data();
			}
			Instruction instruction = default(Instruction);
			instruction.Code = Code.DeclareDword;
			instruction.InternalDeclareDataCount = (uint)data.Length;
			for (int i = 0; i < data.Length; i++)
			{
				instruction.SetDeclareDwordValue(i, *data[i]);
			}
			return instruction;
		}

		// Token: 0x060020B2 RID: 8370 RVA: 0x0006B468 File Offset: 0x00069668
		public static Instruction CreateDeclareDword(uint[] data)
		{
			if (data == null)
			{
				ThrowHelper.ThrowArgumentNullException_data();
			}
			return Instruction.CreateDeclareDword(data, 0, data.Length);
		}

		// Token: 0x060020B3 RID: 8371 RVA: 0x0006B47C File Offset: 0x0006967C
		public static Instruction CreateDeclareDword(uint[] data, int index, int length)
		{
			if (data == null)
			{
				ThrowHelper.ThrowArgumentNullException_data();
			}
			if (length - 1 > 3)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException_length();
			}
			if ((ulong)index + (ulong)length > (ulong)data.Length)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException_index();
			}
			Instruction instruction = default(Instruction);
			instruction.Code = Code.DeclareDword;
			instruction.InternalDeclareDataCount = (uint)length;
			for (int i = 0; i < length; i++)
			{
				instruction.SetDeclareDwordValue(i, data[index + i]);
			}
			return instruction;
		}

		// Token: 0x060020B4 RID: 8372 RVA: 0x0006B4E0 File Offset: 0x000696E0
		public static Instruction CreateDeclareQword(ulong q0)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = Code.DeclareQword;
			instruction.InternalDeclareDataCount = 1U;
			instruction.SetDeclareQwordValue(0, q0);
			return instruction;
		}

		// Token: 0x060020B5 RID: 8373 RVA: 0x0006B510 File Offset: 0x00069710
		public static Instruction CreateDeclareQword(ulong q0, ulong q1)
		{
			Instruction instruction = default(Instruction);
			instruction.Code = Code.DeclareQword;
			instruction.InternalDeclareDataCount = 2U;
			instruction.SetDeclareQwordValue(0, q0);
			instruction.SetDeclareQwordValue(1, q1);
			return instruction;
		}

		// Token: 0x060020B6 RID: 8374 RVA: 0x0006B548 File Offset: 0x00069748
		[NullableContext(0)]
		public unsafe static Instruction CreateDeclareQword(global::System.ReadOnlySpan<byte> data)
		{
			if (data.Length - 1 > 15 || (data.Length & 7) != 0)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException_data();
			}
			Instruction instruction = default(Instruction);
			instruction.Code = Code.DeclareQword;
			instruction.InternalDeclareDataCount = (uint)(data.Length / 8);
			for (int i = 0; i < data.Length; i += 8)
			{
				uint num = (uint)((int)(*data[i]) | ((int)(*data[i + 1]) << 8) | ((int)(*data[i + 2]) << 16) | ((int)(*data[i + 3]) << 24));
				uint num2 = (uint)((int)(*data[i + 4]) | ((int)(*data[i + 5]) << 8) | ((int)(*data[i + 6]) << 16) | ((int)(*data[i + 7]) << 24));
				instruction.SetDeclareQwordValue(i / 8, (ulong)num | ((ulong)num2 << 32));
			}
			return instruction;
		}

		// Token: 0x060020B7 RID: 8375 RVA: 0x0006B62B File Offset: 0x0006982B
		public static Instruction CreateDeclareQword(byte[] data)
		{
			if (data == null)
			{
				ThrowHelper.ThrowArgumentNullException_data();
			}
			return Instruction.CreateDeclareQword(data, 0, data.Length);
		}

		// Token: 0x060020B8 RID: 8376 RVA: 0x0006B640 File Offset: 0x00069840
		public static Instruction CreateDeclareQword(byte[] data, int index, int length)
		{
			if (data == null)
			{
				ThrowHelper.ThrowArgumentNullException_data();
			}
			if (length - 1 > 15 || (length & 7) != 0)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException_length();
			}
			if ((ulong)index + (ulong)length > (ulong)data.Length)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException_index();
			}
			Instruction instruction = default(Instruction);
			instruction.Code = Code.DeclareQword;
			instruction.InternalDeclareDataCount = (uint)(length / 8);
			for (int i = 0; i < length; i += 8)
			{
				uint num = (uint)((int)data[index + i] | ((int)data[index + i + 1] << 8) | ((int)data[index + i + 2] << 16) | ((int)data[index + i + 3] << 24));
				uint num2 = (uint)((int)data[index + i + 4] | ((int)data[index + i + 5] << 8) | ((int)data[index + i + 6] << 16) | ((int)data[index + i + 7] << 24));
				instruction.SetDeclareQwordValue(i / 8, (ulong)num | ((ulong)num2 << 32));
			}
			return instruction;
		}

		// Token: 0x060020B9 RID: 8377 RVA: 0x0006B700 File Offset: 0x00069900
		[NullableContext(0)]
		public unsafe static Instruction CreateDeclareQword(global::System.ReadOnlySpan<ulong> data)
		{
			if (data.Length - 1 > 1)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException_data();
			}
			Instruction instruction = default(Instruction);
			instruction.Code = Code.DeclareQword;
			instruction.InternalDeclareDataCount = (uint)data.Length;
			for (int i = 0; i < data.Length; i++)
			{
				instruction.SetDeclareQwordValue(i, (ulong)(*data[i]));
			}
			return instruction;
		}

		// Token: 0x060020BA RID: 8378 RVA: 0x0006B760 File Offset: 0x00069960
		public static Instruction CreateDeclareQword(ulong[] data)
		{
			if (data == null)
			{
				ThrowHelper.ThrowArgumentNullException_data();
			}
			return Instruction.CreateDeclareQword(data, 0, data.Length);
		}

		// Token: 0x060020BB RID: 8379 RVA: 0x0006B774 File Offset: 0x00069974
		public static Instruction CreateDeclareQword(ulong[] data, int index, int length)
		{
			if (data == null)
			{
				ThrowHelper.ThrowArgumentNullException_data();
			}
			if (length - 1 > 1)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException_length();
			}
			if ((ulong)index + (ulong)length > (ulong)data.Length)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException_index();
			}
			Instruction instruction = default(Instruction);
			instruction.Code = Code.DeclareQword;
			instruction.InternalDeclareDataCount = (uint)length;
			for (int i = 0; i < length; i++)
			{
				instruction.SetDeclareQwordValue(i, data[index + i]);
			}
			return instruction;
		}

		// Token: 0x060020BC RID: 8380 RVA: 0x0006B7D6 File Offset: 0x000699D6
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool operator ==(in Instruction left, in Instruction right)
		{
			return Instruction.EqualsInternal(in left, in right);
		}

		// Token: 0x060020BD RID: 8381 RVA: 0x0006B7DF File Offset: 0x000699DF
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool operator !=(in Instruction left, in Instruction right)
		{
			return !Instruction.EqualsInternal(in left, in right);
		}

		// Token: 0x060020BE RID: 8382 RVA: 0x0006B7D6 File Offset: 0x000699D6
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public readonly bool Equals(in Instruction other)
		{
			return Instruction.EqualsInternal(in this, in other);
		}

		// Token: 0x060020BF RID: 8383 RVA: 0x0006B7EB File Offset: 0x000699EB
		readonly bool IEquatable<Instruction>.Equals(Instruction other)
		{
			return Instruction.EqualsInternal(in this, in other);
		}

		// Token: 0x060020C0 RID: 8384 RVA: 0x0006B7F8 File Offset: 0x000699F8
		private static bool EqualsInternal(in Instruction a, in Instruction b)
		{
			return a.memDispl == b.memDispl && ((a.flags1 ^ b.flags1) & 4294180863U) == 0U && a.immediate == b.immediate && a.code == b.code && a.memBaseReg == b.memBaseReg && a.memIndexReg == b.memIndexReg && a.reg0 == b.reg0 && a.reg1 == b.reg1 && a.reg2 == b.reg2 && a.reg3 == b.reg3 && a.opKind0 == b.opKind0 && a.opKind1 == b.opKind1 && a.opKind2 == b.opKind2 && a.opKind3 == b.opKind3 && a.scale == b.scale && a.displSize == b.displSize && a.pad == b.pad;
		}

		// Token: 0x060020C1 RID: 8385 RVA: 0x0006B914 File Offset: 0x00069B14
		public override readonly int GetHashCode()
		{
			return (int)((uint)this.memDispl ^ (uint)(this.memDispl >> 32) ^ (this.flags1 & 4294180863U) ^ this.immediate ^ (uint)((uint)this.code << 8) ^ (uint)((uint)this.memBaseReg << 16) ^ (uint)((uint)this.memIndexReg << 24) ^ (uint)this.reg3 ^ (uint)((uint)this.reg2 << 8) ^ (uint)((uint)this.reg1 << 16) ^ (uint)((uint)this.reg0 << 24) ^ (uint)this.opKind3 ^ (uint)((uint)this.opKind2 << 8) ^ (uint)((uint)this.opKind1 << 16) ^ (uint)((uint)this.opKind0 << 24) ^ (uint)this.scale ^ (uint)((uint)this.displSize << 8) ^ (uint)((uint)this.pad << 16));
		}

		// Token: 0x060020C2 RID: 8386 RVA: 0x0006B9C8 File Offset: 0x00069BC8
		[NullableContext(2)]
		public override readonly bool Equals(object obj)
		{
			if (obj is Instruction)
			{
				Instruction instruction = (Instruction)obj;
				return Instruction.EqualsInternal(in this, in instruction);
			}
			return false;
		}

		// Token: 0x060020C3 RID: 8387 RVA: 0x0006B9F0 File Offset: 0x00069BF0
		public static bool EqualsAllBits(in Instruction a, in Instruction b)
		{
			return a.nextRip == b.nextRip && a.memDispl == b.memDispl && a.flags1 == b.flags1 && a.immediate == b.immediate && a.code == b.code && a.memBaseReg == b.memBaseReg && a.memIndexReg == b.memIndexReg && a.reg0 == b.reg0 && a.reg1 == b.reg1 && a.reg2 == b.reg2 && a.reg3 == b.reg3 && a.opKind0 == b.opKind0 && a.opKind1 == b.opKind1 && a.opKind2 == b.opKind2 && a.opKind3 == b.opKind3 && a.scale == b.scale && a.displSize == b.displSize && a.len == b.len && a.pad == b.pad;
		}

		// Token: 0x1700074A RID: 1866
		// (get) Token: 0x060020C4 RID: 8388 RVA: 0x0006BB24 File Offset: 0x00069D24
		// (set) Token: 0x060020C5 RID: 8389 RVA: 0x0006BB35 File Offset: 0x00069D35
		public ushort IP16
		{
			readonly get
			{
				return (ushort)((uint)this.nextRip - (uint)this.Length);
			}
			set
			{
				this.nextRip = (ulong)((int)value + this.Length);
			}
		}

		// Token: 0x1700074B RID: 1867
		// (get) Token: 0x060020C6 RID: 8390 RVA: 0x0006BB46 File Offset: 0x00069D46
		// (set) Token: 0x060020C7 RID: 8391 RVA: 0x0006BB35 File Offset: 0x00069D35
		public uint IP32
		{
			readonly get
			{
				return (uint)this.nextRip - (uint)this.Length;
			}
			set
			{
				this.nextRip = (ulong)(value + (uint)this.Length);
			}
		}

		// Token: 0x1700074C RID: 1868
		// (get) Token: 0x060020C8 RID: 8392 RVA: 0x0006BB56 File Offset: 0x00069D56
		// (set) Token: 0x060020C9 RID: 8393 RVA: 0x0006BB66 File Offset: 0x00069D66
		public ulong IP
		{
			readonly get
			{
				return this.nextRip - (ulong)this.Length;
			}
			set
			{
				this.nextRip = value + (ulong)this.Length;
			}
		}

		// Token: 0x1700074D RID: 1869
		// (get) Token: 0x060020CA RID: 8394 RVA: 0x0006BB77 File Offset: 0x00069D77
		// (set) Token: 0x060020CB RID: 8395 RVA: 0x0006BB80 File Offset: 0x00069D80
		public ushort NextIP16
		{
			readonly get
			{
				return (ushort)this.nextRip;
			}
			set
			{
				this.nextRip = (ulong)value;
			}
		}

		// Token: 0x1700074E RID: 1870
		// (get) Token: 0x060020CC RID: 8396 RVA: 0x0006BB8A File Offset: 0x00069D8A
		// (set) Token: 0x060020CD RID: 8397 RVA: 0x0006BB80 File Offset: 0x00069D80
		public uint NextIP32
		{
			readonly get
			{
				return (uint)this.nextRip;
			}
			set
			{
				this.nextRip = (ulong)value;
			}
		}

		// Token: 0x1700074F RID: 1871
		// (get) Token: 0x060020CE RID: 8398 RVA: 0x0006BB93 File Offset: 0x00069D93
		// (set) Token: 0x060020CF RID: 8399 RVA: 0x0006BB9B File Offset: 0x00069D9B
		public ulong NextIP
		{
			readonly get
			{
				return this.nextRip;
			}
			set
			{
				this.nextRip = value;
			}
		}

		// Token: 0x17000750 RID: 1872
		// (get) Token: 0x060020D0 RID: 8400 RVA: 0x0006BBA4 File Offset: 0x00069DA4
		// (set) Token: 0x060020D1 RID: 8401 RVA: 0x0006BBB1 File Offset: 0x00069DB1
		public CodeSize CodeSize
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			readonly get
			{
				return (CodeSize)((this.flags1 >> 18) & 3U);
			}
			set
			{
				this.flags1 = (this.flags1 & 4294180863U) | (uint)((uint)(value & CodeSize.Code64) << 18);
			}
		}

		// Token: 0x17000751 RID: 1873
		// (set) Token: 0x060020D2 RID: 8402 RVA: 0x0006BBCC File Offset: 0x00069DCC
		internal CodeSize InternalCodeSize
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			set
			{
				this.flags1 |= (uint)((uint)value << 18);
			}
		}

		// Token: 0x17000752 RID: 1874
		// (get) Token: 0x060020D3 RID: 8403 RVA: 0x0006BBDF File Offset: 0x00069DDF
		public readonly bool IsInvalid
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return this.code == 0;
			}
		}

		// Token: 0x17000753 RID: 1875
		// (get) Token: 0x060020D4 RID: 8404 RVA: 0x0006BBEA File Offset: 0x00069DEA
		// (set) Token: 0x060020D5 RID: 8405 RVA: 0x0006BBF2 File Offset: 0x00069DF2
		public Code Code
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			readonly get
			{
				return (Code)this.code;
			}
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			set
			{
				if (value >= (Code)4936)
				{
					ThrowHelper.ThrowArgumentOutOfRangeException_value();
				}
				this.code = (ushort)value;
			}
		}

		// Token: 0x060020D6 RID: 8406 RVA: 0x0006BC09 File Offset: 0x00069E09
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal void InternalSetCodeNoCheck(Code code)
		{
			this.code = (ushort)code;
		}

		// Token: 0x17000754 RID: 1876
		// (get) Token: 0x060020D7 RID: 8407 RVA: 0x0006BC13 File Offset: 0x00069E13
		public readonly Mnemonic Mnemonic
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return this.Code.Mnemonic();
			}
		}

		// Token: 0x17000755 RID: 1877
		// (get) Token: 0x060020D8 RID: 8408 RVA: 0x0006BC20 File Offset: 0x00069E20
		public unsafe readonly int OpCount
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return (int)(*InstructionOpCounts.OpCount[(int)this.code]);
			}
		}

		// Token: 0x17000756 RID: 1878
		// (get) Token: 0x060020D9 RID: 8409 RVA: 0x0006BC41 File Offset: 0x00069E41
		// (set) Token: 0x060020DA RID: 8410 RVA: 0x0006BC49 File Offset: 0x00069E49
		public int Length
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			readonly get
			{
				return (int)this.len;
			}
			set
			{
				this.len = (byte)value;
			}
		}

		// Token: 0x17000757 RID: 1879
		// (get) Token: 0x060020DB RID: 8411 RVA: 0x0006BC53 File Offset: 0x00069E53
		internal readonly bool Internal_HasRepeOrRepnePrefix
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return (this.flags1 & 1610612736U) > 0U;
			}
		}

		// Token: 0x17000758 RID: 1880
		// (get) Token: 0x060020DC RID: 8412 RVA: 0x0006BC64 File Offset: 0x00069E64
		internal readonly uint HasAnyOf_Lock_Rep_Repne_Prefix
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return this.flags1 & 3758096384U;
			}
		}

		// Token: 0x060020DD RID: 8413 RVA: 0x0006BC72 File Offset: 0x00069E72
		private readonly bool IsXacquireInstr()
		{
			if (this.Op0Kind != OpKind.Memory)
			{
				return false;
			}
			if (this.HasLockPrefix)
			{
				return this.Code != Code.Cmpxchg16b_m128;
			}
			return this.Mnemonic == Mnemonic.Xchg;
		}

		// Token: 0x060020DE RID: 8414 RVA: 0x0006BCA8 File Offset: 0x00069EA8
		private readonly bool IsXreleaseInstr()
		{
			if (this.Op0Kind != OpKind.Memory)
			{
				return false;
			}
			if (this.HasLockPrefix)
			{
				return this.Code != Code.Cmpxchg16b_m128;
			}
			Code code = this.Code;
			return code - Code.Xchg_rm8_r8 <= 7 || code == Code.Mov_rm8_imm8 || code - Code.Mov_rm16_imm16 <= 2;
		}

		// Token: 0x17000759 RID: 1881
		// (get) Token: 0x060020DF RID: 8415 RVA: 0x0006BD00 File Offset: 0x00069F00
		// (set) Token: 0x060020E0 RID: 8416 RVA: 0x0006BD18 File Offset: 0x00069F18
		public bool HasXacquirePrefix
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			readonly get
			{
				return (this.flags1 & 1073741824U) != 0U && this.IsXacquireInstr();
			}
			set
			{
				if (value)
				{
					this.flags1 |= 1073741824U;
					return;
				}
				this.flags1 &= 3221225471U;
			}
		}

		// Token: 0x060020E1 RID: 8417 RVA: 0x0006BD42 File Offset: 0x00069F42
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal void InternalSetHasXacquirePrefix()
		{
			this.flags1 |= 1073741824U;
		}

		// Token: 0x1700075A RID: 1882
		// (get) Token: 0x060020E2 RID: 8418 RVA: 0x0006BD56 File Offset: 0x00069F56
		// (set) Token: 0x060020E3 RID: 8419 RVA: 0x0006BD6E File Offset: 0x00069F6E
		public bool HasXreleasePrefix
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			readonly get
			{
				return (this.flags1 & 536870912U) != 0U && this.IsXreleaseInstr();
			}
			set
			{
				if (value)
				{
					this.flags1 |= 536870912U;
					return;
				}
				this.flags1 &= 3758096383U;
			}
		}

		// Token: 0x060020E4 RID: 8420 RVA: 0x0006BD98 File Offset: 0x00069F98
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal void InternalSetHasXreleasePrefix()
		{
			this.flags1 |= 536870912U;
		}

		// Token: 0x1700075B RID: 1883
		// (get) Token: 0x060020E5 RID: 8421 RVA: 0x0006BDAC File Offset: 0x00069FAC
		// (set) Token: 0x060020E6 RID: 8422 RVA: 0x0006BD6E File Offset: 0x00069F6E
		public bool HasRepPrefix
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			readonly get
			{
				return (this.flags1 & 536870912U) > 0U;
			}
			set
			{
				if (value)
				{
					this.flags1 |= 536870912U;
					return;
				}
				this.flags1 &= 3758096383U;
			}
		}

		// Token: 0x1700075C RID: 1884
		// (get) Token: 0x060020E7 RID: 8423 RVA: 0x0006BDAC File Offset: 0x00069FAC
		// (set) Token: 0x060020E8 RID: 8424 RVA: 0x0006BD6E File Offset: 0x00069F6E
		public bool HasRepePrefix
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			readonly get
			{
				return (this.flags1 & 536870912U) > 0U;
			}
			set
			{
				if (value)
				{
					this.flags1 |= 536870912U;
					return;
				}
				this.flags1 &= 3758096383U;
			}
		}

		// Token: 0x060020E9 RID: 8425 RVA: 0x0006BDBD File Offset: 0x00069FBD
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal void InternalSetHasRepePrefix()
		{
			this.flags1 = (this.flags1 & 3221225471U) | 536870912U;
		}

		// Token: 0x060020EA RID: 8426 RVA: 0x0006BDD7 File Offset: 0x00069FD7
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal void InternalClearHasRepePrefix()
		{
			this.flags1 &= 3758096383U;
		}

		// Token: 0x060020EB RID: 8427 RVA: 0x0006BDEB File Offset: 0x00069FEB
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal void InternalClearHasRepeRepnePrefix()
		{
			this.flags1 &= 2684354559U;
		}

		// Token: 0x1700075D RID: 1885
		// (get) Token: 0x060020EC RID: 8428 RVA: 0x0006BDFF File Offset: 0x00069FFF
		// (set) Token: 0x060020ED RID: 8429 RVA: 0x0006BD18 File Offset: 0x00069F18
		public bool HasRepnePrefix
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			readonly get
			{
				return (this.flags1 & 1073741824U) > 0U;
			}
			set
			{
				if (value)
				{
					this.flags1 |= 1073741824U;
					return;
				}
				this.flags1 &= 3221225471U;
			}
		}

		// Token: 0x060020EE RID: 8430 RVA: 0x0006BE10 File Offset: 0x0006A010
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal void InternalSetHasRepnePrefix()
		{
			this.flags1 = (this.flags1 & 3758096383U) | 1073741824U;
		}

		// Token: 0x060020EF RID: 8431 RVA: 0x0006BE2A File Offset: 0x0006A02A
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal void InternalClearHasRepnePrefix()
		{
			this.flags1 &= 3221225471U;
		}

		// Token: 0x1700075E RID: 1886
		// (get) Token: 0x060020F0 RID: 8432 RVA: 0x0006BE3E File Offset: 0x0006A03E
		// (set) Token: 0x060020F1 RID: 8433 RVA: 0x0006BE4F File Offset: 0x0006A04F
		public bool HasLockPrefix
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			readonly get
			{
				return (this.flags1 & 2147483648U) > 0U;
			}
			set
			{
				if (value)
				{
					this.flags1 |= 2147483648U;
					return;
				}
				this.flags1 &= 2147483647U;
			}
		}

		// Token: 0x060020F2 RID: 8434 RVA: 0x0006BE79 File Offset: 0x0006A079
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal void InternalSetHasLockPrefix()
		{
			this.flags1 |= 2147483648U;
		}

		// Token: 0x060020F3 RID: 8435 RVA: 0x0006BE8D File Offset: 0x0006A08D
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal void InternalClearHasLockPrefix()
		{
			this.flags1 &= 2147483647U;
		}

		// Token: 0x1700075F RID: 1887
		// (get) Token: 0x060020F4 RID: 8436 RVA: 0x0006BEA1 File Offset: 0x0006A0A1
		// (set) Token: 0x060020F5 RID: 8437 RVA: 0x0006BEA9 File Offset: 0x0006A0A9
		public OpKind Op0Kind
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			readonly get
			{
				return (OpKind)this.opKind0;
			}
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			set
			{
				this.opKind0 = (byte)value;
			}
		}

		// Token: 0x17000760 RID: 1888
		// (get) Token: 0x060020F6 RID: 8438 RVA: 0x0006BEB3 File Offset: 0x0006A0B3
		internal readonly bool Internal_Op0IsNotReg_or_Op1IsNotReg
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return (this.opKind0 | this.opKind1) > 0;
			}
		}

		// Token: 0x17000761 RID: 1889
		// (get) Token: 0x060020F7 RID: 8439 RVA: 0x0006BEC5 File Offset: 0x0006A0C5
		// (set) Token: 0x060020F8 RID: 8440 RVA: 0x0006BECD File Offset: 0x0006A0CD
		public OpKind Op1Kind
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			readonly get
			{
				return (OpKind)this.opKind1;
			}
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			set
			{
				this.opKind1 = (byte)value;
			}
		}

		// Token: 0x17000762 RID: 1890
		// (get) Token: 0x060020F9 RID: 8441 RVA: 0x0006BED7 File Offset: 0x0006A0D7
		// (set) Token: 0x060020FA RID: 8442 RVA: 0x0006BEDF File Offset: 0x0006A0DF
		public OpKind Op2Kind
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			readonly get
			{
				return (OpKind)this.opKind2;
			}
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			set
			{
				this.opKind2 = (byte)value;
			}
		}

		// Token: 0x17000763 RID: 1891
		// (get) Token: 0x060020FB RID: 8443 RVA: 0x0006BEE9 File Offset: 0x0006A0E9
		// (set) Token: 0x060020FC RID: 8444 RVA: 0x0006BEF1 File Offset: 0x0006A0F1
		public OpKind Op3Kind
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			readonly get
			{
				return (OpKind)this.opKind3;
			}
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			set
			{
				this.opKind3 = (byte)value;
			}
		}

		// Token: 0x17000764 RID: 1892
		// (get) Token: 0x060020FD RID: 8445 RVA: 0x0003E1AB File Offset: 0x0003C3AB
		// (set) Token: 0x060020FE RID: 8446 RVA: 0x0006BEFB File Offset: 0x0006A0FB
		public OpKind Op4Kind
		{
			readonly get
			{
				return OpKind.Immediate8;
			}
			set
			{
				if (value != OpKind.Immediate8)
				{
					ThrowHelper.ThrowArgumentOutOfRangeException_value();
				}
			}
		}

		// Token: 0x060020FF RID: 8447 RVA: 0x0006BF08 File Offset: 0x0006A108
		public readonly OpKind GetOpKind(int operand)
		{
			switch (operand)
			{
			case 0:
				return this.Op0Kind;
			case 1:
				return this.Op1Kind;
			case 2:
				return this.Op2Kind;
			case 3:
				return this.Op3Kind;
			case 4:
				return this.Op4Kind;
			default:
				ThrowHelper.ThrowArgumentOutOfRangeException_operand();
				return OpKind.Register;
			}
		}

		// Token: 0x06002100 RID: 8448 RVA: 0x0006BF5C File Offset: 0x0006A15C
		public readonly bool HasOpKind(OpKind opKind)
		{
			for (int i = 0; i < this.OpCount; i++)
			{
				if (this.GetOpKind(i) == opKind)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06002101 RID: 8449 RVA: 0x0006BF88 File Offset: 0x0006A188
		public void SetOpKind(int operand, OpKind opKind)
		{
			switch (operand)
			{
			case 0:
				this.Op0Kind = opKind;
				return;
			case 1:
				this.Op1Kind = opKind;
				return;
			case 2:
				this.Op2Kind = opKind;
				return;
			case 3:
				this.Op3Kind = opKind;
				return;
			case 4:
				this.Op4Kind = opKind;
				return;
			default:
				ThrowHelper.ThrowArgumentOutOfRangeException_operand();
				return;
			}
		}

		// Token: 0x17000765 RID: 1893
		// (get) Token: 0x06002102 RID: 8450 RVA: 0x0006BFDE File Offset: 0x0006A1DE
		public readonly bool HasSegmentPrefix
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return ((this.flags1 >> 5) & 7U) - 1U < 6U;
			}
		}

		// Token: 0x17000766 RID: 1894
		// (get) Token: 0x06002103 RID: 8451 RVA: 0x0006BFF0 File Offset: 0x0006A1F0
		// (set) Token: 0x06002104 RID: 8452 RVA: 0x0006C014 File Offset: 0x0006A214
		public Register SegmentPrefix
		{
			readonly get
			{
				uint num = ((this.flags1 >> 5) & 7U) - 1U;
				if (num >= 6U)
				{
					return Register.None;
				}
				return Register.ES + (int)num;
			}
			set
			{
				uint num;
				if (value == Register.None)
				{
					num = 0U;
				}
				else
				{
					num = (uint)((value - Register.ES + 1) & 7);
				}
				this.flags1 = (this.flags1 & 4294967071U) | (num << 5);
			}
		}

		// Token: 0x17000767 RID: 1895
		// (get) Token: 0x06002105 RID: 8453 RVA: 0x0006C048 File Offset: 0x0006A248
		public readonly Register MemorySegment
		{
			get
			{
				Register segmentPrefix = this.SegmentPrefix;
				if (segmentPrefix != Register.None)
				{
					return segmentPrefix;
				}
				Register memoryBase = this.MemoryBase;
				if (memoryBase == Register.BP || memoryBase == Register.EBP || memoryBase == Register.ESP || memoryBase == Register.RBP || memoryBase == Register.RSP)
				{
					return Register.SS;
				}
				return Register.DS;
			}
		}

		// Token: 0x17000768 RID: 1896
		// (get) Token: 0x06002106 RID: 8454 RVA: 0x0006C088 File Offset: 0x0006A288
		// (set) Token: 0x06002107 RID: 8455 RVA: 0x0006C0C8 File Offset: 0x0006A2C8
		public int MemoryDisplSize
		{
			readonly get
			{
				int num;
				switch (this.displSize)
				{
				case 0:
					num = 0;
					break;
				case 1:
					num = 1;
					break;
				case 2:
					num = 2;
					break;
				case 3:
					num = 4;
					break;
				default:
					num = 8;
					break;
				}
				return num;
			}
			set
			{
				byte b;
				switch (value)
				{
				case 0:
					b = 0;
					goto IL_002E;
				case 1:
					b = 1;
					goto IL_002E;
				case 2:
					b = 2;
					goto IL_002E;
				case 4:
					b = 3;
					goto IL_002E;
				}
				b = 4;
				IL_002E:
				this.displSize = b;
			}
		}

		// Token: 0x06002108 RID: 8456 RVA: 0x0006C10A File Offset: 0x0006A30A
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal void InternalSetMemoryDisplSize(uint scale)
		{
			this.displSize = (byte)scale;
		}

		// Token: 0x17000769 RID: 1897
		// (get) Token: 0x06002109 RID: 8457 RVA: 0x0006C114 File Offset: 0x0006A314
		// (set) Token: 0x0600210A RID: 8458 RVA: 0x0006C125 File Offset: 0x0006A325
		public bool IsBroadcast
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			readonly get
			{
				return (this.flags1 & 67108864U) > 0U;
			}
			set
			{
				if (value)
				{
					this.flags1 |= 67108864U;
					return;
				}
				this.flags1 &= 4227858431U;
			}
		}

		// Token: 0x0600210B RID: 8459 RVA: 0x0006C14F File Offset: 0x0006A34F
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal void InternalSetIsBroadcast()
		{
			this.flags1 |= 67108864U;
		}

		// Token: 0x1700076A RID: 1898
		// (get) Token: 0x0600210C RID: 8460 RVA: 0x0006C164 File Offset: 0x0006A364
		public unsafe readonly MemorySize MemorySize
		{
			get
			{
				int num = (int)this.Code;
				if (this.IsBroadcast)
				{
					return (MemorySize)(*InstructionMemorySizes.SizesBcst[num]);
				}
				return (MemorySize)(*InstructionMemorySizes.SizesNormal[num]);
			}
		}

		// Token: 0x1700076B RID: 1899
		// (get) Token: 0x0600210D RID: 8461 RVA: 0x0006C19F File Offset: 0x0006A39F
		// (set) Token: 0x0600210E RID: 8462 RVA: 0x0006C1AC File Offset: 0x0006A3AC
		public int MemoryIndexScale
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			readonly get
			{
				return 1 << (int)this.scale;
			}
			set
			{
				if (value == 1)
				{
					this.scale = 0;
					return;
				}
				if (value == 2)
				{
					this.scale = 1;
					return;
				}
				if (value == 4)
				{
					this.scale = 2;
					return;
				}
				this.scale = 3;
			}
		}

		// Token: 0x1700076C RID: 1900
		// (get) Token: 0x0600210F RID: 8463 RVA: 0x0006C1D9 File Offset: 0x0006A3D9
		// (set) Token: 0x06002110 RID: 8464 RVA: 0x0006C1E1 File Offset: 0x0006A3E1
		internal int InternalMemoryIndexScale
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			readonly get
			{
				return (int)this.scale;
			}
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			set
			{
				this.scale = (byte)value;
			}
		}

		// Token: 0x1700076D RID: 1901
		// (get) Token: 0x06002111 RID: 8465 RVA: 0x0006C1EB File Offset: 0x0006A3EB
		// (set) Token: 0x06002112 RID: 8466 RVA: 0x0006C1F4 File Offset: 0x0006A3F4
		public uint MemoryDisplacement32
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			readonly get
			{
				return (uint)this.memDispl;
			}
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			set
			{
				this.memDispl = (ulong)value;
			}
		}

		// Token: 0x1700076E RID: 1902
		// (get) Token: 0x06002113 RID: 8467 RVA: 0x0006C1FE File Offset: 0x0006A3FE
		// (set) Token: 0x06002114 RID: 8468 RVA: 0x0006C206 File Offset: 0x0006A406
		public ulong MemoryDisplacement64
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			readonly get
			{
				return this.memDispl;
			}
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			set
			{
				this.memDispl = value;
			}
		}

		// Token: 0x06002115 RID: 8469 RVA: 0x0006C210 File Offset: 0x0006A410
		public readonly ulong GetImmediate(int operand)
		{
			ulong num;
			switch (this.GetOpKind(operand))
			{
			case OpKind.Immediate8:
				num = (ulong)this.Immediate8;
				break;
			case OpKind.Immediate8_2nd:
				num = (ulong)this.Immediate8_2nd;
				break;
			case OpKind.Immediate16:
				num = (ulong)this.Immediate16;
				break;
			case OpKind.Immediate32:
				num = (ulong)this.Immediate32;
				break;
			case OpKind.Immediate64:
				num = this.Immediate64;
				break;
			case OpKind.Immediate8to16:
				num = (ulong)((long)this.Immediate8to16);
				break;
			case OpKind.Immediate8to32:
				num = (ulong)((long)this.Immediate8to32);
				break;
			case OpKind.Immediate8to64:
				num = (ulong)this.Immediate8to64;
				break;
			case OpKind.Immediate32to64:
				num = (ulong)this.Immediate32to64;
				break;
			default:
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(29, 1);
				defaultInterpolatedStringHandler.AppendLiteral("Op");
				defaultInterpolatedStringHandler.AppendFormatted<int>(operand);
				defaultInterpolatedStringHandler.AppendLiteral(" isn't an immediate operand");
				throw new ArgumentException(defaultInterpolatedStringHandler.ToStringAndClear(), "operand");
			}
			}
			return num;
		}

		// Token: 0x06002116 RID: 8470 RVA: 0x0006C2EA File Offset: 0x0006A4EA
		public void SetImmediate(int operand, int immediate)
		{
			this.SetImmediate(operand, (ulong)((long)immediate));
		}

		// Token: 0x06002117 RID: 8471 RVA: 0x0006C2F5 File Offset: 0x0006A4F5
		public void SetImmediate(int operand, uint immediate)
		{
			this.SetImmediate(operand, (ulong)immediate);
		}

		// Token: 0x06002118 RID: 8472 RVA: 0x0006C300 File Offset: 0x0006A500
		public void SetImmediate(int operand, long immediate)
		{
			this.SetImmediate(operand, (ulong)immediate);
		}

		// Token: 0x06002119 RID: 8473 RVA: 0x0006C30C File Offset: 0x0006A50C
		public void SetImmediate(int operand, ulong immediate)
		{
			switch (this.GetOpKind(operand))
			{
			case OpKind.Immediate8:
				this.Immediate8 = (byte)immediate;
				return;
			case OpKind.Immediate8_2nd:
				this.Immediate8_2nd = (byte)immediate;
				return;
			case OpKind.Immediate16:
				this.Immediate16 = (ushort)immediate;
				return;
			case OpKind.Immediate32:
				this.Immediate32 = (uint)immediate;
				return;
			case OpKind.Immediate64:
				this.Immediate64 = immediate;
				return;
			case OpKind.Immediate8to16:
				this.Immediate8to16 = (short)immediate;
				return;
			case OpKind.Immediate8to32:
				this.Immediate8to32 = (int)immediate;
				return;
			case OpKind.Immediate8to64:
				this.Immediate8to64 = (long)immediate;
				return;
			case OpKind.Immediate32to64:
				this.Immediate32to64 = (long)immediate;
				return;
			default:
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(29, 1);
				defaultInterpolatedStringHandler.AppendLiteral("Op");
				defaultInterpolatedStringHandler.AppendFormatted<int>(operand);
				defaultInterpolatedStringHandler.AppendLiteral(" isn't an immediate operand");
				throw new ArgumentException(defaultInterpolatedStringHandler.ToStringAndClear(), "operand");
			}
			}
		}

		// Token: 0x1700076F RID: 1903
		// (get) Token: 0x0600211A RID: 8474 RVA: 0x0006C3D8 File Offset: 0x0006A5D8
		// (set) Token: 0x0600211B RID: 8475 RVA: 0x0006C3E1 File Offset: 0x0006A5E1
		public byte Immediate8
		{
			readonly get
			{
				return (byte)this.immediate;
			}
			set
			{
				this.immediate = (uint)value;
			}
		}

		// Token: 0x17000770 RID: 1904
		// (set) Token: 0x0600211C RID: 8476 RVA: 0x0006C3E1 File Offset: 0x0006A5E1
		internal uint InternalImmediate8
		{
			set
			{
				this.immediate = value;
			}
		}

		// Token: 0x17000771 RID: 1905
		// (get) Token: 0x0600211D RID: 8477 RVA: 0x0006C3EA File Offset: 0x0006A5EA
		// (set) Token: 0x0600211E RID: 8478 RVA: 0x0006C1F4 File Offset: 0x0006A3F4
		public byte Immediate8_2nd
		{
			readonly get
			{
				return (byte)this.memDispl;
			}
			set
			{
				this.memDispl = (ulong)value;
			}
		}

		// Token: 0x17000772 RID: 1906
		// (set) Token: 0x0600211F RID: 8479 RVA: 0x0006C1F4 File Offset: 0x0006A3F4
		internal uint InternalImmediate8_2nd
		{
			set
			{
				this.memDispl = (ulong)value;
			}
		}

		// Token: 0x17000773 RID: 1907
		// (get) Token: 0x06002120 RID: 8480 RVA: 0x0006C3F3 File Offset: 0x0006A5F3
		// (set) Token: 0x06002121 RID: 8481 RVA: 0x0006C3E1 File Offset: 0x0006A5E1
		public ushort Immediate16
		{
			readonly get
			{
				return (ushort)this.immediate;
			}
			set
			{
				this.immediate = (uint)value;
			}
		}

		// Token: 0x17000774 RID: 1908
		// (set) Token: 0x06002122 RID: 8482 RVA: 0x0006C3E1 File Offset: 0x0006A5E1
		internal uint InternalImmediate16
		{
			set
			{
				this.immediate = value;
			}
		}

		// Token: 0x17000775 RID: 1909
		// (get) Token: 0x06002123 RID: 8483 RVA: 0x0006C3FC File Offset: 0x0006A5FC
		// (set) Token: 0x06002124 RID: 8484 RVA: 0x0006C3E1 File Offset: 0x0006A5E1
		public uint Immediate32
		{
			readonly get
			{
				return this.immediate;
			}
			set
			{
				this.immediate = value;
			}
		}

		// Token: 0x17000776 RID: 1910
		// (get) Token: 0x06002125 RID: 8485 RVA: 0x0006C404 File Offset: 0x0006A604
		// (set) Token: 0x06002126 RID: 8486 RVA: 0x0006C417 File Offset: 0x0006A617
		public ulong Immediate64
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			readonly get
			{
				return (this.memDispl << 32) | (ulong)this.immediate;
			}
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			set
			{
				this.immediate = (uint)value;
				this.memDispl = (ulong)((uint)(value >> 32));
			}
		}

		// Token: 0x17000777 RID: 1911
		// (set) Token: 0x06002127 RID: 8487 RVA: 0x0006C3E1 File Offset: 0x0006A5E1
		internal uint InternalImmediate64_lo
		{
			set
			{
				this.immediate = value;
			}
		}

		// Token: 0x17000778 RID: 1912
		// (set) Token: 0x06002128 RID: 8488 RVA: 0x0006C1F4 File Offset: 0x0006A3F4
		internal uint InternalImmediate64_hi
		{
			set
			{
				this.memDispl = (ulong)value;
			}
		}

		// Token: 0x17000779 RID: 1913
		// (get) Token: 0x06002129 RID: 8489 RVA: 0x0006C42D File Offset: 0x0006A62D
		// (set) Token: 0x0600212A RID: 8490 RVA: 0x0006C436 File Offset: 0x0006A636
		public short Immediate8to16
		{
			readonly get
			{
				return (short)((sbyte)this.immediate);
			}
			set
			{
				this.immediate = (uint)((sbyte)value);
			}
		}

		// Token: 0x1700077A RID: 1914
		// (get) Token: 0x0600212B RID: 8491 RVA: 0x0006C42D File Offset: 0x0006A62D
		// (set) Token: 0x0600212C RID: 8492 RVA: 0x0006C436 File Offset: 0x0006A636
		public int Immediate8to32
		{
			readonly get
			{
				return (int)((sbyte)this.immediate);
			}
			set
			{
				this.immediate = (uint)((sbyte)value);
			}
		}

		// Token: 0x1700077B RID: 1915
		// (get) Token: 0x0600212D RID: 8493 RVA: 0x0006C440 File Offset: 0x0006A640
		// (set) Token: 0x0600212E RID: 8494 RVA: 0x0006C436 File Offset: 0x0006A636
		public long Immediate8to64
		{
			readonly get
			{
				return (long)((sbyte)this.immediate);
			}
			set
			{
				this.immediate = (uint)((sbyte)value);
			}
		}

		// Token: 0x1700077C RID: 1916
		// (get) Token: 0x0600212F RID: 8495 RVA: 0x0006C44A File Offset: 0x0006A64A
		// (set) Token: 0x06002130 RID: 8496 RVA: 0x0006C453 File Offset: 0x0006A653
		public long Immediate32to64
		{
			readonly get
			{
				return (long)this.immediate;
			}
			set
			{
				this.immediate = (uint)value;
			}
		}

		// Token: 0x1700077D RID: 1917
		// (get) Token: 0x06002131 RID: 8497 RVA: 0x0006C45D File Offset: 0x0006A65D
		// (set) Token: 0x06002132 RID: 8498 RVA: 0x0006C1F4 File Offset: 0x0006A3F4
		public ushort NearBranch16
		{
			readonly get
			{
				return (ushort)this.memDispl;
			}
			set
			{
				this.memDispl = (ulong)value;
			}
		}

		// Token: 0x1700077E RID: 1918
		// (set) Token: 0x06002133 RID: 8499 RVA: 0x0006C1F4 File Offset: 0x0006A3F4
		internal uint InternalNearBranch16
		{
			set
			{
				this.memDispl = (ulong)value;
			}
		}

		// Token: 0x1700077F RID: 1919
		// (get) Token: 0x06002134 RID: 8500 RVA: 0x0006C1EB File Offset: 0x0006A3EB
		// (set) Token: 0x06002135 RID: 8501 RVA: 0x0006C1F4 File Offset: 0x0006A3F4
		public uint NearBranch32
		{
			readonly get
			{
				return (uint)this.memDispl;
			}
			set
			{
				this.memDispl = (ulong)value;
			}
		}

		// Token: 0x17000780 RID: 1920
		// (get) Token: 0x06002136 RID: 8502 RVA: 0x0006C1FE File Offset: 0x0006A3FE
		// (set) Token: 0x06002137 RID: 8503 RVA: 0x0006C206 File Offset: 0x0006A406
		public ulong NearBranch64
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			readonly get
			{
				return this.memDispl;
			}
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			set
			{
				this.memDispl = value;
			}
		}

		// Token: 0x17000781 RID: 1921
		// (get) Token: 0x06002138 RID: 8504 RVA: 0x0006C468 File Offset: 0x0006A668
		public readonly ulong NearBranchTarget
		{
			get
			{
				ulong num;
				switch (this.Op0Kind)
				{
				case OpKind.NearBranch16:
					num = (ulong)this.NearBranch16;
					break;
				case OpKind.NearBranch32:
					num = (ulong)this.NearBranch32;
					break;
				case OpKind.NearBranch64:
					num = this.NearBranch64;
					break;
				default:
					num = 0UL;
					break;
				}
				return num;
			}
		}

		// Token: 0x17000782 RID: 1922
		// (get) Token: 0x06002139 RID: 8505 RVA: 0x0006C3F3 File Offset: 0x0006A5F3
		// (set) Token: 0x0600213A RID: 8506 RVA: 0x0006C3E1 File Offset: 0x0006A5E1
		public ushort FarBranch16
		{
			readonly get
			{
				return (ushort)this.immediate;
			}
			set
			{
				this.immediate = (uint)value;
			}
		}

		// Token: 0x17000783 RID: 1923
		// (set) Token: 0x0600213B RID: 8507 RVA: 0x0006C3E1 File Offset: 0x0006A5E1
		internal uint InternalFarBranch16
		{
			set
			{
				this.immediate = value;
			}
		}

		// Token: 0x17000784 RID: 1924
		// (get) Token: 0x0600213C RID: 8508 RVA: 0x0006C3FC File Offset: 0x0006A5FC
		// (set) Token: 0x0600213D RID: 8509 RVA: 0x0006C3E1 File Offset: 0x0006A5E1
		public uint FarBranch32
		{
			readonly get
			{
				return this.immediate;
			}
			set
			{
				this.immediate = value;
			}
		}

		// Token: 0x17000785 RID: 1925
		// (get) Token: 0x0600213E RID: 8510 RVA: 0x0006C45D File Offset: 0x0006A65D
		// (set) Token: 0x0600213F RID: 8511 RVA: 0x0006C1F4 File Offset: 0x0006A3F4
		public ushort FarBranchSelector
		{
			readonly get
			{
				return (ushort)this.memDispl;
			}
			set
			{
				this.memDispl = (ulong)value;
			}
		}

		// Token: 0x17000786 RID: 1926
		// (set) Token: 0x06002140 RID: 8512 RVA: 0x0006C1F4 File Offset: 0x0006A3F4
		internal uint InternalFarBranchSelector
		{
			set
			{
				this.memDispl = (ulong)value;
			}
		}

		// Token: 0x17000787 RID: 1927
		// (get) Token: 0x06002141 RID: 8513 RVA: 0x0006C4B3 File Offset: 0x0006A6B3
		// (set) Token: 0x06002142 RID: 8514 RVA: 0x0006C4BB File Offset: 0x0006A6BB
		public Register MemoryBase
		{
			readonly get
			{
				return (Register)this.memBaseReg;
			}
			set
			{
				this.memBaseReg = (byte)value;
			}
		}

		// Token: 0x17000788 RID: 1928
		// (set) Token: 0x06002143 RID: 8515 RVA: 0x0006C4BB File Offset: 0x0006A6BB
		internal Register InternalMemoryBase
		{
			set
			{
				this.memBaseReg = (byte)value;
			}
		}

		// Token: 0x17000789 RID: 1929
		// (get) Token: 0x06002144 RID: 8516 RVA: 0x0006C4C5 File Offset: 0x0006A6C5
		// (set) Token: 0x06002145 RID: 8517 RVA: 0x0006C4CD File Offset: 0x0006A6CD
		public Register MemoryIndex
		{
			readonly get
			{
				return (Register)this.memIndexReg;
			}
			set
			{
				this.memIndexReg = (byte)value;
			}
		}

		// Token: 0x1700078A RID: 1930
		// (set) Token: 0x06002146 RID: 8518 RVA: 0x0006C4CD File Offset: 0x0006A6CD
		internal Register InternalMemoryIndex
		{
			set
			{
				this.memIndexReg = (byte)value;
			}
		}

		// Token: 0x1700078B RID: 1931
		// (get) Token: 0x06002147 RID: 8519 RVA: 0x0006C4D7 File Offset: 0x0006A6D7
		// (set) Token: 0x06002148 RID: 8520 RVA: 0x0006C4DF File Offset: 0x0006A6DF
		public Register Op0Register
		{
			readonly get
			{
				return (Register)this.reg0;
			}
			set
			{
				this.reg0 = (byte)value;
			}
		}

		// Token: 0x1700078C RID: 1932
		// (set) Token: 0x06002149 RID: 8521 RVA: 0x0006C4DF File Offset: 0x0006A6DF
		internal Register InternalOp0Register
		{
			set
			{
				this.reg0 = (byte)value;
			}
		}

		// Token: 0x1700078D RID: 1933
		// (get) Token: 0x0600214A RID: 8522 RVA: 0x0006C4E9 File Offset: 0x0006A6E9
		// (set) Token: 0x0600214B RID: 8523 RVA: 0x0006C4F1 File Offset: 0x0006A6F1
		public Register Op1Register
		{
			readonly get
			{
				return (Register)this.reg1;
			}
			set
			{
				this.reg1 = (byte)value;
			}
		}

		// Token: 0x1700078E RID: 1934
		// (set) Token: 0x0600214C RID: 8524 RVA: 0x0006C4F1 File Offset: 0x0006A6F1
		internal Register InternalOp1Register
		{
			set
			{
				this.reg1 = (byte)value;
			}
		}

		// Token: 0x1700078F RID: 1935
		// (get) Token: 0x0600214D RID: 8525 RVA: 0x0006C4FB File Offset: 0x0006A6FB
		// (set) Token: 0x0600214E RID: 8526 RVA: 0x0006C503 File Offset: 0x0006A703
		public Register Op2Register
		{
			readonly get
			{
				return (Register)this.reg2;
			}
			set
			{
				this.reg2 = (byte)value;
			}
		}

		// Token: 0x17000790 RID: 1936
		// (set) Token: 0x0600214F RID: 8527 RVA: 0x0006C503 File Offset: 0x0006A703
		internal Register InternalOp2Register
		{
			set
			{
				this.reg2 = (byte)value;
			}
		}

		// Token: 0x17000791 RID: 1937
		// (get) Token: 0x06002150 RID: 8528 RVA: 0x0006C50D File Offset: 0x0006A70D
		// (set) Token: 0x06002151 RID: 8529 RVA: 0x0006C515 File Offset: 0x0006A715
		public Register Op3Register
		{
			readonly get
			{
				return (Register)this.reg3;
			}
			set
			{
				this.reg3 = (byte)value;
			}
		}

		// Token: 0x17000792 RID: 1938
		// (set) Token: 0x06002152 RID: 8530 RVA: 0x0006C515 File Offset: 0x0006A715
		internal Register InternalOp3Register
		{
			set
			{
				this.reg3 = (byte)value;
			}
		}

		// Token: 0x17000793 RID: 1939
		// (get) Token: 0x06002153 RID: 8531 RVA: 0x0001908C File Offset: 0x0001728C
		// (set) Token: 0x06002154 RID: 8532 RVA: 0x0006C51F File Offset: 0x0006A71F
		public Register Op4Register
		{
			readonly get
			{
				return Register.None;
			}
			set
			{
				if (value != Register.None)
				{
					ThrowHelper.ThrowArgumentOutOfRangeException_value();
				}
			}
		}

		// Token: 0x06002155 RID: 8533 RVA: 0x0006C52C File Offset: 0x0006A72C
		public readonly Register GetOpRegister(int operand)
		{
			switch (operand)
			{
			case 0:
				return this.Op0Register;
			case 1:
				return this.Op1Register;
			case 2:
				return this.Op2Register;
			case 3:
				return this.Op3Register;
			case 4:
				return this.Op4Register;
			default:
				ThrowHelper.ThrowArgumentOutOfRangeException_operand();
				return Register.None;
			}
		}

		// Token: 0x06002156 RID: 8534 RVA: 0x0006C580 File Offset: 0x0006A780
		public void SetOpRegister(int operand, Register register)
		{
			switch (operand)
			{
			case 0:
				this.Op0Register = register;
				return;
			case 1:
				this.Op1Register = register;
				return;
			case 2:
				this.Op2Register = register;
				return;
			case 3:
				this.Op3Register = register;
				return;
			case 4:
				this.Op4Register = register;
				return;
			default:
				ThrowHelper.ThrowArgumentOutOfRangeException_operand();
				return;
			}
		}

		// Token: 0x17000794 RID: 1940
		// (get) Token: 0x06002157 RID: 8535 RVA: 0x0006C5D8 File Offset: 0x0006A7D8
		// (set) Token: 0x06002158 RID: 8536 RVA: 0x0006C600 File Offset: 0x0006A800
		public Register OpMask
		{
			readonly get
			{
				int num = (int)((this.flags1 >> 15) & 7U);
				if (num != 0)
				{
					return num + Register.K0;
				}
				return Register.None;
			}
			set
			{
				uint num;
				if (value == Register.None)
				{
					num = 0U;
				}
				else
				{
					num = (uint)((value - Register.K0) & 7);
				}
				this.flags1 = (this.flags1 & 4294737919U) | (num << 15);
			}
		}

		// Token: 0x17000795 RID: 1941
		// (get) Token: 0x06002159 RID: 8537 RVA: 0x0006C635 File Offset: 0x0006A835
		// (set) Token: 0x0600215A RID: 8538 RVA: 0x0006C642 File Offset: 0x0006A842
		internal uint InternalOpMask
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			readonly get
			{
				return (this.flags1 >> 15) & 7U;
			}
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			set
			{
				this.flags1 |= value << 15;
			}
		}

		// Token: 0x17000796 RID: 1942
		// (get) Token: 0x0600215B RID: 8539 RVA: 0x0006C655 File Offset: 0x0006A855
		public readonly bool HasOpMask
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return (this.flags1 & 229376U) > 0U;
			}
		}

		// Token: 0x17000797 RID: 1943
		// (get) Token: 0x0600215C RID: 8540 RVA: 0x0006C666 File Offset: 0x0006A866
		internal readonly bool HasOpMask_or_ZeroingMasking
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return (this.flags1 & 268664832U) > 0U;
			}
		}

		// Token: 0x17000798 RID: 1944
		// (get) Token: 0x0600215D RID: 8541 RVA: 0x0006C677 File Offset: 0x0006A877
		// (set) Token: 0x0600215E RID: 8542 RVA: 0x0006C688 File Offset: 0x0006A888
		public bool ZeroingMasking
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			readonly get
			{
				return (this.flags1 & 268435456U) > 0U;
			}
			set
			{
				if (value)
				{
					this.flags1 |= 268435456U;
					return;
				}
				this.flags1 &= 4026531839U;
			}
		}

		// Token: 0x0600215F RID: 8543 RVA: 0x0006C6B2 File Offset: 0x0006A8B2
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal void InternalSetZeroingMasking()
		{
			this.flags1 |= 268435456U;
		}

		// Token: 0x17000799 RID: 1945
		// (get) Token: 0x06002160 RID: 8544 RVA: 0x0006C6C6 File Offset: 0x0006A8C6
		// (set) Token: 0x06002161 RID: 8545 RVA: 0x0006C6D7 File Offset: 0x0006A8D7
		public bool MergingMasking
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			readonly get
			{
				return (this.flags1 & 268435456U) == 0U;
			}
			set
			{
				if (value)
				{
					this.flags1 &= 4026531839U;
					return;
				}
				this.flags1 |= 268435456U;
			}
		}

		// Token: 0x1700079A RID: 1946
		// (get) Token: 0x06002162 RID: 8546 RVA: 0x0006C701 File Offset: 0x0006A901
		// (set) Token: 0x06002163 RID: 8547 RVA: 0x0006C70E File Offset: 0x0006A90E
		public RoundingControl RoundingControl
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			readonly get
			{
				return (RoundingControl)((this.flags1 >> 12) & 7U);
			}
			set
			{
				this.flags1 = (this.flags1 & 4294938623U) | (uint)((uint)value << 12);
			}
		}

		// Token: 0x1700079B RID: 1947
		// (set) Token: 0x06002164 RID: 8548 RVA: 0x0006C727 File Offset: 0x0006A927
		internal uint InternalRoundingControl
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			set
			{
				this.flags1 |= value << 12;
			}
		}

		// Token: 0x1700079C RID: 1948
		// (get) Token: 0x06002165 RID: 8549 RVA: 0x0006C73A File Offset: 0x0006A93A
		internal readonly bool HasRoundingControlOrSae
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return (this.flags1 & 134246400U) > 0U;
			}
		}

		// Token: 0x1700079D RID: 1949
		// (get) Token: 0x06002166 RID: 8550 RVA: 0x0006C74B File Offset: 0x0006A94B
		// (set) Token: 0x06002167 RID: 8551 RVA: 0x0006C75A File Offset: 0x0006A95A
		public int DeclareDataCount
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			readonly get
			{
				return (int)(((this.flags1 >> 8) & 15U) + 1U);
			}
			set
			{
				this.flags1 = (this.flags1 & 4294963455U) | (uint)((uint)((value - 1) & 15) << 8);
			}
		}

		// Token: 0x1700079E RID: 1950
		// (set) Token: 0x06002168 RID: 8552 RVA: 0x0006C777 File Offset: 0x0006A977
		internal uint InternalDeclareDataCount
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			set
			{
				this.flags1 |= value - 1U << 8;
			}
		}

		// Token: 0x06002169 RID: 8553 RVA: 0x0006C78B File Offset: 0x0006A98B
		public void SetDeclareByteValue(int index, sbyte value)
		{
			this.SetDeclareByteValue(index, (byte)value);
		}

		// Token: 0x0600216A RID: 8554 RVA: 0x0006C798 File Offset: 0x0006A998
		public void SetDeclareByteValue(int index, byte value)
		{
			switch (index)
			{
			case 0:
				this.reg0 = value;
				return;
			case 1:
				this.reg1 = value;
				return;
			case 2:
				this.reg2 = value;
				return;
			case 3:
				this.reg3 = value;
				return;
			case 4:
				this.immediate = (this.immediate & 4294967040U) | (uint)value;
				return;
			case 5:
				this.immediate = (this.immediate & 4294902015U) | (uint)((uint)value << 8);
				return;
			case 6:
				this.immediate = (this.immediate & 4278255615U) | (uint)((uint)value << 16);
				return;
			case 7:
				this.immediate = (this.immediate & 16777215U) | (uint)((uint)value << 24);
				return;
			case 8:
				this.memDispl = (this.memDispl & 18446744073709551360UL) | (ulong)value;
				return;
			case 9:
				this.memDispl = (this.memDispl & 18446744073709486335UL) | ((ulong)value << 8);
				return;
			case 10:
				this.memDispl = (this.memDispl & 18446744073692839935UL) | ((ulong)value << 16);
				return;
			case 11:
				this.memDispl = (this.memDispl & 18446744069431361535UL) | ((ulong)value << 24);
				return;
			case 12:
				this.memDispl = (this.memDispl & 18446742978492891135UL) | ((ulong)value << 32);
				return;
			case 13:
				this.memDispl = (this.memDispl & 18446463698244468735UL) | ((ulong)value << 40);
				return;
			case 14:
				this.memDispl = (this.memDispl & 18374967954648334335UL) | ((ulong)value << 48);
				return;
			case 15:
				this.memDispl = (this.memDispl & 72057594037927935UL) | ((ulong)value << 56);
				return;
			default:
				ThrowHelper.ThrowArgumentOutOfRangeException_index();
				return;
			}
		}

		// Token: 0x0600216B RID: 8555 RVA: 0x0006C94C File Offset: 0x0006AB4C
		public readonly byte GetDeclareByteValue(int index)
		{
			switch (index)
			{
			case 0:
				return this.reg0;
			case 1:
				return this.reg1;
			case 2:
				return this.reg2;
			case 3:
				return this.reg3;
			case 4:
				return (byte)this.immediate;
			case 5:
				return (byte)(this.immediate >> 8);
			case 6:
				return (byte)(this.immediate >> 16);
			case 7:
				return (byte)(this.immediate >> 24);
			case 8:
				return (byte)this.memDispl;
			case 9:
				return (byte)((uint)this.memDispl >> 8);
			case 10:
				return (byte)((uint)this.memDispl >> 16);
			case 11:
				return (byte)((uint)this.memDispl >> 24);
			case 12:
				return (byte)(this.memDispl >> 32);
			case 13:
				return (byte)(this.memDispl >> 40);
			case 14:
				return (byte)(this.memDispl >> 48);
			case 15:
				return (byte)(this.memDispl >> 56);
			default:
				ThrowHelper.ThrowArgumentOutOfRangeException_index();
				return 0;
			}
		}

		// Token: 0x0600216C RID: 8556 RVA: 0x0006CA45 File Offset: 0x0006AC45
		public void SetDeclareWordValue(int index, short value)
		{
			this.SetDeclareWordValue(index, (ushort)value);
		}

		// Token: 0x0600216D RID: 8557 RVA: 0x0006CA50 File Offset: 0x0006AC50
		public void SetDeclareWordValue(int index, ushort value)
		{
			switch (index)
			{
			case 0:
				this.reg0 = (byte)value;
				this.reg1 = (byte)(value >> 8);
				return;
			case 1:
				this.reg2 = (byte)value;
				this.reg3 = (byte)(value >> 8);
				return;
			case 2:
				this.immediate = (this.immediate & 4294901760U) | (uint)value;
				return;
			case 3:
				this.immediate = (uint)((int)((ushort)this.immediate) | ((int)value << 16));
				return;
			case 4:
				this.memDispl = (this.memDispl & 18446744073709486080UL) | (ulong)value;
				return;
			case 5:
				this.memDispl = (this.memDispl & 18446744069414649855UL) | ((ulong)value << 16);
				return;
			case 6:
				this.memDispl = (this.memDispl & 18446462603027808255UL) | ((ulong)value << 32);
				return;
			case 7:
				this.memDispl = (this.memDispl & 281474976710655UL) | ((ulong)value << 48);
				return;
			default:
				ThrowHelper.ThrowArgumentOutOfRangeException_index();
				return;
			}
		}

		// Token: 0x0600216E RID: 8558 RVA: 0x0006CB4C File Offset: 0x0006AD4C
		public readonly ushort GetDeclareWordValue(int index)
		{
			switch (index)
			{
			case 0:
				return (ushort)((int)this.reg0 | ((int)this.reg1 << 8));
			case 1:
				return (ushort)((int)this.reg2 | ((int)this.reg3 << 8));
			case 2:
				return (ushort)this.immediate;
			case 3:
				return (ushort)(this.immediate >> 16);
			case 4:
				return (ushort)this.memDispl;
			case 5:
				return (ushort)((uint)this.memDispl >> 16);
			case 6:
				return (ushort)(this.memDispl >> 32);
			case 7:
				return (ushort)(this.memDispl >> 48);
			default:
				ThrowHelper.ThrowArgumentOutOfRangeException_index();
				return 0;
			}
		}

		// Token: 0x0600216F RID: 8559 RVA: 0x0006CBE6 File Offset: 0x0006ADE6
		public void SetDeclareDwordValue(int index, int value)
		{
			this.SetDeclareDwordValue(index, (uint)value);
		}

		// Token: 0x06002170 RID: 8560 RVA: 0x0006CBF0 File Offset: 0x0006ADF0
		public void SetDeclareDwordValue(int index, uint value)
		{
			switch (index)
			{
			case 0:
				this.reg0 = (byte)value;
				this.reg1 = (byte)(value >> 8);
				this.reg2 = (byte)(value >> 16);
				this.reg3 = (byte)(value >> 24);
				return;
			case 1:
				this.immediate = value;
				return;
			case 2:
				this.memDispl = (this.memDispl & 18446744069414584320UL) | (ulong)value;
				return;
			case 3:
				this.memDispl = (this.memDispl & (ulong)(-1)) | ((ulong)value << 32);
				return;
			default:
				ThrowHelper.ThrowArgumentOutOfRangeException_index();
				return;
			}
		}

		// Token: 0x06002171 RID: 8561 RVA: 0x0006CC7C File Offset: 0x0006AE7C
		public readonly uint GetDeclareDwordValue(int index)
		{
			switch (index)
			{
			case 0:
				return (uint)((int)this.reg0 | ((int)this.reg1 << 8) | ((int)this.reg2 << 16) | ((int)this.reg3 << 24));
			case 1:
				return this.immediate;
			case 2:
				return (uint)this.memDispl;
			case 3:
				return (uint)(this.memDispl >> 32);
			default:
				ThrowHelper.ThrowArgumentOutOfRangeException_index();
				return 0U;
			}
		}

		// Token: 0x06002172 RID: 8562 RVA: 0x0006CCE5 File Offset: 0x0006AEE5
		public void SetDeclareQwordValue(int index, long value)
		{
			this.SetDeclareQwordValue(index, (ulong)value);
		}

		// Token: 0x06002173 RID: 8563 RVA: 0x0006CCF0 File Offset: 0x0006AEF0
		public void SetDeclareQwordValue(int index, ulong value)
		{
			if (index == 0)
			{
				uint num = (uint)value;
				this.reg0 = (byte)num;
				this.reg1 = (byte)(num >> 8);
				this.reg2 = (byte)(num >> 16);
				this.reg3 = (byte)(num >> 24);
				this.immediate = (uint)(value >> 32);
				return;
			}
			if (index != 1)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException_index();
				return;
			}
			this.memDispl = value;
		}

		// Token: 0x06002174 RID: 8564 RVA: 0x0006CD4C File Offset: 0x0006AF4C
		public readonly ulong GetDeclareQwordValue(int index)
		{
			if (index == 0)
			{
				return (ulong)this.reg0 | (ulong)((ulong)this.reg1 << 8) | (ulong)((ulong)this.reg2 << 16) | (ulong)((ulong)this.reg3 << 24) | ((ulong)this.immediate << 32);
			}
			if (index != 1)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException_index();
				return 0UL;
			}
			return this.memDispl;
		}

		// Token: 0x1700079F RID: 1951
		// (get) Token: 0x06002175 RID: 8565 RVA: 0x0006CDA4 File Offset: 0x0006AFA4
		public readonly bool IsVsib
		{
			get
			{
				bool flag;
				return this.TryGetVsib64(out flag);
			}
		}

		// Token: 0x170007A0 RID: 1952
		// (get) Token: 0x06002176 RID: 8566 RVA: 0x0006CDBC File Offset: 0x0006AFBC
		public readonly bool IsVsib32
		{
			get
			{
				bool flag;
				return this.TryGetVsib64(out flag) && !flag;
			}
		}

		// Token: 0x170007A1 RID: 1953
		// (get) Token: 0x06002177 RID: 8567 RVA: 0x0006CDDC File Offset: 0x0006AFDC
		public readonly bool IsVsib64
		{
			get
			{
				bool flag;
				return this.TryGetVsib64(out flag) && flag;
			}
		}

		// Token: 0x06002178 RID: 8568 RVA: 0x0006CDF4 File Offset: 0x0006AFF4
		public readonly bool TryGetVsib64(out bool vsib64)
		{
			Code code = this.Code;
			if (code <= Code.EVEX_Vscatterpf1qpd_vm64z_k1)
			{
				if (code <= Code.EVEX_Vscatterqpd_vm64z_k1_zmm)
				{
					switch (code)
					{
					case Code.VEX_Vpgatherdd_xmm_vm32x_xmm:
					case Code.VEX_Vpgatherdd_ymm_vm32y_ymm:
					case Code.VEX_Vpgatherdq_xmm_vm32x_xmm:
					case Code.VEX_Vpgatherdq_ymm_vm32x_ymm:
					case Code.EVEX_Vpgatherdd_xmm_k1_vm32x:
					case Code.EVEX_Vpgatherdd_ymm_k1_vm32y:
					case Code.EVEX_Vpgatherdd_zmm_k1_vm32z:
					case Code.EVEX_Vpgatherdq_xmm_k1_vm32x:
					case Code.EVEX_Vpgatherdq_ymm_k1_vm32x:
					case Code.EVEX_Vpgatherdq_zmm_k1_vm32y:
					case Code.VEX_Vgatherdps_xmm_vm32x_xmm:
					case Code.VEX_Vgatherdps_ymm_vm32y_ymm:
					case Code.VEX_Vgatherdpd_xmm_vm32x_xmm:
					case Code.VEX_Vgatherdpd_ymm_vm32x_ymm:
					case Code.EVEX_Vgatherdps_xmm_k1_vm32x:
					case Code.EVEX_Vgatherdps_ymm_k1_vm32y:
					case Code.EVEX_Vgatherdps_zmm_k1_vm32z:
					case Code.EVEX_Vgatherdpd_xmm_k1_vm32x:
					case Code.EVEX_Vgatherdpd_ymm_k1_vm32x:
					case Code.EVEX_Vgatherdpd_zmm_k1_vm32y:
						goto IL_017F;
					case Code.VEX_Vpgatherqd_xmm_vm64x_xmm:
					case Code.VEX_Vpgatherqd_xmm_vm64y_xmm:
					case Code.VEX_Vpgatherqq_xmm_vm64x_xmm:
					case Code.VEX_Vpgatherqq_ymm_vm64y_ymm:
					case Code.EVEX_Vpgatherqd_xmm_k1_vm64x:
					case Code.EVEX_Vpgatherqd_xmm_k1_vm64y:
					case Code.EVEX_Vpgatherqd_ymm_k1_vm64z:
					case Code.EVEX_Vpgatherqq_xmm_k1_vm64x:
					case Code.EVEX_Vpgatherqq_ymm_k1_vm64y:
					case Code.EVEX_Vpgatherqq_zmm_k1_vm64z:
					case Code.VEX_Vgatherqps_xmm_vm64x_xmm:
					case Code.VEX_Vgatherqps_xmm_vm64y_xmm:
					case Code.VEX_Vgatherqpd_xmm_vm64x_xmm:
					case Code.VEX_Vgatherqpd_ymm_vm64y_ymm:
					case Code.EVEX_Vgatherqps_xmm_k1_vm64x:
					case Code.EVEX_Vgatherqps_xmm_k1_vm64y:
					case Code.EVEX_Vgatherqps_ymm_k1_vm64z:
					case Code.EVEX_Vgatherqpd_xmm_k1_vm64x:
					case Code.EVEX_Vgatherqpd_ymm_k1_vm64y:
					case Code.EVEX_Vgatherqpd_zmm_k1_vm64z:
						break;
					default:
						switch (code)
						{
						case Code.EVEX_Vpscatterdd_vm32x_k1_xmm:
						case Code.EVEX_Vpscatterdd_vm32y_k1_ymm:
						case Code.EVEX_Vpscatterdd_vm32z_k1_zmm:
						case Code.EVEX_Vpscatterdq_vm32x_k1_xmm:
						case Code.EVEX_Vpscatterdq_vm32x_k1_ymm:
						case Code.EVEX_Vpscatterdq_vm32y_k1_zmm:
						case Code.EVEX_Vscatterdps_vm32x_k1_xmm:
						case Code.EVEX_Vscatterdps_vm32y_k1_ymm:
						case Code.EVEX_Vscatterdps_vm32z_k1_zmm:
						case Code.EVEX_Vscatterdpd_vm32x_k1_xmm:
						case Code.EVEX_Vscatterdpd_vm32x_k1_ymm:
						case Code.EVEX_Vscatterdpd_vm32y_k1_zmm:
							goto IL_017F;
						case Code.EVEX_Vpscatterqd_vm64x_k1_xmm:
						case Code.EVEX_Vpscatterqd_vm64y_k1_xmm:
						case Code.EVEX_Vpscatterqd_vm64z_k1_ymm:
						case Code.EVEX_Vpscatterqq_vm64x_k1_xmm:
						case Code.EVEX_Vpscatterqq_vm64y_k1_ymm:
						case Code.EVEX_Vpscatterqq_vm64z_k1_zmm:
						case Code.EVEX_Vscatterqps_vm64x_k1_xmm:
						case Code.EVEX_Vscatterqps_vm64y_k1_xmm:
						case Code.EVEX_Vscatterqps_vm64z_k1_ymm:
						case Code.EVEX_Vscatterqpd_vm64x_k1_xmm:
						case Code.EVEX_Vscatterqpd_vm64y_k1_ymm:
						case Code.EVEX_Vscatterqpd_vm64z_k1_zmm:
							break;
						default:
							goto IL_0189;
						}
						break;
					}
				}
				else
				{
					if (code - Code.EVEX_Vgatherpf0dps_vm32z_k1 <= 7)
					{
						goto IL_017F;
					}
					if (code - Code.EVEX_Vgatherpf0qps_vm64z_k1 > 7)
					{
						goto IL_0189;
					}
				}
				vsib64 = true;
				return true;
			}
			if (code <= Code.MVEX_Vscatterdpd_mvt_k1_zmm)
			{
				if (code - Code.MVEX_Vpgatherdd_zmm_k1_mvt > 3 && code - Code.MVEX_Vpscatterdd_mvt_k1_zmm > 3)
				{
					goto IL_0189;
				}
			}
			else if (code - Code.MVEX_Undoc_zmm_k1_mvt_512_66_0F38_W0_B0 > 1 && code - Code.MVEX_Undoc_zmm_k1_mvt_512_66_0F38_W0_C0 > 8)
			{
				goto IL_0189;
			}
			IL_017F:
			vsib64 = false;
			return true;
			IL_0189:
			vsib64 = false;
			return false;
		}

		// Token: 0x170007A2 RID: 1954
		// (get) Token: 0x06002179 RID: 8569 RVA: 0x0006CF8E File Offset: 0x0006B18E
		// (set) Token: 0x0600217A RID: 8570 RVA: 0x0006CF9F File Offset: 0x0006B19F
		public bool SuppressAllExceptions
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			readonly get
			{
				return (this.flags1 & 134217728U) > 0U;
			}
			set
			{
				if (value)
				{
					this.flags1 |= 134217728U;
					return;
				}
				this.flags1 &= 4160749567U;
			}
		}

		// Token: 0x0600217B RID: 8571 RVA: 0x0006CFC9 File Offset: 0x0006B1C9
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal void InternalSetSuppressAllExceptions()
		{
			this.flags1 |= 134217728U;
		}

		// Token: 0x170007A3 RID: 1955
		// (get) Token: 0x0600217C RID: 8572 RVA: 0x0006CFDD File Offset: 0x0006B1DD
		public readonly bool IsIPRelativeMemoryOperand
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return this.MemoryBase == Register.RIP || this.MemoryBase == Register.EIP;
			}
		}

		// Token: 0x170007A4 RID: 1956
		// (get) Token: 0x0600217D RID: 8573 RVA: 0x0006CFF5 File Offset: 0x0006B1F5
		public readonly ulong IPRelativeMemoryAddress
		{
			get
			{
				if (this.MemoryBase != Register.EIP)
				{
					return this.MemoryDisplacement64;
				}
				return (ulong)this.MemoryDisplacement32;
			}
		}

		// Token: 0x0600217E RID: 8574 RVA: 0x0006D00F File Offset: 0x0006B20F
		public override readonly string ToString()
		{
			return base.ToString() ?? string.Empty;
		}

		// Token: 0x0600217F RID: 8575 RVA: 0x0006D02C File Offset: 0x0006B22C
		public readonly ulong GetVirtualAddress(int operand, int elementIndex, VAGetRegisterValue getRegisterValue)
		{
			if (getRegisterValue == null)
			{
				throw new ArgumentNullException("getRegisterValue");
			}
			VARegisterValueProviderDelegateImpl varegisterValueProviderDelegateImpl = new VARegisterValueProviderDelegateImpl(getRegisterValue);
			ulong num;
			if (this.TryGetVirtualAddress(operand, elementIndex, varegisterValueProviderDelegateImpl, out num))
			{
				return num;
			}
			return 0UL;
		}

		// Token: 0x06002180 RID: 8576 RVA: 0x0006D060 File Offset: 0x0006B260
		public readonly ulong GetVirtualAddress(int operand, int elementIndex, IVARegisterValueProvider registerValueProvider)
		{
			if (registerValueProvider == null)
			{
				throw new ArgumentNullException("registerValueProvider");
			}
			VARegisterValueProviderAdapter varegisterValueProviderAdapter = new VARegisterValueProviderAdapter(registerValueProvider);
			ulong num;
			if (this.TryGetVirtualAddress(operand, elementIndex, varegisterValueProviderAdapter, out num))
			{
				return num;
			}
			return 0UL;
		}

		// Token: 0x06002181 RID: 8577 RVA: 0x0006D094 File Offset: 0x0006B294
		public readonly bool TryGetVirtualAddress(int operand, int elementIndex, out ulong result, VATryGetRegisterValue getRegisterValue)
		{
			if (getRegisterValue == null)
			{
				throw new ArgumentNullException("getRegisterValue");
			}
			VATryGetRegisterValueDelegateImpl vatryGetRegisterValueDelegateImpl = new VATryGetRegisterValueDelegateImpl(getRegisterValue);
			return this.TryGetVirtualAddress(operand, elementIndex, vatryGetRegisterValueDelegateImpl, out result);
		}

		// Token: 0x06002182 RID: 8578 RVA: 0x0006D0C4 File Offset: 0x0006B2C4
		public readonly bool TryGetVirtualAddress(int operand, int elementIndex, IVATryGetRegisterValueProvider registerValueProvider, out ulong result)
		{
			if (registerValueProvider == null)
			{
				throw new ArgumentNullException("registerValueProvider");
			}
			switch (this.GetOpKind(operand))
			{
			case OpKind.Register:
			case OpKind.NearBranch16:
			case OpKind.NearBranch32:
			case OpKind.NearBranch64:
			case OpKind.FarBranch16:
			case OpKind.FarBranch32:
			case OpKind.Immediate8:
			case OpKind.Immediate8_2nd:
			case OpKind.Immediate16:
			case OpKind.Immediate32:
			case OpKind.Immediate64:
			case OpKind.Immediate8to16:
			case OpKind.Immediate8to32:
			case OpKind.Immediate8to64:
			case OpKind.Immediate32to64:
				result = 0UL;
				return true;
			case OpKind.MemorySegSI:
			{
				ulong num;
				ulong num2;
				if (registerValueProvider.TryGetRegisterValue(this.MemorySegment, 0, 0, out num) && registerValueProvider.TryGetRegisterValue(Register.SI, 0, 0, out num2))
				{
					result = num + (ulong)((ushort)num2);
					return true;
				}
				break;
			}
			case OpKind.MemorySegESI:
			{
				ulong num;
				ulong num2;
				if (registerValueProvider.TryGetRegisterValue(this.MemorySegment, 0, 0, out num) && registerValueProvider.TryGetRegisterValue(Register.ESI, 0, 0, out num2))
				{
					result = num + (ulong)((uint)num2);
					return true;
				}
				break;
			}
			case OpKind.MemorySegRSI:
			{
				ulong num;
				ulong num2;
				if (registerValueProvider.TryGetRegisterValue(this.MemorySegment, 0, 0, out num) && registerValueProvider.TryGetRegisterValue(Register.RSI, 0, 0, out num2))
				{
					result = num + num2;
					return true;
				}
				break;
			}
			case OpKind.MemorySegDI:
			{
				ulong num;
				ulong num2;
				if (registerValueProvider.TryGetRegisterValue(this.MemorySegment, 0, 0, out num) && registerValueProvider.TryGetRegisterValue(Register.DI, 0, 0, out num2))
				{
					result = num + (ulong)((ushort)num2);
					return true;
				}
				break;
			}
			case OpKind.MemorySegEDI:
			{
				ulong num;
				ulong num2;
				if (registerValueProvider.TryGetRegisterValue(this.MemorySegment, 0, 0, out num) && registerValueProvider.TryGetRegisterValue(Register.EDI, 0, 0, out num2))
				{
					result = num + (ulong)((uint)num2);
					return true;
				}
				break;
			}
			case OpKind.MemorySegRDI:
			{
				ulong num;
				ulong num2;
				if (registerValueProvider.TryGetRegisterValue(this.MemorySegment, 0, 0, out num) && registerValueProvider.TryGetRegisterValue(Register.RDI, 0, 0, out num2))
				{
					result = num + num2;
					return true;
				}
				break;
			}
			case OpKind.MemoryESDI:
			{
				ulong num;
				ulong num2;
				if (registerValueProvider.TryGetRegisterValue(Register.ES, 0, 0, out num) && registerValueProvider.TryGetRegisterValue(Register.DI, 0, 0, out num2))
				{
					result = num + (ulong)((ushort)num2);
					return true;
				}
				break;
			}
			case OpKind.MemoryESEDI:
			{
				ulong num;
				ulong num2;
				if (registerValueProvider.TryGetRegisterValue(Register.ES, 0, 0, out num) && registerValueProvider.TryGetRegisterValue(Register.EDI, 0, 0, out num2))
				{
					result = num + (ulong)((uint)num2);
					return true;
				}
				break;
			}
			case OpKind.MemoryESRDI:
			{
				ulong num;
				ulong num2;
				if (registerValueProvider.TryGetRegisterValue(Register.ES, 0, 0, out num) && registerValueProvider.TryGetRegisterValue(Register.RDI, 0, 0, out num2))
				{
					result = num + num2;
					return true;
				}
				break;
			}
			case OpKind.Memory:
			{
				Register memoryBase = this.MemoryBase;
				Register memoryIndex = this.MemoryIndex;
				int addressSizeInBytes = InstructionUtils.GetAddressSizeInBytes(memoryBase, memoryIndex, this.MemoryDisplSize, this.CodeSize);
				ulong num3 = this.MemoryDisplacement64;
				ulong num4;
				if (addressSizeInBytes == 8)
				{
					num4 = ulong.MaxValue;
				}
				else if (addressSizeInBytes == 4)
				{
					num4 = (ulong)(-1);
				}
				else
				{
					num4 = 65535UL;
				}
				if (memoryBase != Register.None && memoryBase != Register.RIP && memoryBase != Register.EIP)
				{
					ulong num2;
					if (!registerValueProvider.TryGetRegisterValue(memoryBase, 0, 0, out num2))
					{
						break;
					}
					num3 += num2;
				}
				Code code = this.Code;
				if (memoryIndex != Register.None && !code.IgnoresIndex() && !code.IsTileStrideIndex())
				{
					bool flag;
					if (this.TryGetVsib64(out flag))
					{
						ulong num2;
						bool flag2;
						if (flag)
						{
							flag2 = registerValueProvider.TryGetRegisterValue(memoryIndex, elementIndex, 8, out num2);
						}
						else
						{
							flag2 = registerValueProvider.TryGetRegisterValue(memoryIndex, elementIndex, 4, out num2);
							num2 = (ulong)((long)((int)num2));
						}
						if (!flag2)
						{
							break;
						}
						num3 += num2 << this.InternalMemoryIndexScale;
					}
					else
					{
						ulong num2;
						if (!registerValueProvider.TryGetRegisterValue(memoryIndex, 0, 0, out num2))
						{
							break;
						}
						num3 += num2 << this.InternalMemoryIndexScale;
					}
				}
				num3 &= num4;
				if (!code.IgnoresSegment())
				{
					ulong num;
					if (!registerValueProvider.TryGetRegisterValue(this.MemorySegment, 0, 0, out num))
					{
						break;
					}
					num3 += num;
				}
				result = num3;
				return true;
			}
			default:
				throw new InvalidOperationException();
			}
			result = 0UL;
			return false;
		}

		// Token: 0x040029F0 RID: 10736
		internal const int TOTAL_SIZE = 40;

		// Token: 0x040029F1 RID: 10737
		private ulong nextRip;

		// Token: 0x040029F2 RID: 10738
		private ulong memDispl;

		// Token: 0x040029F3 RID: 10739
		private uint flags1;

		// Token: 0x040029F4 RID: 10740
		private uint immediate;

		// Token: 0x040029F5 RID: 10741
		private ushort code;

		// Token: 0x040029F6 RID: 10742
		private byte memBaseReg;

		// Token: 0x040029F7 RID: 10743
		private byte memIndexReg;

		// Token: 0x040029F8 RID: 10744
		private byte reg0;

		// Token: 0x040029F9 RID: 10745
		private byte reg1;

		// Token: 0x040029FA RID: 10746
		private byte reg2;

		// Token: 0x040029FB RID: 10747
		private byte reg3;

		// Token: 0x040029FC RID: 10748
		private byte opKind0;

		// Token: 0x040029FD RID: 10749
		private byte opKind1;

		// Token: 0x040029FE RID: 10750
		private byte opKind2;

		// Token: 0x040029FF RID: 10751
		private byte opKind3;

		// Token: 0x04002A00 RID: 10752
		private byte scale;

		// Token: 0x04002A01 RID: 10753
		private byte displSize;

		// Token: 0x04002A02 RID: 10754
		private byte len;

		// Token: 0x04002A03 RID: 10755
		private byte pad;

		// Token: 0x02000616 RID: 1558
		[Flags]
		private enum InstrFlags1 : uint
		{
			// Token: 0x04002A05 RID: 10757
			SegmentPrefixMask = 7U,
			// Token: 0x04002A06 RID: 10758
			SegmentPrefixShift = 5U,
			// Token: 0x04002A07 RID: 10759
			DataLengthMask = 15U,
			// Token: 0x04002A08 RID: 10760
			DataLengthShift = 8U,
			// Token: 0x04002A09 RID: 10761
			RoundingControlMask = 7U,
			// Token: 0x04002A0A RID: 10762
			RoundingControlShift = 12U,
			// Token: 0x04002A0B RID: 10763
			OpMaskMask = 7U,
			// Token: 0x04002A0C RID: 10764
			OpMaskShift = 15U,
			// Token: 0x04002A0D RID: 10765
			CodeSizeMask = 3U,
			// Token: 0x04002A0E RID: 10766
			CodeSizeShift = 18U,
			// Token: 0x04002A0F RID: 10767
			Broadcast = 67108864U,
			// Token: 0x04002A10 RID: 10768
			SuppressAllExceptions = 134217728U,
			// Token: 0x04002A11 RID: 10769
			ZeroingMasking = 268435456U,
			// Token: 0x04002A12 RID: 10770
			RepePrefix = 536870912U,
			// Token: 0x04002A13 RID: 10771
			RepnePrefix = 1073741824U,
			// Token: 0x04002A14 RID: 10772
			LockPrefix = 2147483648U,
			// Token: 0x04002A15 RID: 10773
			EqualsIgnoreMask = 786432U
		}

		// Token: 0x02000617 RID: 1559
		[Flags]
		private enum MvexInstrFlags : uint
		{
			// Token: 0x04002A17 RID: 10775
			MvexRegMemConvShift = 16U,
			// Token: 0x04002A18 RID: 10776
			MvexRegMemConvMask = 31U,
			// Token: 0x04002A19 RID: 10777
			EvictionHint = 2147483648U
		}
	}
}
