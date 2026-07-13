using System;
using System.Threading;
using Mono.Collections.Generic;

namespace Mono.Cecil.Cil
{
	// Token: 0x020002EC RID: 748
	internal sealed class ScopeDebugInformation : DebugInformation
	{
		// Token: 0x170004ED RID: 1261
		// (get) Token: 0x06001320 RID: 4896 RVA: 0x0003D9BE File Offset: 0x0003BBBE
		// (set) Token: 0x06001321 RID: 4897 RVA: 0x0003D9C6 File Offset: 0x0003BBC6
		public InstructionOffset Start
		{
			get
			{
				return this.start;
			}
			set
			{
				this.start = value;
			}
		}

		// Token: 0x170004EE RID: 1262
		// (get) Token: 0x06001322 RID: 4898 RVA: 0x0003D9CF File Offset: 0x0003BBCF
		// (set) Token: 0x06001323 RID: 4899 RVA: 0x0003D9D7 File Offset: 0x0003BBD7
		public InstructionOffset End
		{
			get
			{
				return this.end;
			}
			set
			{
				this.end = value;
			}
		}

		// Token: 0x170004EF RID: 1263
		// (get) Token: 0x06001324 RID: 4900 RVA: 0x0003D9E0 File Offset: 0x0003BBE0
		// (set) Token: 0x06001325 RID: 4901 RVA: 0x0003D9E8 File Offset: 0x0003BBE8
		public ImportDebugInformation Import
		{
			get
			{
				return this.import;
			}
			set
			{
				this.import = value;
			}
		}

		// Token: 0x170004F0 RID: 1264
		// (get) Token: 0x06001326 RID: 4902 RVA: 0x0003D9F1 File Offset: 0x0003BBF1
		public bool HasScopes
		{
			get
			{
				return !this.scopes.IsNullOrEmpty<ScopeDebugInformation>();
			}
		}

		// Token: 0x170004F1 RID: 1265
		// (get) Token: 0x06001327 RID: 4903 RVA: 0x0003DA01 File Offset: 0x0003BC01
		public Collection<ScopeDebugInformation> Scopes
		{
			get
			{
				if (this.scopes == null)
				{
					Interlocked.CompareExchange<Collection<ScopeDebugInformation>>(ref this.scopes, new Collection<ScopeDebugInformation>(), null);
				}
				return this.scopes;
			}
		}

		// Token: 0x170004F2 RID: 1266
		// (get) Token: 0x06001328 RID: 4904 RVA: 0x0003DA23 File Offset: 0x0003BC23
		public bool HasVariables
		{
			get
			{
				return !this.variables.IsNullOrEmpty<VariableDebugInformation>();
			}
		}

		// Token: 0x170004F3 RID: 1267
		// (get) Token: 0x06001329 RID: 4905 RVA: 0x0003DA33 File Offset: 0x0003BC33
		public Collection<VariableDebugInformation> Variables
		{
			get
			{
				if (this.variables == null)
				{
					Interlocked.CompareExchange<Collection<VariableDebugInformation>>(ref this.variables, new Collection<VariableDebugInformation>(), null);
				}
				return this.variables;
			}
		}

		// Token: 0x170004F4 RID: 1268
		// (get) Token: 0x0600132A RID: 4906 RVA: 0x0003DA55 File Offset: 0x0003BC55
		public bool HasConstants
		{
			get
			{
				return !this.constants.IsNullOrEmpty<ConstantDebugInformation>();
			}
		}

		// Token: 0x170004F5 RID: 1269
		// (get) Token: 0x0600132B RID: 4907 RVA: 0x0003DA65 File Offset: 0x0003BC65
		public Collection<ConstantDebugInformation> Constants
		{
			get
			{
				if (this.constants == null)
				{
					Interlocked.CompareExchange<Collection<ConstantDebugInformation>>(ref this.constants, new Collection<ConstantDebugInformation>(), null);
				}
				return this.constants;
			}
		}

		// Token: 0x0600132C RID: 4908 RVA: 0x0003DA87 File Offset: 0x0003BC87
		internal ScopeDebugInformation()
		{
			this.token = new MetadataToken(TokenType.LocalScope);
		}

		// Token: 0x0600132D RID: 4909 RVA: 0x0003DA9F File Offset: 0x0003BC9F
		public ScopeDebugInformation(Instruction start, Instruction end)
			: this()
		{
			if (start == null)
			{
				throw new ArgumentNullException("start");
			}
			this.start = new InstructionOffset(start);
			if (end != null)
			{
				this.end = new InstructionOffset(end);
			}
		}

		// Token: 0x0600132E RID: 4910 RVA: 0x0003DAD0 File Offset: 0x0003BCD0
		public bool TryGetName(VariableDefinition variable, out string name)
		{
			name = null;
			if (this.variables == null || this.variables.Count == 0)
			{
				return false;
			}
			for (int i = 0; i < this.variables.Count; i++)
			{
				if (this.variables[i].Index == variable.Index)
				{
					name = this.variables[i].Name;
					return true;
				}
			}
			return false;
		}

		// Token: 0x04000983 RID: 2435
		internal InstructionOffset start;

		// Token: 0x04000984 RID: 2436
		internal InstructionOffset end;

		// Token: 0x04000985 RID: 2437
		internal ImportDebugInformation import;

		// Token: 0x04000986 RID: 2438
		internal Collection<ScopeDebugInformation> scopes;

		// Token: 0x04000987 RID: 2439
		internal Collection<VariableDebugInformation> variables;

		// Token: 0x04000988 RID: 2440
		internal Collection<ConstantDebugInformation> constants;
	}
}
