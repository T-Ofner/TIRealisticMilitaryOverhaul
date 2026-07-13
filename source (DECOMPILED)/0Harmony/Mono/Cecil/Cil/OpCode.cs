using System;

namespace Mono.Cecil.Cil
{
	// Token: 0x020002DB RID: 731
	internal struct OpCode : IEquatable<OpCode>
	{
		// Token: 0x170004D5 RID: 1237
		// (get) Token: 0x060012B6 RID: 4790 RVA: 0x0003B74C File Offset: 0x0003994C
		public string Name
		{
			get
			{
				return OpCodeNames.names[(int)this.Code];
			}
		}

		// Token: 0x170004D6 RID: 1238
		// (get) Token: 0x060012B7 RID: 4791 RVA: 0x0003B75A File Offset: 0x0003995A
		public int Size
		{
			get
			{
				if (this.op1 != 255)
				{
					return 2;
				}
				return 1;
			}
		}

		// Token: 0x170004D7 RID: 1239
		// (get) Token: 0x060012B8 RID: 4792 RVA: 0x0003B76C File Offset: 0x0003996C
		public byte Op1
		{
			get
			{
				return this.op1;
			}
		}

		// Token: 0x170004D8 RID: 1240
		// (get) Token: 0x060012B9 RID: 4793 RVA: 0x0003B774 File Offset: 0x00039974
		public byte Op2
		{
			get
			{
				return this.op2;
			}
		}

		// Token: 0x170004D9 RID: 1241
		// (get) Token: 0x060012BA RID: 4794 RVA: 0x0003B77C File Offset: 0x0003997C
		public short Value
		{
			get
			{
				if (this.op1 != 255)
				{
					return (short)(((int)this.op1 << 8) | (int)this.op2);
				}
				return (short)this.op2;
			}
		}

		// Token: 0x170004DA RID: 1242
		// (get) Token: 0x060012BB RID: 4795 RVA: 0x0003B7A2 File Offset: 0x000399A2
		public Code Code
		{
			get
			{
				return (Code)this.code;
			}
		}

		// Token: 0x170004DB RID: 1243
		// (get) Token: 0x060012BC RID: 4796 RVA: 0x0003B7AA File Offset: 0x000399AA
		public FlowControl FlowControl
		{
			get
			{
				return (FlowControl)this.flow_control;
			}
		}

		// Token: 0x170004DC RID: 1244
		// (get) Token: 0x060012BD RID: 4797 RVA: 0x0003B7B2 File Offset: 0x000399B2
		public OpCodeType OpCodeType
		{
			get
			{
				return (OpCodeType)this.opcode_type;
			}
		}

		// Token: 0x170004DD RID: 1245
		// (get) Token: 0x060012BE RID: 4798 RVA: 0x0003B7BA File Offset: 0x000399BA
		public OperandType OperandType
		{
			get
			{
				return (OperandType)this.operand_type;
			}
		}

		// Token: 0x170004DE RID: 1246
		// (get) Token: 0x060012BF RID: 4799 RVA: 0x0003B7C2 File Offset: 0x000399C2
		public StackBehaviour StackBehaviourPop
		{
			get
			{
				return (StackBehaviour)this.stack_behavior_pop;
			}
		}

		// Token: 0x170004DF RID: 1247
		// (get) Token: 0x060012C0 RID: 4800 RVA: 0x0003B7CA File Offset: 0x000399CA
		public StackBehaviour StackBehaviourPush
		{
			get
			{
				return (StackBehaviour)this.stack_behavior_push;
			}
		}

		// Token: 0x060012C1 RID: 4801 RVA: 0x0003B7D4 File Offset: 0x000399D4
		internal OpCode(int x, int y)
		{
			this.op1 = (byte)(x & 255);
			this.op2 = (byte)((x >> 8) & 255);
			this.code = (byte)((x >> 16) & 255);
			this.flow_control = (byte)((x >> 24) & 255);
			this.opcode_type = (byte)(y & 255);
			this.operand_type = (byte)((y >> 8) & 255);
			this.stack_behavior_pop = (byte)((y >> 16) & 255);
			this.stack_behavior_push = (byte)((y >> 24) & 255);
			if (this.op1 == 255)
			{
				OpCodes.OneByteOpCode[(int)this.op2] = this;
				return;
			}
			OpCodes.TwoBytesOpCode[(int)this.op2] = this;
		}

		// Token: 0x060012C2 RID: 4802 RVA: 0x0003B89B File Offset: 0x00039A9B
		public override int GetHashCode()
		{
			return (int)this.Value;
		}

		// Token: 0x060012C3 RID: 4803 RVA: 0x0003B8A4 File Offset: 0x00039AA4
		public override bool Equals(object obj)
		{
			if (!(obj is OpCode))
			{
				return false;
			}
			OpCode opCode = (OpCode)obj;
			return this.op1 == opCode.op1 && this.op2 == opCode.op2;
		}

		// Token: 0x060012C4 RID: 4804 RVA: 0x0003B8E0 File Offset: 0x00039AE0
		public bool Equals(OpCode opcode)
		{
			return this.op1 == opcode.op1 && this.op2 == opcode.op2;
		}

		// Token: 0x060012C5 RID: 4805 RVA: 0x0003B8E0 File Offset: 0x00039AE0
		public static bool operator ==(OpCode one, OpCode other)
		{
			return one.op1 == other.op1 && one.op2 == other.op2;
		}

		// Token: 0x060012C6 RID: 4806 RVA: 0x0003B900 File Offset: 0x00039B00
		public static bool operator !=(OpCode one, OpCode other)
		{
			return one.op1 != other.op1 || one.op2 != other.op2;
		}

		// Token: 0x060012C7 RID: 4807 RVA: 0x0003B923 File Offset: 0x00039B23
		public override string ToString()
		{
			return this.Name;
		}

		// Token: 0x04000870 RID: 2160
		private readonly byte op1;

		// Token: 0x04000871 RID: 2161
		private readonly byte op2;

		// Token: 0x04000872 RID: 2162
		private readonly byte code;

		// Token: 0x04000873 RID: 2163
		private readonly byte flow_control;

		// Token: 0x04000874 RID: 2164
		private readonly byte opcode_type;

		// Token: 0x04000875 RID: 2165
		private readonly byte operand_type;

		// Token: 0x04000876 RID: 2166
		private readonly byte stack_behavior_pop;

		// Token: 0x04000877 RID: 2167
		private readonly byte stack_behavior_push;
	}
}
