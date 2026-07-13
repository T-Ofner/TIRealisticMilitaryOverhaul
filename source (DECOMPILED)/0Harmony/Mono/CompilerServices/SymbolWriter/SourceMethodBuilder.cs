using System;
using System.Collections.Generic;

namespace Mono.CompilerServices.SymbolWriter
{
	// Token: 0x0200032B RID: 811
	internal class SourceMethodBuilder
	{
		// Token: 0x06001473 RID: 5235 RVA: 0x00041CBC File Offset: 0x0003FEBC
		public SourceMethodBuilder(ICompileUnit comp_unit)
		{
			this._comp_unit = comp_unit;
			this.method_lines = new List<LineNumberEntry>();
		}

		// Token: 0x06001474 RID: 5236 RVA: 0x00041CD6 File Offset: 0x0003FED6
		public SourceMethodBuilder(ICompileUnit comp_unit, int ns_id, IMethodDef method)
			: this(comp_unit)
		{
			this.ns_id = ns_id;
			this.method = method;
		}

		// Token: 0x06001475 RID: 5237 RVA: 0x00041CED File Offset: 0x0003FEED
		public void MarkSequencePoint(int offset, SourceFileEntry file, int line, int column, bool is_hidden)
		{
			this.MarkSequencePoint(offset, file, line, column, -1, -1, is_hidden);
		}

		// Token: 0x06001476 RID: 5238 RVA: 0x00041D00 File Offset: 0x0003FF00
		public void MarkSequencePoint(int offset, SourceFileEntry file, int line, int column, int end_line, int end_column, bool is_hidden)
		{
			LineNumberEntry lineNumberEntry = new LineNumberEntry((file != null) ? file.Index : 0, line, column, end_line, end_column, offset, is_hidden);
			if (this.method_lines.Count > 0)
			{
				LineNumberEntry lineNumberEntry2 = this.method_lines[this.method_lines.Count - 1];
				if (lineNumberEntry2.Offset == offset)
				{
					if (LineNumberEntry.LocationComparer.Default.Compare(lineNumberEntry, lineNumberEntry2) > 0)
					{
						this.method_lines[this.method_lines.Count - 1] = lineNumberEntry;
					}
					return;
				}
			}
			this.method_lines.Add(lineNumberEntry);
		}

		// Token: 0x06001477 RID: 5239 RVA: 0x00041D8E File Offset: 0x0003FF8E
		public void StartBlock(CodeBlockEntry.Type type, int start_offset)
		{
			this.StartBlock(type, start_offset, (this._blocks == null) ? 1 : (this._blocks.Count + 1));
		}

		// Token: 0x06001478 RID: 5240 RVA: 0x00041DB0 File Offset: 0x0003FFB0
		public void StartBlock(CodeBlockEntry.Type type, int start_offset, int scopeIndex)
		{
			if (this._block_stack == null)
			{
				this._block_stack = new Stack<CodeBlockEntry>();
			}
			if (this._blocks == null)
			{
				this._blocks = new List<CodeBlockEntry>();
			}
			int num = ((this.CurrentBlock != null) ? this.CurrentBlock.Index : (-1));
			CodeBlockEntry codeBlockEntry = new CodeBlockEntry(scopeIndex, num, type, start_offset);
			this._block_stack.Push(codeBlockEntry);
			this._blocks.Add(codeBlockEntry);
		}

		// Token: 0x06001479 RID: 5241 RVA: 0x00041E1C File Offset: 0x0004001C
		public void EndBlock(int end_offset)
		{
			this._block_stack.Pop().Close(end_offset);
		}

		// Token: 0x1700054C RID: 1356
		// (get) Token: 0x0600147A RID: 5242 RVA: 0x00041E30 File Offset: 0x00040030
		public CodeBlockEntry[] Blocks
		{
			get
			{
				if (this._blocks == null)
				{
					return new CodeBlockEntry[0];
				}
				CodeBlockEntry[] array = new CodeBlockEntry[this._blocks.Count];
				this._blocks.CopyTo(array, 0);
				return array;
			}
		}

		// Token: 0x1700054D RID: 1357
		// (get) Token: 0x0600147B RID: 5243 RVA: 0x00041E6B File Offset: 0x0004006B
		public CodeBlockEntry CurrentBlock
		{
			get
			{
				if (this._block_stack != null && this._block_stack.Count > 0)
				{
					return this._block_stack.Peek();
				}
				return null;
			}
		}

		// Token: 0x1700054E RID: 1358
		// (get) Token: 0x0600147C RID: 5244 RVA: 0x00041E90 File Offset: 0x00040090
		public LocalVariableEntry[] Locals
		{
			get
			{
				if (this._locals == null)
				{
					return new LocalVariableEntry[0];
				}
				return this._locals.ToArray();
			}
		}

		// Token: 0x1700054F RID: 1359
		// (get) Token: 0x0600147D RID: 5245 RVA: 0x00041EAC File Offset: 0x000400AC
		public ICompileUnit SourceFile
		{
			get
			{
				return this._comp_unit;
			}
		}

		// Token: 0x0600147E RID: 5246 RVA: 0x00041EB4 File Offset: 0x000400B4
		public void AddLocal(int index, string name)
		{
			if (this._locals == null)
			{
				this._locals = new List<LocalVariableEntry>();
			}
			int num = ((this.CurrentBlock != null) ? this.CurrentBlock.Index : 0);
			this._locals.Add(new LocalVariableEntry(index, name, num));
		}

		// Token: 0x17000550 RID: 1360
		// (get) Token: 0x0600147F RID: 5247 RVA: 0x00041EFE File Offset: 0x000400FE
		public ScopeVariable[] ScopeVariables
		{
			get
			{
				if (this._scope_vars == null)
				{
					return new ScopeVariable[0];
				}
				return this._scope_vars.ToArray();
			}
		}

		// Token: 0x06001480 RID: 5248 RVA: 0x00041F1A File Offset: 0x0004011A
		public void AddScopeVariable(int scope, int index)
		{
			if (this._scope_vars == null)
			{
				this._scope_vars = new List<ScopeVariable>();
			}
			this._scope_vars.Add(new ScopeVariable(scope, index));
		}

		// Token: 0x06001481 RID: 5249 RVA: 0x00041F41 File Offset: 0x00040141
		public void DefineMethod(MonoSymbolFile file)
		{
			this.DefineMethod(file, this.method.Token);
		}

		// Token: 0x06001482 RID: 5250 RVA: 0x00041F58 File Offset: 0x00040158
		public void DefineMethod(MonoSymbolFile file, int token)
		{
			CodeBlockEntry[] array = this.Blocks;
			if (array.Length != 0)
			{
				List<CodeBlockEntry> list = new List<CodeBlockEntry>(array.Length);
				int num = 0;
				for (int i = 0; i < array.Length; i++)
				{
					num = Math.Max(num, array[i].Index);
				}
				for (int j = 0; j < num; j++)
				{
					int num2 = j + 1;
					if (j < array.Length && array[j].Index == num2)
					{
						list.Add(array[j]);
					}
					else
					{
						bool flag = false;
						for (int k = 0; k < array.Length; k++)
						{
							if (array[k].Index == num2)
							{
								list.Add(array[k]);
								flag = true;
								break;
							}
						}
						if (!flag)
						{
							list.Add(new CodeBlockEntry(num2, -1, CodeBlockEntry.Type.CompilerGenerated, 0));
						}
					}
				}
				array = list.ToArray();
			}
			MethodEntry methodEntry = new MethodEntry(file, this._comp_unit.Entry, token, this.ScopeVariables, this.Locals, this.method_lines.ToArray(), array, null, MethodEntry.Flags.ColumnsInfoIncluded, this.ns_id);
			file.AddMethod(methodEntry);
		}

		// Token: 0x04000A77 RID: 2679
		private List<LocalVariableEntry> _locals;

		// Token: 0x04000A78 RID: 2680
		private List<CodeBlockEntry> _blocks;

		// Token: 0x04000A79 RID: 2681
		private List<ScopeVariable> _scope_vars;

		// Token: 0x04000A7A RID: 2682
		private Stack<CodeBlockEntry> _block_stack;

		// Token: 0x04000A7B RID: 2683
		private readonly List<LineNumberEntry> method_lines;

		// Token: 0x04000A7C RID: 2684
		private readonly ICompileUnit _comp_unit;

		// Token: 0x04000A7D RID: 2685
		private readonly int ns_id;

		// Token: 0x04000A7E RID: 2686
		private readonly IMethodDef method;
	}
}
