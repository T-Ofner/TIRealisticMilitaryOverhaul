using System;
using Mono.Collections.Generic;

namespace Mono.Cecil.Cil
{
	// Token: 0x020002D4 RID: 724
	internal sealed class VariableDefinitionCollection : Collection<VariableDefinition>
	{
		// Token: 0x0600129F RID: 4767 RVA: 0x0003AF5A File Offset: 0x0003915A
		internal VariableDefinitionCollection(MethodDefinition method)
		{
			this.method = method;
		}

		// Token: 0x060012A0 RID: 4768 RVA: 0x0003AF69 File Offset: 0x00039169
		internal VariableDefinitionCollection(MethodDefinition method, int capacity)
			: base(capacity)
		{
			this.method = method;
		}

		// Token: 0x060012A1 RID: 4769 RVA: 0x0003AF79 File Offset: 0x00039179
		protected override void OnAdd(VariableDefinition item, int index)
		{
			item.index = index;
		}

		// Token: 0x060012A2 RID: 4770 RVA: 0x0003AF82 File Offset: 0x00039182
		protected override void OnInsert(VariableDefinition item, int index)
		{
			item.index = index;
			this.UpdateVariableIndices(index, 1, null);
		}

		// Token: 0x060012A3 RID: 4771 RVA: 0x0003AF79 File Offset: 0x00039179
		protected override void OnSet(VariableDefinition item, int index)
		{
			item.index = index;
		}

		// Token: 0x060012A4 RID: 4772 RVA: 0x0003AF94 File Offset: 0x00039194
		protected override void OnRemove(VariableDefinition item, int index)
		{
			this.UpdateVariableIndices(index + 1, -1, item);
			item.index = -1;
		}

		// Token: 0x060012A5 RID: 4773 RVA: 0x0003AFA8 File Offset: 0x000391A8
		private void UpdateVariableIndices(int startIndex, int offset, VariableDefinition variableToRemove = null)
		{
			for (int i = startIndex; i < this.size; i++)
			{
				this.items[i].index = i + offset;
			}
			MethodDebugInformation methodDebugInformation = ((this.method == null) ? null : this.method.debug_info);
			if (methodDebugInformation == null || methodDebugInformation.Scope == null)
			{
				return;
			}
			foreach (ScopeDebugInformation scopeDebugInformation in methodDebugInformation.GetScopes())
			{
				if (scopeDebugInformation.HasVariables)
				{
					Collection<VariableDebugInformation> variables = scopeDebugInformation.Variables;
					int num = -1;
					for (int j = 0; j < variables.Count; j++)
					{
						VariableDebugInformation variableDebugInformation = variables[j];
						if (variableToRemove != null && ((variableDebugInformation.index.IsResolved && variableDebugInformation.index.ResolvedVariable == variableToRemove) || (!variableDebugInformation.index.IsResolved && variableDebugInformation.Index == variableToRemove.Index)))
						{
							num = j;
						}
						else if (!variableDebugInformation.index.IsResolved && variableDebugInformation.Index >= startIndex)
						{
							variableDebugInformation.index = new VariableIndex(variableDebugInformation.Index + offset);
						}
					}
					if (num >= 0)
					{
						variables.RemoveAt(num);
					}
				}
			}
		}

		// Token: 0x04000824 RID: 2084
		private readonly MethodDefinition method;
	}
}
