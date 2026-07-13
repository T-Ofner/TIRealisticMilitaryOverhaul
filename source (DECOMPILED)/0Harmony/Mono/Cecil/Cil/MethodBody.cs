using System;
using System.Threading;
using Mono.Collections.Generic;

namespace Mono.Cecil.Cil
{
	// Token: 0x020002D3 RID: 723
	internal sealed class MethodBody
	{
		// Token: 0x170004C9 RID: 1225
		// (get) Token: 0x0600128E RID: 4750 RVA: 0x0003AD93 File Offset: 0x00038F93
		public MethodDefinition Method
		{
			get
			{
				return this.method;
			}
		}

		// Token: 0x170004CA RID: 1226
		// (get) Token: 0x0600128F RID: 4751 RVA: 0x0003AD9B File Offset: 0x00038F9B
		// (set) Token: 0x06001290 RID: 4752 RVA: 0x0003ADA3 File Offset: 0x00038FA3
		public int MaxStackSize
		{
			get
			{
				return this.max_stack_size;
			}
			set
			{
				this.max_stack_size = value;
			}
		}

		// Token: 0x170004CB RID: 1227
		// (get) Token: 0x06001291 RID: 4753 RVA: 0x0003ADAC File Offset: 0x00038FAC
		public int CodeSize
		{
			get
			{
				return this.code_size;
			}
		}

		// Token: 0x170004CC RID: 1228
		// (get) Token: 0x06001292 RID: 4754 RVA: 0x0003ADB4 File Offset: 0x00038FB4
		// (set) Token: 0x06001293 RID: 4755 RVA: 0x0003ADBC File Offset: 0x00038FBC
		public bool InitLocals
		{
			get
			{
				return this.init_locals;
			}
			set
			{
				this.init_locals = value;
			}
		}

		// Token: 0x170004CD RID: 1229
		// (get) Token: 0x06001294 RID: 4756 RVA: 0x0003ADC5 File Offset: 0x00038FC5
		// (set) Token: 0x06001295 RID: 4757 RVA: 0x0003ADCD File Offset: 0x00038FCD
		public MetadataToken LocalVarToken
		{
			get
			{
				return this.local_var_token;
			}
			set
			{
				this.local_var_token = value;
			}
		}

		// Token: 0x170004CE RID: 1230
		// (get) Token: 0x06001296 RID: 4758 RVA: 0x0003ADD6 File Offset: 0x00038FD6
		public Collection<Instruction> Instructions
		{
			get
			{
				if (this.instructions == null)
				{
					Interlocked.CompareExchange<Collection<Instruction>>(ref this.instructions, new InstructionCollection(this.method), null);
				}
				return this.instructions;
			}
		}

		// Token: 0x170004CF RID: 1231
		// (get) Token: 0x06001297 RID: 4759 RVA: 0x0003ADFE File Offset: 0x00038FFE
		public bool HasExceptionHandlers
		{
			get
			{
				return !this.exceptions.IsNullOrEmpty<ExceptionHandler>();
			}
		}

		// Token: 0x170004D0 RID: 1232
		// (get) Token: 0x06001298 RID: 4760 RVA: 0x0003AE0E File Offset: 0x0003900E
		public Collection<ExceptionHandler> ExceptionHandlers
		{
			get
			{
				if (this.exceptions == null)
				{
					Interlocked.CompareExchange<Collection<ExceptionHandler>>(ref this.exceptions, new Collection<ExceptionHandler>(), null);
				}
				return this.exceptions;
			}
		}

		// Token: 0x170004D1 RID: 1233
		// (get) Token: 0x06001299 RID: 4761 RVA: 0x0003AE30 File Offset: 0x00039030
		public bool HasVariables
		{
			get
			{
				return !this.variables.IsNullOrEmpty<VariableDefinition>();
			}
		}

		// Token: 0x170004D2 RID: 1234
		// (get) Token: 0x0600129A RID: 4762 RVA: 0x0003AE40 File Offset: 0x00039040
		public Collection<VariableDefinition> Variables
		{
			get
			{
				if (this.variables == null)
				{
					Interlocked.CompareExchange<Collection<VariableDefinition>>(ref this.variables, new VariableDefinitionCollection(this.method), null);
				}
				return this.variables;
			}
		}

		// Token: 0x170004D3 RID: 1235
		// (get) Token: 0x0600129B RID: 4763 RVA: 0x0003AE68 File Offset: 0x00039068
		public ParameterDefinition ThisParameter
		{
			get
			{
				if (this.method == null || this.method.DeclaringType == null)
				{
					throw new NotSupportedException();
				}
				if (!this.method.HasThis)
				{
					return null;
				}
				if (this.this_parameter == null)
				{
					Interlocked.CompareExchange<ParameterDefinition>(ref this.this_parameter, MethodBody.CreateThisParameter(this.method), null);
				}
				return this.this_parameter;
			}
		}

		// Token: 0x0600129C RID: 4764 RVA: 0x0003AEC8 File Offset: 0x000390C8
		private static ParameterDefinition CreateThisParameter(MethodDefinition method)
		{
			TypeReference typeReference = method.DeclaringType;
			if (typeReference.HasGenericParameters)
			{
				GenericInstanceType genericInstanceType = new GenericInstanceType(typeReference, typeReference.GenericParameters.Count);
				for (int i = 0; i < typeReference.GenericParameters.Count; i++)
				{
					genericInstanceType.GenericArguments.Add(typeReference.GenericParameters[i]);
				}
				typeReference = genericInstanceType;
			}
			if (typeReference.IsValueType || typeReference.IsPrimitive)
			{
				typeReference = new ByReferenceType(typeReference);
			}
			return new ParameterDefinition(typeReference, method);
		}

		// Token: 0x0600129D RID: 4765 RVA: 0x0003AF43 File Offset: 0x00039143
		public MethodBody(MethodDefinition method)
		{
			this.method = method;
		}

		// Token: 0x0600129E RID: 4766 RVA: 0x0003AF52 File Offset: 0x00039152
		public ILProcessor GetILProcessor()
		{
			return new ILProcessor(this);
		}

		// Token: 0x0400081B RID: 2075
		internal readonly MethodDefinition method;

		// Token: 0x0400081C RID: 2076
		internal ParameterDefinition this_parameter;

		// Token: 0x0400081D RID: 2077
		internal int max_stack_size;

		// Token: 0x0400081E RID: 2078
		internal int code_size;

		// Token: 0x0400081F RID: 2079
		internal bool init_locals;

		// Token: 0x04000820 RID: 2080
		internal MetadataToken local_var_token;

		// Token: 0x04000821 RID: 2081
		internal Collection<Instruction> instructions;

		// Token: 0x04000822 RID: 2082
		internal Collection<ExceptionHandler> exceptions;

		// Token: 0x04000823 RID: 2083
		internal Collection<VariableDefinition> variables;
	}
}
