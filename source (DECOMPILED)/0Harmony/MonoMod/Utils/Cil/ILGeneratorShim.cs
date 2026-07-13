using System;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using Mono.Cecil;
using Mono.Cecil.Cil;

namespace MonoMod.Utils.Cil
{
	// Token: 0x020008CF RID: 2255
	[NullableContext(1)]
	[Nullable(0)]
	internal abstract class ILGeneratorShim
	{
		// Token: 0x17000830 RID: 2096
		// (get) Token: 0x06002EC8 RID: 11976
		public abstract int ILOffset { get; }

		// Token: 0x06002EC9 RID: 11977
		public abstract void BeginCatchBlock(Type exceptionType);

		// Token: 0x06002ECA RID: 11978
		public abstract void BeginExceptFilterBlock();

		// Token: 0x06002ECB RID: 11979
		public abstract Label BeginExceptionBlock();

		// Token: 0x06002ECC RID: 11980
		public abstract void BeginFaultBlock();

		// Token: 0x06002ECD RID: 11981
		public abstract void BeginFinallyBlock();

		// Token: 0x06002ECE RID: 11982
		public abstract void BeginScope();

		// Token: 0x06002ECF RID: 11983
		public abstract LocalBuilder DeclareLocal(Type localType);

		// Token: 0x06002ED0 RID: 11984
		public abstract LocalBuilder DeclareLocal(Type localType, bool pinned);

		// Token: 0x06002ED1 RID: 11985
		public abstract Label DefineLabel();

		// Token: 0x06002ED2 RID: 11986
		public abstract void Emit(global::System.Reflection.Emit.OpCode opcode);

		// Token: 0x06002ED3 RID: 11987
		public abstract void Emit(global::System.Reflection.Emit.OpCode opcode, byte arg);

		// Token: 0x06002ED4 RID: 11988
		public abstract void Emit(global::System.Reflection.Emit.OpCode opcode, double arg);

		// Token: 0x06002ED5 RID: 11989
		public abstract void Emit(global::System.Reflection.Emit.OpCode opcode, short arg);

		// Token: 0x06002ED6 RID: 11990
		public abstract void Emit(global::System.Reflection.Emit.OpCode opcode, int arg);

		// Token: 0x06002ED7 RID: 11991
		public abstract void Emit(global::System.Reflection.Emit.OpCode opcode, long arg);

		// Token: 0x06002ED8 RID: 11992
		public abstract void Emit(global::System.Reflection.Emit.OpCode opcode, ConstructorInfo con);

		// Token: 0x06002ED9 RID: 11993
		public abstract void Emit(global::System.Reflection.Emit.OpCode opcode, Label label);

		// Token: 0x06002EDA RID: 11994
		public abstract void Emit(global::System.Reflection.Emit.OpCode opcode, Label[] labels);

		// Token: 0x06002EDB RID: 11995
		public abstract void Emit(global::System.Reflection.Emit.OpCode opcode, LocalBuilder local);

		// Token: 0x06002EDC RID: 11996
		public abstract void Emit(global::System.Reflection.Emit.OpCode opcode, SignatureHelper signature);

		// Token: 0x06002EDD RID: 11997
		public abstract void Emit(global::System.Reflection.Emit.OpCode opcode, FieldInfo field);

		// Token: 0x06002EDE RID: 11998
		public abstract void Emit(global::System.Reflection.Emit.OpCode opcode, MethodInfo meth);

		// Token: 0x06002EDF RID: 11999
		public abstract void Emit(global::System.Reflection.Emit.OpCode opcode, sbyte arg);

		// Token: 0x06002EE0 RID: 12000
		public abstract void Emit(global::System.Reflection.Emit.OpCode opcode, float arg);

		// Token: 0x06002EE1 RID: 12001
		public abstract void Emit(global::System.Reflection.Emit.OpCode opcode, string str);

		// Token: 0x06002EE2 RID: 12002
		public abstract void Emit(global::System.Reflection.Emit.OpCode opcode, Type cls);

		// Token: 0x06002EE3 RID: 12003
		public abstract void EmitCall(global::System.Reflection.Emit.OpCode opcode, MethodInfo methodInfo, [Nullable(new byte[] { 2, 1 })] Type[] optionalParameterTypes);

		// Token: 0x06002EE4 RID: 12004
		[NullableContext(2)]
		public abstract void EmitCalli(global::System.Reflection.Emit.OpCode opcode, CallingConventions callingConvention, Type returnType, [Nullable(new byte[] { 2, 1 })] Type[] parameterTypes, [Nullable(new byte[] { 2, 1 })] Type[] optionalParameterTypes);

		// Token: 0x06002EE5 RID: 12005
		[NullableContext(2)]
		public abstract void EmitCalli(global::System.Reflection.Emit.OpCode opcode, CallingConvention unmanagedCallConv, Type returnType, [Nullable(new byte[] { 2, 1 })] Type[] parameterTypes);

		// Token: 0x06002EE6 RID: 12006
		public abstract void EmitWriteLine(LocalBuilder localBuilder);

		// Token: 0x06002EE7 RID: 12007
		public abstract void EmitWriteLine(FieldInfo fld);

		// Token: 0x06002EE8 RID: 12008
		public abstract void EmitWriteLine(string value);

		// Token: 0x06002EE9 RID: 12009
		public abstract void EndExceptionBlock();

		// Token: 0x06002EEA RID: 12010
		public abstract void EndScope();

		// Token: 0x06002EEB RID: 12011
		public abstract void MarkLabel(Label loc);

		// Token: 0x06002EEC RID: 12012
		public abstract void ThrowException(Type excType);

		// Token: 0x06002EED RID: 12013
		public abstract void UsingNamespace(string usingNamespace);

		// Token: 0x06002EEE RID: 12014 RVA: 0x000A1FFB File Offset: 0x000A01FB
		public ILGenerator GetProxy()
		{
			return (ILGenerator)ILGeneratorShim.ILGeneratorBuilder.GenerateProxy().MakeGenericType(new Type[] { base.GetType() }).GetConstructors()[0].Invoke(new object[] { this });
		}

		// Token: 0x06002EEF RID: 12015 RVA: 0x000A2031 File Offset: 0x000A0231
		public static Type GetProxyType<[Nullable(0)] TShim>() where TShim : ILGeneratorShim
		{
			return ILGeneratorShim.GetProxyType(typeof(TShim));
		}

		// Token: 0x06002EF0 RID: 12016 RVA: 0x000A2042 File Offset: 0x000A0242
		public static Type GetProxyType(Type tShim)
		{
			return ILGeneratorShim.GenericProxyType.MakeGenericType(new Type[] { tShim });
		}

		// Token: 0x17000831 RID: 2097
		// (get) Token: 0x06002EF1 RID: 12017 RVA: 0x000A2058 File Offset: 0x000A0258
		public static Type GenericProxyType
		{
			get
			{
				return ILGeneratorShim.ILGeneratorBuilder.GenerateProxy();
			}
		}

		// Token: 0x020008D0 RID: 2256
		[Nullable(0)]
		internal static class ILGeneratorBuilder
		{
			// Token: 0x06002EF3 RID: 12019 RVA: 0x000A2060 File Offset: 0x000A0260
			public static Type GenerateProxy()
			{
				if (ILGeneratorShim.ILGeneratorBuilder.ProxyType != null)
				{
					return ILGeneratorShim.ILGeneratorBuilder.ProxyType;
				}
				Type typeFromHandle = typeof(ILGenerator);
				Type typeFromHandle2 = typeof(ILGeneratorShim);
				Assembly assembly;
				using (ModuleDefinition moduleDefinition = ModuleDefinition.CreateModule("MonoMod.Utils.Cil.ILGeneratorProxy", new ModuleParameters
				{
					Kind = ModuleKind.Dll,
					ReflectionImporterProvider = MMReflectionImporter.Provider
				}))
				{
					CustomAttribute customAttribute = new CustomAttribute(moduleDefinition.ImportReference(DynamicMethodDefinition.c_IgnoresAccessChecksToAttribute));
					customAttribute.ConstructorArguments.Add(new CustomAttributeArgument(moduleDefinition.TypeSystem.String, typeof(ILGeneratorShim).Assembly.GetName().Name));
					moduleDefinition.Assembly.CustomAttributes.Add(customAttribute);
					TypeDefinition typeDefinition = new TypeDefinition("MonoMod.Utils.Cil", "ILGeneratorProxy", Mono.Cecil.TypeAttributes.Public)
					{
						BaseType = moduleDefinition.ImportReference(typeFromHandle)
					};
					moduleDefinition.Types.Add(typeDefinition);
					TypeReference typeReference = moduleDefinition.ImportReference(typeFromHandle2);
					GenericParameter genericParameter = new GenericParameter("TTarget", typeDefinition);
					genericParameter.Constraints.Add(new GenericParameterConstraint(typeReference));
					typeDefinition.GenericParameters.Add(genericParameter);
					FieldDefinition fieldDefinition = new FieldDefinition("Target", Mono.Cecil.FieldAttributes.Public, genericParameter);
					typeDefinition.Fields.Add(fieldDefinition);
					FieldReference fieldReference = new FieldReference("Target", genericParameter, new GenericInstanceType(typeDefinition)
					{
						GenericArguments = { genericParameter }
					});
					MethodDefinition methodDefinition = new MethodDefinition(".ctor", Mono.Cecil.MethodAttributes.FamANDAssem | Mono.Cecil.MethodAttributes.Family | Mono.Cecil.MethodAttributes.HideBySig | Mono.Cecil.MethodAttributes.SpecialName | Mono.Cecil.MethodAttributes.RTSpecialName, moduleDefinition.TypeSystem.Void);
					methodDefinition.Parameters.Add(new ParameterDefinition(genericParameter));
					typeDefinition.Methods.Add(methodDefinition);
					ILProcessor ilprocessor = methodDefinition.Body.GetILProcessor();
					ilprocessor.Emit(Mono.Cecil.Cil.OpCodes.Ldarg_0);
					ilprocessor.Emit(Mono.Cecil.Cil.OpCodes.Ldarg_1);
					ilprocessor.Emit(Mono.Cecil.Cil.OpCodes.Stfld, fieldReference);
					ilprocessor.Emit(Mono.Cecil.Cil.OpCodes.Ret);
					foreach (MethodInfo methodInfo in typeFromHandle.GetMethods(BindingFlags.Instance | BindingFlags.Public))
					{
						MethodInfo method = typeFromHandle2.GetMethod(methodInfo.Name, (from p in methodInfo.GetParameters()
							select p.ParameterType).ToArray<Type>());
						if (!(method == null))
						{
							MethodDefinition methodDefinition2 = new MethodDefinition(methodInfo.Name, Mono.Cecil.MethodAttributes.FamANDAssem | Mono.Cecil.MethodAttributes.Family | Mono.Cecil.MethodAttributes.Virtual | Mono.Cecil.MethodAttributes.HideBySig, moduleDefinition.ImportReference(methodInfo.ReturnType))
							{
								HasThis = true
							};
							foreach (ParameterInfo parameterInfo in methodInfo.GetParameters())
							{
								methodDefinition2.Parameters.Add(new ParameterDefinition(moduleDefinition.ImportReference(parameterInfo.ParameterType)));
							}
							typeDefinition.Methods.Add(methodDefinition2);
							ilprocessor = methodDefinition2.Body.GetILProcessor();
							ilprocessor.Emit(Mono.Cecil.Cil.OpCodes.Ldarg_0);
							ilprocessor.Emit(Mono.Cecil.Cil.OpCodes.Ldfld, fieldReference);
							foreach (ParameterDefinition parameterDefinition in methodDefinition2.Parameters)
							{
								ilprocessor.Emit(Mono.Cecil.Cil.OpCodes.Ldarg, parameterDefinition);
							}
							ilprocessor.Emit(method.IsVirtual ? Mono.Cecil.Cil.OpCodes.Callvirt : Mono.Cecil.Cil.OpCodes.Call, ilprocessor.Body.Method.Module.ImportReference(method));
							ilprocessor.Emit(Mono.Cecil.Cil.OpCodes.Ret);
						}
					}
					assembly = ReflectionHelper.Load(moduleDefinition);
					assembly.SetMonoCorlibInternal(true);
				}
				ResolveEventHandler resolveEventHandler = delegate(object asmSender, ResolveEventArgs asmArgs)
				{
					if (new AssemblyName(asmArgs.Name).Name == typeof(ILGeneratorShim.ILGeneratorBuilder).Assembly.GetName().Name)
					{
						return typeof(ILGeneratorShim.ILGeneratorBuilder).Assembly;
					}
					return null;
				};
				AppDomain.CurrentDomain.AssemblyResolve += resolveEventHandler;
				try
				{
					ILGeneratorShim.ILGeneratorBuilder.ProxyType = assembly.GetType("MonoMod.Utils.Cil.ILGeneratorProxy");
				}
				finally
				{
					AppDomain.CurrentDomain.AssemblyResolve -= resolveEventHandler;
				}
				if (ILGeneratorShim.ILGeneratorBuilder.ProxyType == null)
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append("Couldn't find ILGeneratorShim proxy \"").Append("MonoMod.Utils.Cil.ILGeneratorProxy").Append("\" in autogenerated \"")
						.Append(assembly.FullName)
						.AppendLine("\"");
					Type[] array;
					Exception[] array2;
					try
					{
						array = assembly.GetTypes();
						array2 = null;
					}
					catch (ReflectionTypeLoadException ex)
					{
						array = ex.Types;
						array2 = new Exception[ex.LoaderExceptions.Length + 1];
						array2[0] = ex;
						for (int k = 0; k < ex.LoaderExceptions.Length; k++)
						{
							array2[k + 1] = ex.LoaderExceptions[k];
						}
					}
					stringBuilder.AppendLine("Listing all types in autogenerated assembly:");
					foreach (Type type in array)
					{
						stringBuilder.AppendLine(((type != null) ? type.FullName : null) ?? "<NULL>");
					}
					if (array2 != null && array2.Length != 0)
					{
						stringBuilder.AppendLine("Listing all exceptions:");
						for (int l = 0; l < array2.Length; l++)
						{
							StringBuilder stringBuilder2 = stringBuilder.Append('#').Append(l).Append(": ");
							Exception ex2 = array2[l];
							stringBuilder2.AppendLine(((ex2 != null) ? ex2.ToString() : null) ?? "NULL");
						}
					}
					throw new InvalidOperationException(stringBuilder.ToString());
				}
				return ILGeneratorShim.ILGeneratorBuilder.ProxyType;
			}

			// Token: 0x04003B2A RID: 15146
			public const string Namespace = "MonoMod.Utils.Cil";

			// Token: 0x04003B2B RID: 15147
			public const string Name = "ILGeneratorProxy";

			// Token: 0x04003B2C RID: 15148
			public const string FullName = "MonoMod.Utils.Cil.ILGeneratorProxy";

			// Token: 0x04003B2D RID: 15149
			public const string TargetName = "Target";

			// Token: 0x04003B2E RID: 15150
			[Nullable(2)]
			private static Type ProxyType;
		}
	}
}
