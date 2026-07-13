using System;
using Mono.Collections.Generic;

namespace Mono.Cecil.Cil
{
	// Token: 0x020002D5 RID: 725
	internal class InstructionCollection : Collection<Instruction>
	{
		// Token: 0x060012A6 RID: 4774 RVA: 0x0003B0F4 File Offset: 0x000392F4
		internal InstructionCollection(MethodDefinition method)
		{
			this.method = method;
		}

		// Token: 0x060012A7 RID: 4775 RVA: 0x0003B103 File Offset: 0x00039303
		internal InstructionCollection(MethodDefinition method, int capacity)
			: base(capacity)
		{
			this.method = method;
		}

		// Token: 0x060012A8 RID: 4776 RVA: 0x0003B114 File Offset: 0x00039314
		protected override void OnAdd(Instruction item, int index)
		{
			if (index == 0)
			{
				return;
			}
			Instruction instruction = this.items[index - 1];
			instruction.next = item;
			item.previous = instruction;
		}

		// Token: 0x060012A9 RID: 4777 RVA: 0x0003B140 File Offset: 0x00039340
		protected override void OnInsert(Instruction item, int index)
		{
			if (this.size != 0)
			{
				Instruction instruction = this.items[index];
				if (instruction == null)
				{
					Instruction instruction2 = this.items[index - 1];
					instruction2.next = item;
					item.previous = instruction2;
					return;
				}
				int offset = instruction.Offset;
				Instruction previous = instruction.previous;
				if (previous != null)
				{
					previous.next = item;
					item.previous = previous;
				}
				instruction.previous = item;
				item.next = instruction;
			}
			this.UpdateDebugInformation(null, null);
		}

		// Token: 0x060012AA RID: 4778 RVA: 0x0003B1B0 File Offset: 0x000393B0
		protected override void OnSet(Instruction item, int index)
		{
			Instruction instruction = this.items[index];
			item.previous = instruction.previous;
			item.next = instruction.next;
			instruction.previous = null;
			instruction.next = null;
			this.UpdateDebugInformation(item, instruction);
		}

		// Token: 0x060012AB RID: 4779 RVA: 0x0003B1F4 File Offset: 0x000393F4
		protected override void OnRemove(Instruction item, int index)
		{
			Instruction previous = item.previous;
			if (previous != null)
			{
				previous.next = item.next;
			}
			Instruction next = item.next;
			if (next != null)
			{
				next.previous = item.previous;
			}
			this.RemoveSequencePoint(item);
			this.UpdateDebugInformation(item, next ?? previous);
			item.previous = null;
			item.next = null;
		}

		// Token: 0x060012AC RID: 4780 RVA: 0x0003B250 File Offset: 0x00039450
		private void RemoveSequencePoint(Instruction instruction)
		{
			MethodDebugInformation debug_info = this.method.debug_info;
			if (debug_info == null || !debug_info.HasSequencePoints)
			{
				return;
			}
			Collection<SequencePoint> sequence_points = debug_info.sequence_points;
			for (int i = 0; i < sequence_points.Count; i++)
			{
				if (sequence_points[i].Offset == instruction.offset)
				{
					sequence_points.RemoveAt(i);
					return;
				}
			}
		}

		// Token: 0x060012AD RID: 4781 RVA: 0x0003B2AC File Offset: 0x000394AC
		private void UpdateDebugInformation(Instruction removedInstruction, Instruction existingInstruction)
		{
			InstructionCollection.InstructionOffsetResolver instructionOffsetResolver = new InstructionCollection.InstructionOffsetResolver(this.items, removedInstruction, existingInstruction);
			if (this.method.debug_info != null)
			{
				this.UpdateLocalScope(this.method.debug_info.Scope, ref instructionOffsetResolver);
			}
			Collection<CustomDebugInformation> collection;
			if ((collection = this.method.custom_infos) == null)
			{
				MethodDebugInformation debug_info = this.method.debug_info;
				collection = ((debug_info != null) ? debug_info.custom_infos : null);
			}
			Collection<CustomDebugInformation> collection2 = collection;
			if (collection2 != null)
			{
				foreach (CustomDebugInformation customDebugInformation in collection2)
				{
					StateMachineScopeDebugInformation stateMachineScopeDebugInformation = customDebugInformation as StateMachineScopeDebugInformation;
					if (stateMachineScopeDebugInformation == null)
					{
						AsyncMethodBodyDebugInformation asyncMethodBodyDebugInformation = customDebugInformation as AsyncMethodBodyDebugInformation;
						if (asyncMethodBodyDebugInformation != null)
						{
							this.UpdateAsyncMethodBody(asyncMethodBodyDebugInformation, ref instructionOffsetResolver);
						}
					}
					else
					{
						this.UpdateStateMachineScope(stateMachineScopeDebugInformation, ref instructionOffsetResolver);
					}
				}
			}
		}

		// Token: 0x060012AE RID: 4782 RVA: 0x0003B384 File Offset: 0x00039584
		private void UpdateLocalScope(ScopeDebugInformation scope, ref InstructionCollection.InstructionOffsetResolver resolver)
		{
			if (scope == null)
			{
				return;
			}
			scope.Start = resolver.Resolve(scope.Start);
			if (scope.HasScopes)
			{
				foreach (ScopeDebugInformation scopeDebugInformation in scope.Scopes)
				{
					this.UpdateLocalScope(scopeDebugInformation, ref resolver);
				}
			}
			scope.End = resolver.Resolve(scope.End);
		}

		// Token: 0x060012AF RID: 4783 RVA: 0x0003B408 File Offset: 0x00039608
		private void UpdateStateMachineScope(StateMachineScopeDebugInformation debugInfo, ref InstructionCollection.InstructionOffsetResolver resolver)
		{
			resolver.Restart();
			foreach (StateMachineScope stateMachineScope in debugInfo.Scopes)
			{
				stateMachineScope.Start = resolver.Resolve(stateMachineScope.Start);
				stateMachineScope.End = resolver.Resolve(stateMachineScope.End);
			}
		}

		// Token: 0x060012B0 RID: 4784 RVA: 0x0003B480 File Offset: 0x00039680
		private void UpdateAsyncMethodBody(AsyncMethodBodyDebugInformation debugInfo, ref InstructionCollection.InstructionOffsetResolver resolver)
		{
			if (!debugInfo.CatchHandler.IsResolved)
			{
				resolver.Restart();
				debugInfo.CatchHandler = resolver.Resolve(debugInfo.CatchHandler);
			}
			resolver.Restart();
			for (int i = 0; i < debugInfo.Yields.Count; i++)
			{
				debugInfo.Yields[i] = resolver.Resolve(debugInfo.Yields[i]);
			}
			resolver.Restart();
			for (int j = 0; j < debugInfo.Resumes.Count; j++)
			{
				debugInfo.Resumes[j] = resolver.Resolve(debugInfo.Resumes[j]);
			}
		}

		// Token: 0x04000825 RID: 2085
		private readonly MethodDefinition method;

		// Token: 0x020002D6 RID: 726
		private struct InstructionOffsetResolver
		{
			// Token: 0x170004D4 RID: 1236
			// (get) Token: 0x060012B1 RID: 4785 RVA: 0x0003B529 File Offset: 0x00039729
			public int LastOffset
			{
				get
				{
					return this.cache_offset;
				}
			}

			// Token: 0x060012B2 RID: 4786 RVA: 0x0003B531 File Offset: 0x00039731
			public InstructionOffsetResolver(Instruction[] instructions, Instruction removedInstruction, Instruction existingInstruction)
			{
				this.items = instructions;
				this.removed_instruction = removedInstruction;
				this.existing_instruction = existingInstruction;
				this.cache_offset = 0;
				this.cache_index = 0;
				this.cache_instruction = this.items[0];
			}

			// Token: 0x060012B3 RID: 4787 RVA: 0x0003B564 File Offset: 0x00039764
			public void Restart()
			{
				this.cache_offset = 0;
				this.cache_index = 0;
				this.cache_instruction = this.items[0];
			}

			// Token: 0x060012B4 RID: 4788 RVA: 0x0003B584 File Offset: 0x00039784
			public InstructionOffset Resolve(InstructionOffset inputOffset)
			{
				InstructionOffset instructionOffset = this.ResolveInstructionOffset(inputOffset);
				if (!instructionOffset.IsEndOfMethod && instructionOffset.ResolvedInstruction == this.removed_instruction)
				{
					instructionOffset = new InstructionOffset(this.existing_instruction);
				}
				return instructionOffset;
			}

			// Token: 0x060012B5 RID: 4789 RVA: 0x0003B5C0 File Offset: 0x000397C0
			private InstructionOffset ResolveInstructionOffset(InstructionOffset inputOffset)
			{
				if (inputOffset.IsResolved)
				{
					return inputOffset;
				}
				int offset = inputOffset.Offset;
				if (this.cache_offset == offset)
				{
					return new InstructionOffset(this.cache_instruction);
				}
				if (this.cache_offset > offset)
				{
					int num = 0;
					for (int i = 0; i < this.items.Length; i++)
					{
						if (this.items[i] == null)
						{
							return new InstructionOffset((i == 0) ? this.items[0] : this.items[i - 1]);
						}
						if (num == offset)
						{
							return new InstructionOffset(this.items[i]);
						}
						if (num > offset)
						{
							return new InstructionOffset((i == 0) ? this.items[0] : this.items[i - 1]);
						}
						num += this.items[i].GetSize();
					}
					return default(InstructionOffset);
				}
				int num2 = this.cache_offset;
				for (int j = this.cache_index; j < this.items.Length; j++)
				{
					this.cache_index = j;
					this.cache_offset = num2;
					Instruction instruction = this.items[j];
					if (instruction == null)
					{
						return new InstructionOffset((j == 0) ? this.items[0] : this.items[j - 1]);
					}
					this.cache_instruction = instruction;
					if (this.cache_offset == offset)
					{
						return new InstructionOffset(this.cache_instruction);
					}
					if (this.cache_offset > offset)
					{
						return new InstructionOffset((j == 0) ? this.items[0] : this.items[j - 1]);
					}
					num2 += instruction.GetSize();
				}
				return default(InstructionOffset);
			}

			// Token: 0x04000826 RID: 2086
			private readonly Instruction[] items;

			// Token: 0x04000827 RID: 2087
			private readonly Instruction removed_instruction;

			// Token: 0x04000828 RID: 2088
			private readonly Instruction existing_instruction;

			// Token: 0x04000829 RID: 2089
			private int cache_offset;

			// Token: 0x0400082A RID: 2090
			private int cache_index;

			// Token: 0x0400082B RID: 2091
			private Instruction cache_instruction;
		}
	}
}
