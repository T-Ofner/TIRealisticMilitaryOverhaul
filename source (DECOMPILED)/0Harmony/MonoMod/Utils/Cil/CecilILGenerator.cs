using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Mono.Cecil;
using Mono.Cecil.Cil;
using Mono.Collections.Generic;

namespace MonoMod.Utils.Cil
{
	// Token: 0x020008CA RID: 2250
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class CecilILGenerator : ILGeneratorShim
	{
		// Token: 0x06002E8A RID: 11914 RVA: 0x000A10FC File Offset: 0x0009F2FC
		unsafe static CecilILGenerator()
		{
			FieldInfo[] fields = typeof(Mono.Cecil.Cil.OpCodes).GetFields(BindingFlags.Static | BindingFlags.Public);
			for (int i = 0; i < fields.Length; i++)
			{
				Mono.Cecil.Cil.OpCode opCode = (Mono.Cecil.Cil.OpCode)fields[i].GetValue(null);
				CecilILGenerator._MCCOpCodes[opCode.Value] = opCode;
			}
			Label label = default(Label);
			*Unsafe.As<Label, int>(ref label) = -1;
			CecilILGenerator.NullLabel = label;
		}

		// Token: 0x1700082E RID: 2094
		// (get) Token: 0x06002E8B RID: 11915 RVA: 0x000A11F0 File Offset: 0x0009F3F0
		public ILProcessor IL { get; }

		// Token: 0x06002E8C RID: 11916 RVA: 0x000A11F8 File Offset: 0x0009F3F8
		public CecilILGenerator(ILProcessor il)
		{
			this.IL = il;
		}

		// Token: 0x06002E8D RID: 11917 RVA: 0x000A1249 File Offset: 0x0009F449
		private static Mono.Cecil.Cil.OpCode _(global::System.Reflection.Emit.OpCode opcode)
		{
			return CecilILGenerator._MCCOpCodes[opcode.Value];
		}

		// Token: 0x06002E8E RID: 11918 RVA: 0x000A125C File Offset: 0x0009F45C
		[NullableContext(2)]
		private CecilILGenerator.LabelInfo _(Label handle)
		{
			CecilILGenerator.LabelInfo labelInfo;
			if (!this._LabelInfos.TryGetValue(handle, out labelInfo))
			{
				return null;
			}
			return labelInfo;
		}

		// Token: 0x06002E8F RID: 11919 RVA: 0x000A127C File Offset: 0x0009F47C
		private VariableDefinition _(LocalBuilder handle)
		{
			return this._Variables[handle];
		}

		// Token: 0x06002E90 RID: 11920 RVA: 0x000A128A File Offset: 0x0009F48A
		private TypeReference _(Type info)
		{
			return this.IL.Body.Method.Module.ImportReference(info);
		}

		// Token: 0x06002E91 RID: 11921 RVA: 0x000A12A7 File Offset: 0x0009F4A7
		private FieldReference _(FieldInfo info)
		{
			return this.IL.Body.Method.Module.ImportReference(info);
		}

		// Token: 0x06002E92 RID: 11922 RVA: 0x000A12C4 File Offset: 0x0009F4C4
		private MethodReference _(MethodBase info)
		{
			return this.IL.Body.Method.Module.ImportReference(info);
		}

		// Token: 0x1700082F RID: 2095
		// (get) Token: 0x06002E93 RID: 11923 RVA: 0x000A12E1 File Offset: 0x0009F4E1
		public override int ILOffset
		{
			get
			{
				return this._ILOffset;
			}
		}

		// Token: 0x06002E94 RID: 11924 RVA: 0x000A12EC File Offset: 0x0009F4EC
		private Instruction ProcessLabels(Instruction ins)
		{
			if (this._LabelsToMark.Count != 0)
			{
				foreach (CecilILGenerator.LabelInfo labelInfo in this._LabelsToMark)
				{
					foreach (Instruction instruction in labelInfo.Branches)
					{
						object operand = instruction.Operand;
						if (!(operand is Instruction))
						{
							Instruction[] array = operand as Instruction[];
							if (array != null)
							{
								for (int i = 0; i < array.Length; i++)
								{
									if (array[i] == labelInfo.Instruction)
									{
										array[i] = ins;
										break;
									}
								}
							}
						}
						else
						{
							instruction.Operand = ins;
						}
					}
					labelInfo.Emitted = true;
					labelInfo.Instruction = ins;
				}
				this._LabelsToMark.Clear();
			}
			if (this._ExceptionHandlersToMark.Count != 0)
			{
				foreach (CecilILGenerator.LabelledExceptionHandler labelledExceptionHandler in this._ExceptionHandlersToMark)
				{
					Collection<Mono.Cecil.Cil.ExceptionHandler> exceptionHandlers = this.IL.Body.ExceptionHandlers;
					Mono.Cecil.Cil.ExceptionHandler exceptionHandler = new Mono.Cecil.Cil.ExceptionHandler(labelledExceptionHandler.HandlerType);
					CecilILGenerator.LabelInfo labelInfo2 = this._(labelledExceptionHandler.TryStart);
					exceptionHandler.TryStart = ((labelInfo2 != null) ? labelInfo2.Instruction : null);
					CecilILGenerator.LabelInfo labelInfo3 = this._(labelledExceptionHandler.TryEnd);
					exceptionHandler.TryEnd = ((labelInfo3 != null) ? labelInfo3.Instruction : null);
					CecilILGenerator.LabelInfo labelInfo4 = this._(labelledExceptionHandler.HandlerStart);
					exceptionHandler.HandlerStart = ((labelInfo4 != null) ? labelInfo4.Instruction : null);
					CecilILGenerator.LabelInfo labelInfo5 = this._(labelledExceptionHandler.HandlerEnd);
					exceptionHandler.HandlerEnd = ((labelInfo5 != null) ? labelInfo5.Instruction : null);
					CecilILGenerator.LabelInfo labelInfo6 = this._(labelledExceptionHandler.FilterStart);
					exceptionHandler.FilterStart = ((labelInfo6 != null) ? labelInfo6.Instruction : null);
					exceptionHandler.CatchType = labelledExceptionHandler.ExceptionType;
					exceptionHandlers.Add(exceptionHandler);
				}
				this._ExceptionHandlersToMark.Clear();
			}
			return ins;
		}

		// Token: 0x06002E95 RID: 11925 RVA: 0x000A151C File Offset: 0x0009F71C
		public unsafe override Label DefineLabel()
		{
			Label label = default(Label);
			ref int ptr = ref *(int*)(&label);
			int num = this.labelCounter;
			this.labelCounter = num + 1;
			ptr = num;
			this._LabelInfos[label] = new CecilILGenerator.LabelInfo();
			return label;
		}

		// Token: 0x06002E96 RID: 11926 RVA: 0x000A1558 File Offset: 0x0009F758
		public override void MarkLabel(Label loc)
		{
			CecilILGenerator.LabelInfo labelInfo;
			if (!this._LabelInfos.TryGetValue(loc, out labelInfo) || labelInfo.Emitted)
			{
				return;
			}
			this._LabelsToMark.Add(labelInfo);
		}

		// Token: 0x06002E97 RID: 11927 RVA: 0x000A158A File Offset: 0x0009F78A
		public override LocalBuilder DeclareLocal(Type localType)
		{
			return this.DeclareLocal(localType, false);
		}

		// Token: 0x06002E98 RID: 11928 RVA: 0x000A1594 File Offset: 0x0009F794
		public override LocalBuilder DeclareLocal(Type localType, bool pinned)
		{
			int count = this.IL.Body.Variables.Count;
			object obj;
			if (CecilILGenerator.c_LocalBuilder_params != 4)
			{
				if (CecilILGenerator.c_LocalBuilder_params != 3)
				{
					if (CecilILGenerator.c_LocalBuilder_params != 2)
					{
						if (CecilILGenerator.c_LocalBuilder_params != 0)
						{
							throw new NotSupportedException();
						}
						obj = CecilILGenerator.c_LocalBuilder.Invoke(ArrayEx.Empty<object>());
					}
					else
					{
						ConstructorInfo constructorInfo = CecilILGenerator.c_LocalBuilder;
						object[] array = new object[2];
						array[0] = localType;
						obj = constructorInfo.Invoke(array);
					}
				}
				else
				{
					ConstructorInfo constructorInfo2 = CecilILGenerator.c_LocalBuilder;
					object[] array2 = new object[3];
					array2[0] = count;
					array2[1] = localType;
					obj = constructorInfo2.Invoke(array2);
				}
			}
			else
			{
				obj = CecilILGenerator.c_LocalBuilder.Invoke(new object[] { count, localType, null, pinned });
			}
			LocalBuilder localBuilder = (LocalBuilder)obj;
			FieldInfo fieldInfo = CecilILGenerator.f_LocalBuilder_position;
			if (fieldInfo != null)
			{
				fieldInfo.SetValue(localBuilder, (ushort)count);
			}
			FieldInfo fieldInfo2 = CecilILGenerator.f_LocalBuilder_is_pinned;
			if (fieldInfo2 != null)
			{
				fieldInfo2.SetValue(localBuilder, pinned);
			}
			TypeReference typeReference = this._(localType);
			if (pinned)
			{
				typeReference = new PinnedType(typeReference);
			}
			VariableDefinition variableDefinition = new VariableDefinition(typeReference);
			this.IL.Body.Variables.Add(variableDefinition);
			this._Variables[localBuilder] = variableDefinition;
			return localBuilder;
		}

		// Token: 0x06002E99 RID: 11929 RVA: 0x000A16BA File Offset: 0x0009F8BA
		private void Emit(Instruction ins)
		{
			ins.Offset = this._ILOffset;
			this._ILOffset += ins.GetSize();
			this.IL.Append(this.ProcessLabels(ins));
		}

		// Token: 0x06002E9A RID: 11930 RVA: 0x000A16ED File Offset: 0x0009F8ED
		public override void Emit(global::System.Reflection.Emit.OpCode opcode)
		{
			this.Emit(this.IL.Create(CecilILGenerator._(opcode)));
		}

		// Token: 0x06002E9B RID: 11931 RVA: 0x000A1706 File Offset: 0x0009F906
		public override void Emit(global::System.Reflection.Emit.OpCode opcode, byte arg)
		{
			if (opcode.OperandType == global::System.Reflection.Emit.OperandType.ShortInlineVar || opcode.OperandType == global::System.Reflection.Emit.OperandType.InlineVar)
			{
				this._EmitInlineVar(CecilILGenerator._(opcode), (int)arg);
				return;
			}
			this.Emit(this.IL.Create(CecilILGenerator._(opcode), arg));
		}

		// Token: 0x06002E9C RID: 11932 RVA: 0x000A1744 File Offset: 0x0009F944
		public override void Emit(global::System.Reflection.Emit.OpCode opcode, sbyte arg)
		{
			if (opcode.OperandType == global::System.Reflection.Emit.OperandType.ShortInlineVar || opcode.OperandType == global::System.Reflection.Emit.OperandType.InlineVar)
			{
				this._EmitInlineVar(CecilILGenerator._(opcode), (int)arg);
				return;
			}
			this.Emit(this.IL.Create(CecilILGenerator._(opcode), arg));
		}

		// Token: 0x06002E9D RID: 11933 RVA: 0x000A1782 File Offset: 0x0009F982
		public override void Emit(global::System.Reflection.Emit.OpCode opcode, short arg)
		{
			if (opcode.OperandType == global::System.Reflection.Emit.OperandType.ShortInlineVar || opcode.OperandType == global::System.Reflection.Emit.OperandType.InlineVar)
			{
				this._EmitInlineVar(CecilILGenerator._(opcode), (int)arg);
				return;
			}
			this.Emit(this.IL.Create(CecilILGenerator._(opcode), (int)arg));
		}

		// Token: 0x06002E9E RID: 11934 RVA: 0x000A17C0 File Offset: 0x0009F9C0
		public override void Emit(global::System.Reflection.Emit.OpCode opcode, int arg)
		{
			if (opcode.OperandType == global::System.Reflection.Emit.OperandType.ShortInlineVar || opcode.OperandType == global::System.Reflection.Emit.OperandType.InlineVar)
			{
				this._EmitInlineVar(CecilILGenerator._(opcode), arg);
				return;
			}
			string name = opcode.Name;
			if (name != null && name.EndsWith(".s", StringComparison.Ordinal))
			{
				this.Emit(this.IL.Create(CecilILGenerator._(opcode), (sbyte)arg));
				return;
			}
			this.Emit(this.IL.Create(CecilILGenerator._(opcode), arg));
		}

		// Token: 0x06002E9F RID: 11935 RVA: 0x000A183E File Offset: 0x0009FA3E
		public override void Emit(global::System.Reflection.Emit.OpCode opcode, long arg)
		{
			this.Emit(this.IL.Create(CecilILGenerator._(opcode), arg));
		}

		// Token: 0x06002EA0 RID: 11936 RVA: 0x000A1858 File Offset: 0x0009FA58
		public override void Emit(global::System.Reflection.Emit.OpCode opcode, float arg)
		{
			this.Emit(this.IL.Create(CecilILGenerator._(opcode), arg));
		}

		// Token: 0x06002EA1 RID: 11937 RVA: 0x000A1872 File Offset: 0x0009FA72
		public override void Emit(global::System.Reflection.Emit.OpCode opcode, double arg)
		{
			this.Emit(this.IL.Create(CecilILGenerator._(opcode), arg));
		}

		// Token: 0x06002EA2 RID: 11938 RVA: 0x000A188C File Offset: 0x0009FA8C
		public override void Emit(global::System.Reflection.Emit.OpCode opcode, string str)
		{
			this.Emit(this.IL.Create(CecilILGenerator._(opcode), str));
		}

		// Token: 0x06002EA3 RID: 11939 RVA: 0x000A18A6 File Offset: 0x0009FAA6
		public override void Emit(global::System.Reflection.Emit.OpCode opcode, Type cls)
		{
			this.Emit(this.IL.Create(CecilILGenerator._(opcode), this._(cls)));
		}

		// Token: 0x06002EA4 RID: 11940 RVA: 0x000A18C6 File Offset: 0x0009FAC6
		public override void Emit(global::System.Reflection.Emit.OpCode opcode, FieldInfo field)
		{
			this.Emit(this.IL.Create(CecilILGenerator._(opcode), this._(field)));
		}

		// Token: 0x06002EA5 RID: 11941 RVA: 0x000A18E6 File Offset: 0x0009FAE6
		public override void Emit(global::System.Reflection.Emit.OpCode opcode, ConstructorInfo con)
		{
			this.Emit(this.IL.Create(CecilILGenerator._(opcode), this._(con)));
		}

		// Token: 0x06002EA6 RID: 11942 RVA: 0x000A18E6 File Offset: 0x0009FAE6
		public override void Emit(global::System.Reflection.Emit.OpCode opcode, MethodInfo meth)
		{
			this.Emit(this.IL.Create(CecilILGenerator._(opcode), this._(meth)));
		}

		// Token: 0x06002EA7 RID: 11943 RVA: 0x000A1908 File Offset: 0x0009FB08
		public override void Emit(global::System.Reflection.Emit.OpCode opcode, Label label)
		{
			CecilILGenerator.LabelInfo labelInfo = this._(label);
			Instruction instruction = this.IL.Create(CecilILGenerator._(opcode), this._(label).Instruction);
			labelInfo.Branches.Add(instruction);
			this.Emit(this.ProcessLabels(instruction));
		}

		// Token: 0x06002EA8 RID: 11944 RVA: 0x000A1954 File Offset: 0x0009FB54
		public override void Emit(global::System.Reflection.Emit.OpCode opcode, Label[] labels)
		{
			CecilILGenerator.LabelInfo[] array = (from x in labels.Distinct<Label>().Select<Label, CecilILGenerator.LabelInfo>(new Func<Label, CecilILGenerator.LabelInfo>(this._))
				where x != null
				select x).ToArray<CecilILGenerator.LabelInfo>();
			Instruction instruction = this.IL.Create(CecilILGenerator._(opcode), array.Select<CecilILGenerator.LabelInfo, Instruction>((CecilILGenerator.LabelInfo labelInfo) => labelInfo.Instruction).ToArray<Instruction>());
			CecilILGenerator.LabelInfo[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i].Branches.Add(instruction);
			}
			this.Emit(this.ProcessLabels(instruction));
		}

		// Token: 0x06002EA9 RID: 11945 RVA: 0x000A1A09 File Offset: 0x0009FC09
		public override void Emit(global::System.Reflection.Emit.OpCode opcode, LocalBuilder local)
		{
			this.Emit(this.IL.Create(CecilILGenerator._(opcode), this._(local)));
		}

		// Token: 0x06002EAA RID: 11946 RVA: 0x000A1A29 File Offset: 0x0009FC29
		public override void Emit(global::System.Reflection.Emit.OpCode opcode, SignatureHelper signature)
		{
			this.Emit(this.IL.Create(CecilILGenerator._(opcode), this.IL.Body.Method.Module.ImportCallSite(signature)));
		}

		// Token: 0x06002EAB RID: 11947 RVA: 0x000A1A5D File Offset: 0x0009FC5D
		public void Emit(global::System.Reflection.Emit.OpCode opcode, ICallSiteGenerator signature)
		{
			this.Emit(this.IL.Create(CecilILGenerator._(opcode), this.IL.Body.Method.Module.ImportCallSite(signature)));
		}

		// Token: 0x06002EAC RID: 11948 RVA: 0x000A1A94 File Offset: 0x0009FC94
		private void _EmitInlineVar(Mono.Cecil.Cil.OpCode opcode, int index)
		{
			switch (opcode.OperandType)
			{
			case Mono.Cecil.Cil.OperandType.InlineVar:
			case Mono.Cecil.Cil.OperandType.ShortInlineVar:
				this.Emit(this.IL.Create(opcode, this.IL.Body.Variables[index]));
				return;
			case Mono.Cecil.Cil.OperandType.InlineArg:
			case Mono.Cecil.Cil.OperandType.ShortInlineArg:
				this.Emit(this.IL.Create(opcode, this.IL.Body.Method.Parameters[index]));
				return;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(41, 3);
			defaultInterpolatedStringHandler.AppendLiteral("Unsupported SRE InlineVar -> Cecil ");
			defaultInterpolatedStringHandler.AppendFormatted<Mono.Cecil.Cil.OperandType>(opcode.OperandType);
			defaultInterpolatedStringHandler.AppendLiteral(" for ");
			defaultInterpolatedStringHandler.AppendFormatted<Mono.Cecil.Cil.OpCode>(opcode);
			defaultInterpolatedStringHandler.AppendLiteral(" ");
			defaultInterpolatedStringHandler.AppendFormatted<int>(index);
			throw new NotSupportedException(defaultInterpolatedStringHandler.ToStringAndClear());
		}

		// Token: 0x06002EAD RID: 11949 RVA: 0x000A18E6 File Offset: 0x0009FAE6
		public override void EmitCall(global::System.Reflection.Emit.OpCode opcode, MethodInfo methodInfo, [Nullable(new byte[] { 2, 1 })] Type[] optionalParameterTypes)
		{
			this.Emit(this.IL.Create(CecilILGenerator._(opcode), this._(methodInfo)));
		}

		// Token: 0x06002EAE RID: 11950 RVA: 0x00003BBE File Offset: 0x00001DBE
		[NullableContext(2)]
		public override void EmitCalli(global::System.Reflection.Emit.OpCode opcode, CallingConventions callingConvention, Type returnType, [Nullable(new byte[] { 2, 1 })] Type[] parameterTypes, [Nullable(new byte[] { 2, 1 })] Type[] optionalParameterTypes)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06002EAF RID: 11951 RVA: 0x00003BBE File Offset: 0x00001DBE
		[NullableContext(2)]
		public override void EmitCalli(global::System.Reflection.Emit.OpCode opcode, CallingConvention unmanagedCallConv, Type returnType, [Nullable(new byte[] { 2, 1 })] Type[] parameterTypes)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06002EB0 RID: 11952 RVA: 0x000A1B80 File Offset: 0x0009FD80
		public override void EmitWriteLine(FieldInfo fld)
		{
			if (fld.IsStatic)
			{
				this.Emit(this.IL.Create(Mono.Cecil.Cil.OpCodes.Ldsfld, this._(fld)));
			}
			else
			{
				this.Emit(this.IL.Create(Mono.Cecil.Cil.OpCodes.Ldarg_0));
				this.Emit(this.IL.Create(Mono.Cecil.Cil.OpCodes.Ldfld, this._(fld)));
			}
			this.Emit(this.IL.Create(Mono.Cecil.Cil.OpCodes.Call, this._(typeof(Console).GetMethod("WriteLine", new Type[] { fld.FieldType }))));
		}

		// Token: 0x06002EB1 RID: 11953 RVA: 0x000A1C28 File Offset: 0x0009FE28
		public override void EmitWriteLine(LocalBuilder localBuilder)
		{
			this.Emit(this.IL.Create(Mono.Cecil.Cil.OpCodes.Ldloc, this._(localBuilder)));
			this.Emit(this.IL.Create(Mono.Cecil.Cil.OpCodes.Call, this._(typeof(Console).GetMethod("WriteLine", new Type[] { localBuilder.LocalType }))));
		}

		// Token: 0x06002EB2 RID: 11954 RVA: 0x000A1C94 File Offset: 0x0009FE94
		public override void EmitWriteLine(string value)
		{
			this.Emit(this.IL.Create(Mono.Cecil.Cil.OpCodes.Ldstr, value));
			this.Emit(this.IL.Create(Mono.Cecil.Cil.OpCodes.Call, this._(typeof(Console).GetMethod("WriteLine", new Type[] { typeof(string) }))));
		}

		// Token: 0x06002EB3 RID: 11955 RVA: 0x000A1CFC File Offset: 0x0009FEFC
		public override void ThrowException(Type excType)
		{
			ILProcessor il = this.IL;
			Mono.Cecil.Cil.OpCode newobj = Mono.Cecil.Cil.OpCodes.Newobj;
			ConstructorInfo constructor = excType.GetConstructor(Type.EmptyTypes);
			if (constructor == null)
			{
				throw new InvalidOperationException("No default constructor");
			}
			this.Emit(il.Create(newobj, this._(constructor)));
			this.Emit(this.IL.Create(Mono.Cecil.Cil.OpCodes.Throw));
		}

		// Token: 0x06002EB4 RID: 11956 RVA: 0x000A1D58 File Offset: 0x0009FF58
		public override Label BeginExceptionBlock()
		{
			CecilILGenerator.ExceptionHandlerChain exceptionHandlerChain = new CecilILGenerator.ExceptionHandlerChain(this);
			this._ExceptionHandlers.Push(exceptionHandlerChain);
			return exceptionHandlerChain.SkipAll;
		}

		// Token: 0x06002EB5 RID: 11957 RVA: 0x000A1D7E File Offset: 0x0009FF7E
		public override void BeginCatchBlock(Type exceptionType)
		{
			this._ExceptionHandlers.Peek().BeginHandler(ExceptionHandlerType.Catch).ExceptionType = ((exceptionType == null) ? null : this._(exceptionType));
		}

		// Token: 0x06002EB6 RID: 11958 RVA: 0x000A1DA3 File Offset: 0x0009FFA3
		public override void BeginExceptFilterBlock()
		{
			this._ExceptionHandlers.Peek().BeginHandler(ExceptionHandlerType.Filter);
		}

		// Token: 0x06002EB7 RID: 11959 RVA: 0x000A1DB7 File Offset: 0x0009FFB7
		public override void BeginFaultBlock()
		{
			this._ExceptionHandlers.Peek().BeginHandler(ExceptionHandlerType.Fault);
		}

		// Token: 0x06002EB8 RID: 11960 RVA: 0x000A1DCB File Offset: 0x0009FFCB
		public override void BeginFinallyBlock()
		{
			this._ExceptionHandlers.Peek().BeginHandler(ExceptionHandlerType.Finally);
		}

		// Token: 0x06002EB9 RID: 11961 RVA: 0x000A1DDF File Offset: 0x0009FFDF
		public override void EndExceptionBlock()
		{
			this._ExceptionHandlers.Pop().End();
		}

		// Token: 0x06002EBA RID: 11962 RVA: 0x000193CD File Offset: 0x000175CD
		public override void BeginScope()
		{
		}

		// Token: 0x06002EBB RID: 11963 RVA: 0x000193CD File Offset: 0x000175CD
		public override void EndScope()
		{
		}

		// Token: 0x06002EBC RID: 11964 RVA: 0x000193CD File Offset: 0x000175CD
		public override void UsingNamespace(string usingNamespace)
		{
		}

		// Token: 0x04003B08 RID: 15112
		private static readonly Type t_LocalBuilder = Type.GetType("System.Reflection.Emit.RuntimeLocalBuilder") ?? typeof(LocalBuilder);

		// Token: 0x04003B09 RID: 15113
		private static readonly ConstructorInfo c_LocalBuilder = (from c in CecilILGenerator.t_LocalBuilder.GetConstructors(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
			orderby c.GetParameters().Length descending
			select c).First<ConstructorInfo>();

		// Token: 0x04003B0A RID: 15114
		[Nullable(2)]
		private static readonly FieldInfo f_LocalBuilder_position = CecilILGenerator.t_LocalBuilder.GetField("position", BindingFlags.Instance | BindingFlags.NonPublic);

		// Token: 0x04003B0B RID: 15115
		[Nullable(2)]
		private static readonly FieldInfo f_LocalBuilder_is_pinned = CecilILGenerator.t_LocalBuilder.GetField("is_pinned", BindingFlags.Instance | BindingFlags.NonPublic);

		// Token: 0x04003B0C RID: 15116
		private static int c_LocalBuilder_params = CecilILGenerator.c_LocalBuilder.GetParameters().Length;

		// Token: 0x04003B0D RID: 15117
		private static readonly Dictionary<short, Mono.Cecil.Cil.OpCode> _MCCOpCodes = new Dictionary<short, Mono.Cecil.Cil.OpCode>();

		// Token: 0x04003B0E RID: 15118
		private static Label NullLabel;

		// Token: 0x04003B10 RID: 15120
		private readonly Dictionary<Label, CecilILGenerator.LabelInfo> _LabelInfos = new Dictionary<Label, CecilILGenerator.LabelInfo>();

		// Token: 0x04003B11 RID: 15121
		private readonly List<CecilILGenerator.LabelInfo> _LabelsToMark = new List<CecilILGenerator.LabelInfo>();

		// Token: 0x04003B12 RID: 15122
		private readonly List<CecilILGenerator.LabelledExceptionHandler> _ExceptionHandlersToMark = new List<CecilILGenerator.LabelledExceptionHandler>();

		// Token: 0x04003B13 RID: 15123
		private readonly Dictionary<LocalBuilder, VariableDefinition> _Variables = new Dictionary<LocalBuilder, VariableDefinition>();

		// Token: 0x04003B14 RID: 15124
		private readonly Stack<CecilILGenerator.ExceptionHandlerChain> _ExceptionHandlers = new Stack<CecilILGenerator.ExceptionHandlerChain>();

		// Token: 0x04003B15 RID: 15125
		private int labelCounter;

		// Token: 0x04003B16 RID: 15126
		private int _ILOffset;

		// Token: 0x020008CB RID: 2251
		[Nullable(0)]
		private class LabelInfo
		{
			// Token: 0x04003B17 RID: 15127
			public bool Emitted;

			// Token: 0x04003B18 RID: 15128
			public Instruction Instruction = Instruction.Create(Mono.Cecil.Cil.OpCodes.Nop);

			// Token: 0x04003B19 RID: 15129
			public readonly List<Instruction> Branches = new List<Instruction>();
		}

		// Token: 0x020008CC RID: 2252
		[NullableContext(0)]
		private class LabelledExceptionHandler
		{
			// Token: 0x04003B1A RID: 15130
			public Label TryStart = CecilILGenerator.NullLabel;

			// Token: 0x04003B1B RID: 15131
			public Label TryEnd = CecilILGenerator.NullLabel;

			// Token: 0x04003B1C RID: 15132
			public Label HandlerStart = CecilILGenerator.NullLabel;

			// Token: 0x04003B1D RID: 15133
			public Label HandlerEnd = CecilILGenerator.NullLabel;

			// Token: 0x04003B1E RID: 15134
			public Label FilterStart = CecilILGenerator.NullLabel;

			// Token: 0x04003B1F RID: 15135
			public ExceptionHandlerType HandlerType;

			// Token: 0x04003B20 RID: 15136
			[Nullable(2)]
			public TypeReference ExceptionType;
		}

		// Token: 0x020008CD RID: 2253
		[Nullable(0)]
		private class ExceptionHandlerChain
		{
			// Token: 0x06002EBF RID: 11967 RVA: 0x000A1E53 File Offset: 0x000A0053
			public ExceptionHandlerChain(CecilILGenerator il)
			{
				this.IL = il;
				this._Start = il.DefineLabel();
				il.MarkLabel(this._Start);
				this.SkipAll = il.DefineLabel();
			}

			// Token: 0x06002EC0 RID: 11968 RVA: 0x000A1E88 File Offset: 0x000A0088
			public CecilILGenerator.LabelledExceptionHandler BeginHandler(ExceptionHandlerType type)
			{
				CecilILGenerator.LabelledExceptionHandler labelledExceptionHandler = (this._Prev = this._Handler);
				if (labelledExceptionHandler != null)
				{
					this.EndHandler(labelledExceptionHandler);
				}
				this.IL.Emit(global::System.Reflection.Emit.OpCodes.Leave, this._SkipHandler = this.IL.DefineLabel());
				Label label = this.IL.DefineLabel();
				this.IL.MarkLabel(label);
				CecilILGenerator.LabelledExceptionHandler labelledExceptionHandler2 = new CecilILGenerator.LabelledExceptionHandler();
				labelledExceptionHandler2.TryStart = this._Start;
				labelledExceptionHandler2.TryEnd = label;
				labelledExceptionHandler2.HandlerType = type;
				labelledExceptionHandler2.HandlerEnd = this._SkipHandler;
				CecilILGenerator.LabelledExceptionHandler labelledExceptionHandler3 = labelledExceptionHandler2;
				this._Handler = labelledExceptionHandler2;
				CecilILGenerator.LabelledExceptionHandler labelledExceptionHandler4 = labelledExceptionHandler3;
				if (type == ExceptionHandlerType.Filter)
				{
					labelledExceptionHandler4.FilterStart = label;
				}
				else
				{
					labelledExceptionHandler4.HandlerStart = label;
				}
				return labelledExceptionHandler4;
			}

			// Token: 0x06002EC1 RID: 11969 RVA: 0x000A1F38 File Offset: 0x000A0138
			public void EndHandler(CecilILGenerator.LabelledExceptionHandler handler)
			{
				Label skipHandler = this._SkipHandler;
				ExceptionHandlerType handlerType = handler.HandlerType;
				if (handlerType != ExceptionHandlerType.Filter)
				{
					if (handlerType != ExceptionHandlerType.Finally)
					{
						this.IL.Emit(global::System.Reflection.Emit.OpCodes.Leave, skipHandler);
					}
					else
					{
						this.IL.Emit(global::System.Reflection.Emit.OpCodes.Endfinally);
					}
				}
				else
				{
					this.IL.Emit(global::System.Reflection.Emit.OpCodes.Endfilter);
				}
				this.IL.MarkLabel(skipHandler);
				this.IL._ExceptionHandlersToMark.Add(handler);
			}

			// Token: 0x06002EC2 RID: 11970 RVA: 0x000A1FAF File Offset: 0x000A01AF
			public void End()
			{
				CecilILGenerator.LabelledExceptionHandler handler = this._Handler;
				if (handler == null)
				{
					throw new InvalidOperationException("Cannot end when there is no current handler!");
				}
				this.EndHandler(handler);
				this.IL.MarkLabel(this.SkipAll);
			}

			// Token: 0x04003B21 RID: 15137
			private readonly CecilILGenerator IL;

			// Token: 0x04003B22 RID: 15138
			private readonly Label _Start;

			// Token: 0x04003B23 RID: 15139
			public readonly Label SkipAll;

			// Token: 0x04003B24 RID: 15140
			private Label _SkipHandler;

			// Token: 0x04003B25 RID: 15141
			[Nullable(2)]
			private CecilILGenerator.LabelledExceptionHandler _Prev;

			// Token: 0x04003B26 RID: 15142
			[Nullable(2)]
			private CecilILGenerator.LabelledExceptionHandler _Handler;
		}
	}
}
