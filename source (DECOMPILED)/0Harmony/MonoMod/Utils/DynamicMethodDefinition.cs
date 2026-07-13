using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Security;
using Mono.Cecil;
using Mono.Cecil.Cil;
using MonoMod.Utils.Cil;

namespace MonoMod.Utils
{
	// Token: 0x0200086F RID: 2159
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class DynamicMethodDefinition : IDisposable
	{
		// Token: 0x06002BB9 RID: 11193 RVA: 0x00092C58 File Offset: 0x00090E58
		private static void _InitCopier()
		{
			DynamicMethodDefinition._CecilOpCodes1X = new Mono.Cecil.Cil.OpCode[225];
			DynamicMethodDefinition._CecilOpCodes2X = new Mono.Cecil.Cil.OpCode[31];
			FieldInfo[] fields = typeof(Mono.Cecil.Cil.OpCodes).GetFields(BindingFlags.Static | BindingFlags.Public);
			for (int i = 0; i < fields.Length; i++)
			{
				Mono.Cecil.Cil.OpCode opCode = (Mono.Cecil.Cil.OpCode)fields[i].GetValue(null);
				if (opCode.OpCodeType != Mono.Cecil.Cil.OpCodeType.Nternal)
				{
					if (opCode.Size == 1)
					{
						DynamicMethodDefinition._CecilOpCodes1X[(int)opCode.Value] = opCode;
					}
					else
					{
						DynamicMethodDefinition._CecilOpCodes2X[(int)(opCode.Value & 255)] = opCode;
					}
				}
			}
		}

		// Token: 0x06002BBA RID: 11194 RVA: 0x00092CF0 File Offset: 0x00090EF0
		private static void _CopyMethodToDefinition(MethodBase from, MethodDefinition into)
		{
			DynamicMethodDefinition.<>c__DisplayClass3_0 CS$<>8__locals1 = new DynamicMethodDefinition.<>c__DisplayClass3_0();
			CS$<>8__locals1.into = into;
			CS$<>8__locals1.moduleFrom = from.Module;
			global::System.Reflection.MethodBody methodBody = from.GetMethodBody();
			if (methodBody == null)
			{
				throw new NotSupportedException("Body-less method");
			}
			global::System.Reflection.MethodBody methodBody2 = methodBody;
			byte[] ilasByteArray = methodBody2.GetILAsByteArray();
			if (ilasByteArray == null)
			{
				throw new InvalidOperationException();
			}
			byte[] array = ilasByteArray;
			CS$<>8__locals1.moduleTo = CS$<>8__locals1.into.Module;
			CS$<>8__locals1.bodyTo = CS$<>8__locals1.into.Body;
			CS$<>8__locals1.bodyTo.GetILProcessor();
			CS$<>8__locals1.typeArguments = null;
			Type declaringType = from.DeclaringType;
			if (declaringType != null && declaringType.IsGenericType)
			{
				CS$<>8__locals1.typeArguments = from.DeclaringType.GetGenericArguments();
			}
			CS$<>8__locals1.methodArguments = null;
			if (from.IsGenericMethod)
			{
				CS$<>8__locals1.methodArguments = from.GetGenericArguments();
			}
			foreach (LocalVariableInfo localVariableInfo in methodBody2.LocalVariables)
			{
				TypeReference typeReference = CS$<>8__locals1.moduleTo.ImportReference(localVariableInfo.LocalType);
				if (localVariableInfo.IsPinned)
				{
					typeReference = new PinnedType(typeReference);
				}
				CS$<>8__locals1.bodyTo.Variables.Add(new VariableDefinition(typeReference));
			}
			using (BinaryReader binaryReader = new BinaryReader(new MemoryStream(array)))
			{
				Instruction instruction = null;
				while (binaryReader.BaseStream.Position < binaryReader.BaseStream.Length)
				{
					int num = (int)binaryReader.BaseStream.Position;
					Instruction instruction2 = Instruction.Create(Mono.Cecil.Cil.OpCodes.Nop);
					byte b = binaryReader.ReadByte();
					instruction2.OpCode = ((b != 254) ? DynamicMethodDefinition._CecilOpCodes1X[(int)b] : DynamicMethodDefinition._CecilOpCodes2X[(int)binaryReader.ReadByte()]);
					instruction2.Offset = num;
					if (instruction != null)
					{
						instruction.Next = instruction2;
					}
					instruction2.Previous = instruction;
					CS$<>8__locals1.<_CopyMethodToDefinition>g__ReadOperand|0(binaryReader, instruction2);
					CS$<>8__locals1.bodyTo.Instructions.Add(instruction2);
					instruction = instruction2;
				}
			}
			foreach (Instruction instruction3 in CS$<>8__locals1.bodyTo.Instructions)
			{
				Mono.Cecil.Cil.OperandType operandType = instruction3.OpCode.OperandType;
				if (operandType != Mono.Cecil.Cil.OperandType.InlineBrTarget)
				{
					if (operandType == Mono.Cecil.Cil.OperandType.InlineSwitch)
					{
						int[] array2 = (int[])instruction3.Operand;
						Instruction[] array3 = new Instruction[array2.Length];
						for (int i = 0; i < array2.Length; i++)
						{
							array3[i] = CS$<>8__locals1.<_CopyMethodToDefinition>g__GetInstruction|2(array2[i]);
						}
						instruction3.Operand = array3;
						continue;
					}
					if (operandType != Mono.Cecil.Cil.OperandType.ShortInlineBrTarget)
					{
						continue;
					}
				}
				instruction3.Operand = CS$<>8__locals1.<_CopyMethodToDefinition>g__GetInstruction|2((int)instruction3.Operand);
			}
			foreach (ExceptionHandlingClause exceptionHandlingClause in methodBody2.ExceptionHandlingClauses)
			{
				Mono.Cecil.Cil.ExceptionHandler exceptionHandler = new Mono.Cecil.Cil.ExceptionHandler((ExceptionHandlerType)exceptionHandlingClause.Flags);
				CS$<>8__locals1.bodyTo.ExceptionHandlers.Add(exceptionHandler);
				exceptionHandler.TryStart = CS$<>8__locals1.<_CopyMethodToDefinition>g__GetInstruction|2(exceptionHandlingClause.TryOffset);
				exceptionHandler.TryEnd = CS$<>8__locals1.<_CopyMethodToDefinition>g__GetInstruction|2(exceptionHandlingClause.TryOffset + exceptionHandlingClause.TryLength);
				exceptionHandler.FilterStart = ((exceptionHandler.HandlerType != ExceptionHandlerType.Filter) ? null : CS$<>8__locals1.<_CopyMethodToDefinition>g__GetInstruction|2(exceptionHandlingClause.FilterOffset));
				exceptionHandler.HandlerStart = CS$<>8__locals1.<_CopyMethodToDefinition>g__GetInstruction|2(exceptionHandlingClause.HandlerOffset);
				exceptionHandler.HandlerEnd = CS$<>8__locals1.<_CopyMethodToDefinition>g__GetInstruction|2(exceptionHandlingClause.HandlerOffset + exceptionHandlingClause.HandlerLength);
				exceptionHandler.CatchType = ((exceptionHandler.HandlerType != ExceptionHandlerType.Catch) ? null : ((exceptionHandlingClause.CatchType == null) ? null : CS$<>8__locals1.moduleTo.ImportReference(exceptionHandlingClause.CatchType)));
			}
		}

		// Token: 0x06002BBB RID: 11195 RVA: 0x000930F0 File Offset: 0x000912F0
		static DynamicMethodDefinition()
		{
			bool flag;
			if (PlatformDetection.Runtime != RuntimeKind.Mono || DynamicMethodDefinition._IsNewMonoSRE || DynamicMethodDefinition._IsOldMonoSRE)
			{
				if (PlatformDetection.Runtime != RuntimeKind.Mono)
				{
					Type type = typeof(ILGenerator).Assembly.GetType("System.Reflection.Emit.DynamicILGenerator");
					flag = ((type != null) ? type.GetField("m_scope", BindingFlags.Instance | BindingFlags.NonPublic) : null) == null;
				}
				else
				{
					flag = false;
				}
			}
			else
			{
				flag = true;
			}
			DynamicMethodDefinition._PreferCecil = flag;
			DynamicMethodDefinition.c_DebuggableAttribute = typeof(DebuggableAttribute).GetConstructor(new Type[] { typeof(DebuggableAttribute.DebuggingModes) });
			DynamicMethodDefinition.c_UnverifiableCodeAttribute = typeof(UnverifiableCodeAttribute).GetConstructor(ArrayEx.Empty<Type>());
			DynamicMethodDefinition.c_IgnoresAccessChecksToAttribute = typeof(IgnoresAccessChecksToAttribute).GetConstructor(new Type[] { typeof(string) });
			DynamicMethodDefinition.t__IDMDGenerator = typeof(IDMDGenerator);
			DynamicMethodDefinition._DMDGeneratorCache = new ConcurrentDictionary<string, IDMDGenerator>();
			DynamicMethodDefinition._InitCopier();
		}

		// Token: 0x17000804 RID: 2052
		// (get) Token: 0x06002BBC RID: 11196 RVA: 0x00093248 File Offset: 0x00091448
		public static bool IsDynamicILAvailable
		{
			get
			{
				return !DynamicMethodDefinition._PreferCecil;
			}
		}

		// Token: 0x17000805 RID: 2053
		// (get) Token: 0x06002BBD RID: 11197 RVA: 0x00093252 File Offset: 0x00091452
		[Nullable(2)]
		public MethodBase OriginalMethod
		{
			[NullableContext(2)]
			get;
		}

		// Token: 0x17000806 RID: 2054
		// (get) Token: 0x06002BBE RID: 11198 RVA: 0x0009325A File Offset: 0x0009145A
		public MethodDefinition Definition { get; }

		// Token: 0x17000807 RID: 2055
		// (get) Token: 0x06002BBF RID: 11199 RVA: 0x00093262 File Offset: 0x00091462
		public ModuleDefinition Module { get; }

		// Token: 0x17000808 RID: 2056
		// (get) Token: 0x06002BC0 RID: 11200 RVA: 0x0009326A File Offset: 0x0009146A
		[Nullable(2)]
		public string Name
		{
			[NullableContext(2)]
			get;
		}

		// Token: 0x17000809 RID: 2057
		// (get) Token: 0x06002BC1 RID: 11201 RVA: 0x00093272 File Offset: 0x00091472
		// (set) Token: 0x06002BC2 RID: 11202 RVA: 0x0009327A File Offset: 0x0009147A
		public bool Debug { get; set; }

		// Token: 0x06002BC3 RID: 11203 RVA: 0x00093284 File Offset: 0x00091484
		private static bool GetDefaultDebugValue()
		{
			bool flag;
			return Switches.TryGetSwitchEnabled("DMDDebug", out flag) && flag;
		}

		// Token: 0x06002BC4 RID: 11204 RVA: 0x000932A0 File Offset: 0x000914A0
		public DynamicMethodDefinition(MethodBase method)
		{
			Helpers.ThrowIfArgumentNull<MethodBase>(method, "method");
			this.OriginalMethod = method;
			this.Debug = DynamicMethodDefinition.GetDefaultDebugValue();
			ModuleDefinition moduleDefinition;
			MethodDefinition methodDefinition;
			this.LoadFromMethod(method, out moduleDefinition, out methodDefinition);
			this.Module = moduleDefinition;
			this.Definition = methodDefinition;
		}

		// Token: 0x06002BC5 RID: 11205 RVA: 0x000932F4 File Offset: 0x000914F4
		public DynamicMethodDefinition(DynamicMethodDefinition method)
		{
			Helpers.ThrowIfArgumentNull<DynamicMethodDefinition>(method, "method");
			this.OriginalMethod = null;
			this.Debug = DynamicMethodDefinition.GetDefaultDebugValue();
			this.Name = method.Name;
			ModuleDefinition moduleDefinition;
			MethodDefinition methodDefinition;
			this.CreateFromDmd(method, out moduleDefinition, out methodDefinition);
			this.Module = moduleDefinition;
			this.Definition = methodDefinition;
		}

		// Token: 0x06002BC6 RID: 11206 RVA: 0x00093354 File Offset: 0x00091554
		public DynamicMethodDefinition(string name, [Nullable(2)] Type returnType, Type[] parameterTypes)
		{
			Helpers.ThrowIfArgumentNull<string>(name, "name");
			Helpers.ThrowIfArgumentNull<Type[]>(parameterTypes, "parameterTypes");
			this.Name = name;
			this.OriginalMethod = null;
			this.Debug = DynamicMethodDefinition.GetDefaultDebugValue();
			ModuleDefinition moduleDefinition;
			MethodDefinition methodDefinition;
			this._CreateDynModule(name, returnType, parameterTypes, out moduleDefinition, out methodDefinition);
			this.Module = moduleDefinition;
			this.Definition = methodDefinition;
		}

		// Token: 0x06002BC7 RID: 11207 RVA: 0x000933BC File Offset: 0x000915BC
		[MemberNotNull("Definition")]
		public ILProcessor GetILProcessor()
		{
			if (this.Definition == null)
			{
				throw new InvalidOperationException();
			}
			return this.Definition.Body.GetILProcessor();
		}

		// Token: 0x06002BC8 RID: 11208 RVA: 0x000933DC File Offset: 0x000915DC
		[MemberNotNull("Definition")]
		public ILGenerator GetILGenerator()
		{
			if (this.Definition == null)
			{
				throw new InvalidOperationException();
			}
			return new CecilILGenerator(this.Definition.Body.GetILProcessor()).GetProxy();
		}

		// Token: 0x06002BC9 RID: 11209 RVA: 0x00093408 File Offset: 0x00091608
		private void _CreateDynModule(string name, [Nullable(2)] Type returnType, Type[] parameterTypes, out ModuleDefinition Module, out MethodDefinition Definition)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 2);
			defaultInterpolatedStringHandler.AppendLiteral("DMD:DynModule<");
			defaultInterpolatedStringHandler.AppendFormatted(name);
			defaultInterpolatedStringHandler.AppendLiteral(">?");
			defaultInterpolatedStringHandler.AppendFormatted<int>(this.GetHashCode());
			ModuleDefinition moduleDefinition;
			Module = (moduleDefinition = ModuleDefinition.CreateModule(defaultInterpolatedStringHandler.ToStringAndClear(), new ModuleParameters
			{
				Kind = ModuleKind.Dll,
				ReflectionImporterProvider = MMReflectionImporter.ProviderNoDefault
			}));
			ModuleDefinition moduleDefinition2 = moduleDefinition;
			string text = "";
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 2);
			defaultInterpolatedStringHandler.AppendLiteral("DMD<");
			defaultInterpolatedStringHandler.AppendFormatted(name);
			defaultInterpolatedStringHandler.AppendLiteral(">?");
			defaultInterpolatedStringHandler.AppendFormatted<int>(this.GetHashCode());
			TypeDefinition typeDefinition = new TypeDefinition(text, defaultInterpolatedStringHandler.ToStringAndClear(), Mono.Cecil.TypeAttributes.Public);
			moduleDefinition2.Types.Add(typeDefinition);
			MethodDefinition methodDefinition;
			Definition = (methodDefinition = new MethodDefinition(name, Mono.Cecil.MethodAttributes.FamANDAssem | Mono.Cecil.MethodAttributes.Family | Mono.Cecil.MethodAttributes.Static | Mono.Cecil.MethodAttributes.HideBySig, (returnType != null) ? moduleDefinition2.ImportReference(returnType) : moduleDefinition2.TypeSystem.Void));
			MethodDefinition methodDefinition2 = methodDefinition;
			foreach (Type type in parameterTypes)
			{
				methodDefinition2.Parameters.Add(new ParameterDefinition(moduleDefinition2.ImportReference(type)));
			}
			typeDefinition.Methods.Add(methodDefinition2);
		}

		// Token: 0x06002BCA RID: 11210 RVA: 0x00093540 File Offset: 0x00091740
		private void CreateFromDmd(DynamicMethodDefinition src, out ModuleDefinition Module, out MethodDefinition Definition)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 2);
			defaultInterpolatedStringHandler.AppendLiteral("DMD:DynModule<");
			defaultInterpolatedStringHandler.AppendFormatted(src.Name);
			defaultInterpolatedStringHandler.AppendLiteral(">?");
			defaultInterpolatedStringHandler.AppendFormatted<int>(this.GetHashCode());
			ModuleDefinition moduleDefinition;
			Module = (moduleDefinition = ModuleDefinition.CreateModule(defaultInterpolatedStringHandler.ToStringAndClear(), new ModuleParameters
			{
				Kind = ModuleKind.Dll,
				ReflectionImporterProvider = MMReflectionImporter.ProviderNoDefault
			}));
			ModuleDefinition moduleDefinition2 = moduleDefinition;
			string text = "";
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 2);
			defaultInterpolatedStringHandler.AppendLiteral("DMD<");
			defaultInterpolatedStringHandler.AppendFormatted(src.Name);
			defaultInterpolatedStringHandler.AppendLiteral(">?");
			defaultInterpolatedStringHandler.AppendFormatted<int>(this.GetHashCode());
			TypeDefinition typeDefinition = new TypeDefinition(text, defaultInterpolatedStringHandler.ToStringAndClear(), Mono.Cecil.TypeAttributes.Public);
			moduleDefinition2.Types.Add(typeDefinition);
			MethodDefinition methodDefinition = new MethodDefinition(src.Name, Mono.Cecil.MethodAttributes.FamANDAssem | Mono.Cecil.MethodAttributes.Family | Mono.Cecil.MethodAttributes.Static | Mono.Cecil.MethodAttributes.HideBySig, moduleDefinition2.ImportReference(src.Definition.ReturnType));
			typeDefinition.Methods.Add(methodDefinition);
			MethodDefinition methodDefinition2;
			Definition = (methodDefinition2 = src.Definition.Clone(methodDefinition));
			methodDefinition = methodDefinition2;
			methodDefinition.DeclaringType = typeDefinition;
		}

		// Token: 0x06002BCB RID: 11211 RVA: 0x00093658 File Offset: 0x00091858
		private void LoadFromMethod(MethodBase orig, out ModuleDefinition Module, out MethodDefinition def)
		{
			ParameterInfo[] parameters = orig.GetParameters();
			int num = 0;
			Type[] array;
			if (!orig.IsStatic)
			{
				num++;
				array = new Type[parameters.Length + 1];
				array[0] = orig.GetThisParamType();
			}
			else
			{
				array = new Type[parameters.Length];
			}
			for (int i = 0; i < parameters.Length; i++)
			{
				array[i + num] = parameters[i].ParameterType;
			}
			string id = orig.GetID(null, null, true, false, true);
			MethodInfo methodInfo = orig as MethodInfo;
			this._CreateDynModule(id, (methodInfo != null) ? methodInfo.ReturnType : null, array, out Module, out def);
			DynamicMethodDefinition._CopyMethodToDefinition(orig, def);
			if (!orig.IsStatic)
			{
				def.Parameters[0].Name = "this";
			}
			for (int j = 0; j < parameters.Length; j++)
			{
				def.Parameters[j + num].Name = parameters[j].Name;
			}
		}

		// Token: 0x06002BCC RID: 11212 RVA: 0x00093731 File Offset: 0x00091931
		public MethodInfo Generate()
		{
			return this.Generate(null);
		}

		// Token: 0x06002BCD RID: 11213 RVA: 0x0009373C File Offset: 0x0009193C
		public MethodInfo Generate([Nullable(2)] object context)
		{
			object obj;
			string text = (Switches.TryGetSwitchValue("DMDType", out obj) ? (obj as string) : null);
			if (text != null)
			{
				if (text.Equals("dynamicmethod", StringComparison.OrdinalIgnoreCase) || text.Equals("dm", StringComparison.OrdinalIgnoreCase))
				{
					return DMDGenerator<DMDEmitDynamicMethodGenerator>.Generate(this, context);
				}
				if (text.Equals("cecil", StringComparison.OrdinalIgnoreCase) || text.Equals("md", StringComparison.OrdinalIgnoreCase))
				{
					return DMDGenerator<DMDCecilGenerator>.Generate(this, context);
				}
				if (text.Equals("methodbuilder", StringComparison.OrdinalIgnoreCase) || text.Equals("mb", StringComparison.OrdinalIgnoreCase))
				{
					return DMDGenerator<DMDEmitMethodBuilderGenerator>.Generate(this, context);
				}
			}
			if (text != null)
			{
				Type type = ReflectionHelper.GetType(text);
				if (type != null)
				{
					if (!DynamicMethodDefinition.t__IDMDGenerator.IsCompatible(type))
					{
						throw new ArgumentException("Invalid DMDGenerator type: " + text);
					}
					return DynamicMethodDefinition._DMDGeneratorCache.GetOrAdd(text, (string _) => (IDMDGenerator)Activator.CreateInstance(type)).Generate(this, context);
				}
			}
			if (DynamicMethodDefinition._PreferCecil)
			{
				return DMDGenerator<DMDCecilGenerator>.Generate(this, context);
			}
			if (this.Debug)
			{
				return DMDGenerator<DMDEmitMethodBuilderGenerator>.Generate(this, context);
			}
			if (this.Definition.Body.ExceptionHandlers.Any<Mono.Cecil.Cil.ExceptionHandler>(delegate(Mono.Cecil.Cil.ExceptionHandler eh)
			{
				ExceptionHandlerType handlerType = eh.HandlerType;
				return handlerType == ExceptionHandlerType.Filter || handlerType == ExceptionHandlerType.Fault;
			}))
			{
				return DMDGenerator<DMDEmitMethodBuilderGenerator>.Generate(this, context);
			}
			return DMDGenerator<DMDEmitDynamicMethodGenerator>.Generate(this, context);
		}

		// Token: 0x06002BCE RID: 11214 RVA: 0x00093899 File Offset: 0x00091A99
		public void Dispose()
		{
			if (this.isDisposed)
			{
				return;
			}
			this.isDisposed = true;
			ModuleDefinition module = this.Module;
			if (module == null)
			{
				return;
			}
			module.Dispose();
		}

		// Token: 0x06002BCF RID: 11215 RVA: 0x000938BC File Offset: 0x00091ABC
		public string GetDumpName(string type)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 2);
			defaultInterpolatedStringHandler.AppendLiteral("DMDASM.");
			defaultInterpolatedStringHandler.AppendFormatted<int>(this.GUID.GetHashCode(), "X8");
			defaultInterpolatedStringHandler.AppendFormatted(string.IsNullOrEmpty(type) ? "" : ("." + type));
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}

		// Token: 0x040039DC RID: 14812
		private static Mono.Cecil.Cil.OpCode[] _CecilOpCodes1X = null;

		// Token: 0x040039DD RID: 14813
		private static Mono.Cecil.Cil.OpCode[] _CecilOpCodes2X = null;

		// Token: 0x040039DE RID: 14814
		internal static readonly bool _IsNewMonoSRE = PlatformDetection.Runtime == RuntimeKind.Mono && typeof(DynamicMethod).GetField("il_info", BindingFlags.Instance | BindingFlags.NonPublic) != null;

		// Token: 0x040039DF RID: 14815
		internal static readonly bool _IsOldMonoSRE = PlatformDetection.Runtime == RuntimeKind.Mono && !DynamicMethodDefinition._IsNewMonoSRE && typeof(DynamicMethod).GetField("ilgen", BindingFlags.Instance | BindingFlags.NonPublic) != null;

		// Token: 0x040039E0 RID: 14816
		private static bool _PreferCecil;

		// Token: 0x040039E1 RID: 14817
		internal static readonly ConstructorInfo c_DebuggableAttribute;

		// Token: 0x040039E2 RID: 14818
		internal static readonly ConstructorInfo c_UnverifiableCodeAttribute;

		// Token: 0x040039E3 RID: 14819
		internal static readonly ConstructorInfo c_IgnoresAccessChecksToAttribute;

		// Token: 0x040039E4 RID: 14820
		internal static readonly Type t__IDMDGenerator;

		// Token: 0x040039E5 RID: 14821
		internal static readonly ConcurrentDictionary<string, IDMDGenerator> _DMDGeneratorCache;

		// Token: 0x040039EB RID: 14827
		private Guid GUID = Guid.NewGuid();

		// Token: 0x040039EC RID: 14828
		private bool isDisposed;

		// Token: 0x02000870 RID: 2160
		[NullableContext(0)]
		private enum TokenResolutionMode
		{
			// Token: 0x040039EE RID: 14830
			Any,
			// Token: 0x040039EF RID: 14831
			Type,
			// Token: 0x040039F0 RID: 14832
			Method,
			// Token: 0x040039F1 RID: 14833
			Field
		}
	}
}
