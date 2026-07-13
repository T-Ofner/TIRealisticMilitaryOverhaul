using System;
using Mono.Cecil.Cil;

namespace Mono.Cecil.Rocks
{
	// Token: 0x02000431 RID: 1073
	internal interface IILVisitor
	{
		// Token: 0x060016D2 RID: 5842
		void OnInlineNone(OpCode opcode);

		// Token: 0x060016D3 RID: 5843
		void OnInlineSByte(OpCode opcode, sbyte value);

		// Token: 0x060016D4 RID: 5844
		void OnInlineByte(OpCode opcode, byte value);

		// Token: 0x060016D5 RID: 5845
		void OnInlineInt32(OpCode opcode, int value);

		// Token: 0x060016D6 RID: 5846
		void OnInlineInt64(OpCode opcode, long value);

		// Token: 0x060016D7 RID: 5847
		void OnInlineSingle(OpCode opcode, float value);

		// Token: 0x060016D8 RID: 5848
		void OnInlineDouble(OpCode opcode, double value);

		// Token: 0x060016D9 RID: 5849
		void OnInlineString(OpCode opcode, string value);

		// Token: 0x060016DA RID: 5850
		void OnInlineBranch(OpCode opcode, int offset);

		// Token: 0x060016DB RID: 5851
		void OnInlineSwitch(OpCode opcode, int[] offsets);

		// Token: 0x060016DC RID: 5852
		void OnInlineVariable(OpCode opcode, VariableDefinition variable);

		// Token: 0x060016DD RID: 5853
		void OnInlineArgument(OpCode opcode, ParameterDefinition parameter);

		// Token: 0x060016DE RID: 5854
		void OnInlineSignature(OpCode opcode, CallSite callSite);

		// Token: 0x060016DF RID: 5855
		void OnInlineType(OpCode opcode, TypeReference type);

		// Token: 0x060016E0 RID: 5856
		void OnInlineField(OpCode opcode, FieldReference field);

		// Token: 0x060016E1 RID: 5857
		void OnInlineMethod(OpCode opcode, MethodReference method);
	}
}
