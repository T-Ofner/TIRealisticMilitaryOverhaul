using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Mono.Cecil.Cil;
using MonoMod.Utils.Cil;

namespace HarmonyLib
{
	// Token: 0x0200001B RID: 27
	internal class Emitter
	{
		// Token: 0x0600006E RID: 110 RVA: 0x00003C3E File Offset: 0x00001E3E
		internal Emitter(ILGenerator il, bool debug)
		{
			this.il = il.GetProxiedShim<CecilILGenerator>();
			this.debug = debug;
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00003C64 File Offset: 0x00001E64
		internal Dictionary<int, CodeInstruction> GetInstructions()
		{
			return this.instructions;
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00003C6C File Offset: 0x00001E6C
		internal void AddInstruction(global::System.Reflection.Emit.OpCode opcode, object operand)
		{
			this.instructions.Add(this.CurrentPos(), new CodeInstruction(opcode, operand));
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00003C86 File Offset: 0x00001E86
		internal int CurrentPos()
		{
			return this.il.ILOffset;
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00003C93 File Offset: 0x00001E93
		internal static string CodePos(int offset)
		{
			return string.Format("IL_{0:X4}: ", offset);
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00003CA5 File Offset: 0x00001EA5
		internal string CodePos()
		{
			return Emitter.CodePos(this.CurrentPos());
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00003CB4 File Offset: 0x00001EB4
		internal void LogComment(string comment)
		{
			if (this.debug)
			{
				string text = string.Format("{0}// {1}", this.CodePos(), comment);
				FileLog.LogBuffered(text);
			}
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00003CE1 File Offset: 0x00001EE1
		internal void LogIL(global::System.Reflection.Emit.OpCode opcode)
		{
			if (this.debug)
			{
				FileLog.LogBuffered(string.Format("{0}{1}", this.CodePos(), opcode));
			}
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00003D08 File Offset: 0x00001F08
		internal void LogIL(global::System.Reflection.Emit.OpCode opcode, object arg, string extra = null)
		{
			if (this.debug)
			{
				string text = Emitter.FormatArgument(arg, extra);
				string text2 = ((text.Length > 0) ? " " : "");
				string text3 = opcode.ToString();
				if (opcode.FlowControl == global::System.Reflection.Emit.FlowControl.Branch || opcode.FlowControl == global::System.Reflection.Emit.FlowControl.Cond_Branch)
				{
					text3 += " =>";
				}
				text3 = text3.PadRight(10);
				FileLog.LogBuffered(string.Format("{0}{1}{2}{3}", new object[]
				{
					this.CodePos(),
					text3,
					text2,
					text
				}));
			}
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00003D9C File Offset: 0x00001F9C
		internal void LogAllLocalVariables()
		{
			if (!this.debug)
			{
				return;
			}
			this.il.IL.Body.Variables.Do<VariableDefinition>(delegate(VariableDefinition v)
			{
				string text = string.Format("{0}Local var {1}: {2}{3}", new object[]
				{
					Emitter.CodePos(0),
					v.Index,
					v.VariableType.FullName,
					v.IsPinned ? "(pinned)" : ""
				});
				FileLog.LogBuffered(text);
			});
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00003DEC File Offset: 0x00001FEC
		internal static string FormatArgument(object argument, string extra = null)
		{
			if (argument == null)
			{
				return "NULL";
			}
			Type type = argument.GetType();
			MethodBase methodBase = argument as MethodBase;
			if (methodBase != null)
			{
				return methodBase.FullDescription() + ((extra != null) ? (" " + extra) : "");
			}
			FieldInfo fieldInfo = argument as FieldInfo;
			if (fieldInfo != null)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 3);
				defaultInterpolatedStringHandler.AppendFormatted(fieldInfo.FieldType.FullDescription());
				defaultInterpolatedStringHandler.AppendLiteral(" ");
				defaultInterpolatedStringHandler.AppendFormatted(fieldInfo.DeclaringType.FullDescription());
				defaultInterpolatedStringHandler.AppendLiteral("::");
				defaultInterpolatedStringHandler.AppendFormatted(fieldInfo.Name);
				return defaultInterpolatedStringHandler.ToStringAndClear();
			}
			if (type == typeof(Label))
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 1);
				defaultInterpolatedStringHandler.AppendLiteral("Label");
				defaultInterpolatedStringHandler.AppendFormatted<int>(((Label)argument).GetHashCode());
				return defaultInterpolatedStringHandler.ToStringAndClear();
			}
			if (type == typeof(Label[]))
			{
				return "Labels" + string.Join(",", ((Label[])argument).Select<Label, string>((Label l) => l.GetHashCode().ToString()).ToArray<string>());
			}
			if (type == typeof(LocalBuilder))
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 2);
				defaultInterpolatedStringHandler.AppendFormatted<int>(((LocalBuilder)argument).LocalIndex);
				defaultInterpolatedStringHandler.AppendLiteral(" (");
				defaultInterpolatedStringHandler.AppendFormatted<Type>(((LocalBuilder)argument).LocalType);
				defaultInterpolatedStringHandler.AppendLiteral(")");
				return defaultInterpolatedStringHandler.ToStringAndClear();
			}
			if (type == typeof(string))
			{
				return argument.ToString().ToLiteral("\"");
			}
			return argument.ToString().Trim();
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00003FC6 File Offset: 0x000021C6
		internal void MarkLabel(Label label)
		{
			if (this.debug)
			{
				FileLog.LogBuffered(this.CodePos() + Emitter.FormatArgument(label, null));
			}
			this.il.MarkLabel(label);
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00003FF8 File Offset: 0x000021F8
		internal void MarkBlockBefore(ExceptionBlock block, out Label? label)
		{
			label = null;
			switch (block.blockType)
			{
			case ExceptionBlockType.BeginExceptionBlock:
				if (this.debug)
				{
					FileLog.LogBuffered(".try");
					FileLog.LogBuffered("{");
					FileLog.ChangeIndent(1);
				}
				label = new Label?(this.il.BeginExceptionBlock());
				return;
			case ExceptionBlockType.BeginCatchBlock:
				if (this.debug)
				{
					this.LogIL(global::System.Reflection.Emit.OpCodes.Leave, new LeaveTry(), null);
					FileLog.ChangeIndent(-1);
					FileLog.LogBuffered("} // end try");
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 1);
					defaultInterpolatedStringHandler.AppendLiteral(".catch ");
					defaultInterpolatedStringHandler.AppendFormatted<Type>(block.catchType);
					FileLog.LogBuffered(defaultInterpolatedStringHandler.ToStringAndClear());
					FileLog.LogBuffered("{");
					FileLog.ChangeIndent(1);
				}
				this.il.BeginCatchBlock(block.catchType);
				return;
			case ExceptionBlockType.BeginExceptFilterBlock:
				if (this.debug)
				{
					this.LogIL(global::System.Reflection.Emit.OpCodes.Leave, new LeaveTry(), null);
					FileLog.ChangeIndent(-1);
					FileLog.LogBuffered("} // end try");
					FileLog.LogBuffered(".filter");
					FileLog.LogBuffered("{");
					FileLog.ChangeIndent(1);
				}
				this.il.BeginExceptFilterBlock();
				return;
			case ExceptionBlockType.BeginFaultBlock:
				if (this.debug)
				{
					this.LogIL(global::System.Reflection.Emit.OpCodes.Leave, new LeaveTry(), null);
					FileLog.ChangeIndent(-1);
					FileLog.LogBuffered("} // end try");
					FileLog.LogBuffered(".fault");
					FileLog.LogBuffered("{");
					FileLog.ChangeIndent(1);
				}
				this.il.BeginFaultBlock();
				return;
			case ExceptionBlockType.BeginFinallyBlock:
				if (this.debug)
				{
					this.LogIL(global::System.Reflection.Emit.OpCodes.Leave, new LeaveTry(), null);
					FileLog.ChangeIndent(-1);
					FileLog.LogBuffered("} // end try");
					FileLog.LogBuffered(".finally");
					FileLog.LogBuffered("{");
					FileLog.ChangeIndent(1);
				}
				this.il.BeginFinallyBlock();
				return;
			default:
				return;
			}
		}

		// Token: 0x0600007B RID: 123 RVA: 0x000041CC File Offset: 0x000023CC
		internal void MarkBlockAfter(ExceptionBlock block)
		{
			ExceptionBlockType blockType = block.blockType;
			if (blockType == ExceptionBlockType.EndExceptionBlock)
			{
				if (this.debug)
				{
					this.LogIL(global::System.Reflection.Emit.OpCodes.Leave, new LeaveTry(), null);
					FileLog.ChangeIndent(-1);
					FileLog.LogBuffered("} // end handler");
				}
				this.il.EndExceptionBlock();
				return;
			}
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00004219 File Offset: 0x00002419
		internal void Emit(global::System.Reflection.Emit.OpCode opcode)
		{
			this.instructions.Add(this.CurrentPos(), new CodeInstruction(opcode, null));
			this.LogIL(opcode);
			this.il.Emit(opcode);
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00004246 File Offset: 0x00002446
		internal void Emit(global::System.Reflection.Emit.OpCode opcode, LocalBuilder local)
		{
			this.instructions.Add(this.CurrentPos(), new CodeInstruction(opcode, local));
			this.LogIL(opcode, local, null);
			this.il.Emit(opcode, local);
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00004276 File Offset: 0x00002476
		internal void Emit(global::System.Reflection.Emit.OpCode opcode, FieldInfo field)
		{
			this.instructions.Add(this.CurrentPos(), new CodeInstruction(opcode, field));
			this.LogIL(opcode, field, null);
			this.il.Emit(opcode, field);
		}

		// Token: 0x0600007F RID: 127 RVA: 0x000042A6 File Offset: 0x000024A6
		internal void Emit(global::System.Reflection.Emit.OpCode opcode, Label[] labels)
		{
			this.instructions.Add(this.CurrentPos(), new CodeInstruction(opcode, labels));
			this.LogIL(opcode, labels, null);
			this.il.Emit(opcode, labels);
		}

		// Token: 0x06000080 RID: 128 RVA: 0x000042D6 File Offset: 0x000024D6
		internal void Emit(global::System.Reflection.Emit.OpCode opcode, Label label)
		{
			this.instructions.Add(this.CurrentPos(), new CodeInstruction(opcode, label));
			this.LogIL(opcode, label, null);
			this.il.Emit(opcode, label);
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00004310 File Offset: 0x00002510
		internal void Emit(global::System.Reflection.Emit.OpCode opcode, string str)
		{
			this.instructions.Add(this.CurrentPos(), new CodeInstruction(opcode, str));
			this.LogIL(opcode, str, null);
			this.il.Emit(opcode, str);
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00004340 File Offset: 0x00002540
		internal void Emit(global::System.Reflection.Emit.OpCode opcode, float arg)
		{
			this.instructions.Add(this.CurrentPos(), new CodeInstruction(opcode, arg));
			this.LogIL(opcode, arg, null);
			this.il.Emit(opcode, arg);
		}

		// Token: 0x06000083 RID: 131 RVA: 0x0000437A File Offset: 0x0000257A
		internal void Emit(global::System.Reflection.Emit.OpCode opcode, byte arg)
		{
			this.instructions.Add(this.CurrentPos(), new CodeInstruction(opcode, arg));
			this.LogIL(opcode, arg, null);
			this.il.Emit(opcode, arg);
		}

		// Token: 0x06000084 RID: 132 RVA: 0x000043B4 File Offset: 0x000025B4
		internal void Emit(global::System.Reflection.Emit.OpCode opcode, sbyte arg)
		{
			this.instructions.Add(this.CurrentPos(), new CodeInstruction(opcode, arg));
			this.LogIL(opcode, arg, null);
			this.il.Emit(opcode, arg);
		}

		// Token: 0x06000085 RID: 133 RVA: 0x000043EE File Offset: 0x000025EE
		internal void Emit(global::System.Reflection.Emit.OpCode opcode, double arg)
		{
			this.instructions.Add(this.CurrentPos(), new CodeInstruction(opcode, arg));
			this.LogIL(opcode, arg, null);
			this.il.Emit(opcode, arg);
		}

		// Token: 0x06000086 RID: 134 RVA: 0x00004428 File Offset: 0x00002628
		internal void Emit(global::System.Reflection.Emit.OpCode opcode, int arg)
		{
			this.instructions.Add(this.CurrentPos(), new CodeInstruction(opcode, arg));
			this.LogIL(opcode, arg, null);
			this.il.Emit(opcode, arg);
		}

		// Token: 0x06000087 RID: 135 RVA: 0x00004464 File Offset: 0x00002664
		internal void Emit(global::System.Reflection.Emit.OpCode opcode, MethodInfo meth)
		{
			if (opcode.Equals(global::System.Reflection.Emit.OpCodes.Call) || opcode.Equals(global::System.Reflection.Emit.OpCodes.Callvirt) || opcode.Equals(global::System.Reflection.Emit.OpCodes.Newobj))
			{
				this.EmitCall(opcode, meth, null);
				return;
			}
			this.instructions.Add(this.CurrentPos(), new CodeInstruction(opcode, meth));
			this.LogIL(opcode, meth, null);
			this.il.Emit(opcode, meth);
		}

		// Token: 0x06000088 RID: 136 RVA: 0x000044D3 File Offset: 0x000026D3
		internal void Emit(global::System.Reflection.Emit.OpCode opcode, short arg)
		{
			this.instructions.Add(this.CurrentPos(), new CodeInstruction(opcode, arg));
			this.LogIL(opcode, arg, null);
			this.il.Emit(opcode, arg);
		}

		// Token: 0x06000089 RID: 137 RVA: 0x0000450D File Offset: 0x0000270D
		internal void Emit(global::System.Reflection.Emit.OpCode opcode, SignatureHelper signature)
		{
			this.instructions.Add(this.CurrentPos(), new CodeInstruction(opcode, signature));
			this.LogIL(opcode, signature, null);
			this.il.Emit(opcode, signature);
		}

		// Token: 0x0600008A RID: 138 RVA: 0x0000453D File Offset: 0x0000273D
		internal void Emit(global::System.Reflection.Emit.OpCode opcode, ConstructorInfo con)
		{
			this.instructions.Add(this.CurrentPos(), new CodeInstruction(opcode, con));
			this.LogIL(opcode, con, null);
			this.il.Emit(opcode, con);
		}

		// Token: 0x0600008B RID: 139 RVA: 0x0000456D File Offset: 0x0000276D
		internal void Emit(global::System.Reflection.Emit.OpCode opcode, Type cls)
		{
			this.instructions.Add(this.CurrentPos(), new CodeInstruction(opcode, cls));
			this.LogIL(opcode, cls, null);
			this.il.Emit(opcode, cls);
		}

		// Token: 0x0600008C RID: 140 RVA: 0x0000459D File Offset: 0x0000279D
		internal void Emit(global::System.Reflection.Emit.OpCode opcode, long arg)
		{
			this.instructions.Add(this.CurrentPos(), new CodeInstruction(opcode, arg));
			this.LogIL(opcode, arg, null);
			this.il.Emit(opcode, arg);
		}

		// Token: 0x0600008D RID: 141 RVA: 0x000045D8 File Offset: 0x000027D8
		internal void EmitCall(global::System.Reflection.Emit.OpCode opcode, MethodInfo methodInfo, Type[] optionalParameterTypes)
		{
			this.instructions.Add(this.CurrentPos(), new CodeInstruction(opcode, methodInfo));
			string text = ((optionalParameterTypes != null && optionalParameterTypes.Length != 0) ? optionalParameterTypes.Description() : null);
			this.LogIL(opcode, methodInfo, text);
			this.il.EmitCall(opcode, methodInfo, optionalParameterTypes);
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00004628 File Offset: 0x00002828
		internal void EmitCalli(global::System.Reflection.Emit.OpCode opcode, CallingConvention unmanagedCallConv, Type returnType, Type[] parameterTypes)
		{
			this.instructions.Add(this.CurrentPos(), new CodeInstruction(opcode, unmanagedCallConv));
			string text = returnType.FullName + " " + parameterTypes.Description();
			this.LogIL(opcode, unmanagedCallConv, text);
			this.il.EmitCalli(opcode, unmanagedCallConv, returnType, parameterTypes);
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00004688 File Offset: 0x00002888
		internal void EmitCalli(global::System.Reflection.Emit.OpCode opcode, CallingConventions callingConvention, Type returnType, Type[] parameterTypes, Type[] optionalParameterTypes)
		{
			this.instructions.Add(this.CurrentPos(), new CodeInstruction(opcode, callingConvention));
			string text = string.Concat(new string[]
			{
				returnType.FullName,
				" ",
				parameterTypes.Description(),
				" ",
				optionalParameterTypes.Description()
			});
			this.LogIL(opcode, callingConvention, text);
			this.il.EmitCalli(opcode, callingConvention, returnType, parameterTypes, optionalParameterTypes);
		}

		// Token: 0x04000043 RID: 67
		private readonly CecilILGenerator il;

		// Token: 0x04000044 RID: 68
		private readonly Dictionary<int, CodeInstruction> instructions = new Dictionary<int, CodeInstruction>();

		// Token: 0x04000045 RID: 69
		private readonly bool debug;
	}
}
