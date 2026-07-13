using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using Mono.Cecil;
using Mono.Cecil.Cil;
using Mono.Collections.Generic;
using MonoMod.SourceGen.Attributes;
using MonoMod.Utils;

namespace MonoMod.Cil
{
	// Token: 0x02000846 RID: 2118
	[NullableContext(1)]
	[Nullable(0)]
	[EmitILOverloads("ILOpcodes.txt", "ILCursor")]
	internal sealed class ILCursor
	{
		// Token: 0x170007E9 RID: 2025
		// (get) Token: 0x0600283B RID: 10299 RVA: 0x00088E7F File Offset: 0x0008707F
		public ILContext Context { get; }

		// Token: 0x170007EA RID: 2026
		// (get) Token: 0x0600283C RID: 10300 RVA: 0x00088E87 File Offset: 0x00087087
		// (set) Token: 0x0600283D RID: 10301 RVA: 0x00088E8F File Offset: 0x0008708F
		[Nullable(2)]
		public Instruction Next
		{
			[NullableContext(2)]
			get
			{
				return this._next;
			}
			[NullableContext(2)]
			set
			{
				this.Goto(value, MoveType.Before, false);
			}
		}

		// Token: 0x170007EB RID: 2027
		// (get) Token: 0x0600283E RID: 10302 RVA: 0x00088E9B File Offset: 0x0008709B
		// (set) Token: 0x0600283F RID: 10303 RVA: 0x00088EC9 File Offset: 0x000870C9
		public Instruction Prev
		{
			get
			{
				if (this.Next != null)
				{
					return this.Next.Previous;
				}
				return this.Instrs[this.Instrs.Count - 1];
			}
			set
			{
				this.Goto(value, MoveType.After, false);
			}
		}

		// Token: 0x170007EC RID: 2028
		// (get) Token: 0x06002840 RID: 10304 RVA: 0x00088ED5 File Offset: 0x000870D5
		// (set) Token: 0x06002841 RID: 10305 RVA: 0x00088EDD File Offset: 0x000870DD
		public Instruction Previous
		{
			get
			{
				return this.Prev;
			}
			set
			{
				this.Prev = value;
			}
		}

		// Token: 0x170007ED RID: 2029
		// (get) Token: 0x06002842 RID: 10306 RVA: 0x00088EE6 File Offset: 0x000870E6
		// (set) Token: 0x06002843 RID: 10307 RVA: 0x00088EF9 File Offset: 0x000870F9
		public int Index
		{
			get
			{
				return this.Context.IndexOf(this.Next);
			}
			set
			{
				this.Goto(value, MoveType.Before, false);
			}
		}

		// Token: 0x170007EE RID: 2030
		// (get) Token: 0x06002844 RID: 10308 RVA: 0x00088F05 File Offset: 0x00087105
		// (set) Token: 0x06002845 RID: 10309 RVA: 0x00088F0D File Offset: 0x0008710D
		public SearchTarget SearchTarget
		{
			get
			{
				return this._searchTarget;
			}
			set
			{
				if ((value == SearchTarget.Next && this.Next == null) || (value == SearchTarget.Prev && this.Prev == null))
				{
					value = SearchTarget.None;
				}
				this._searchTarget = value;
			}
		}

		// Token: 0x170007EF RID: 2031
		// (get) Token: 0x06002846 RID: 10310 RVA: 0x00088F31 File Offset: 0x00087131
		public IEnumerable<ILLabel> IncomingLabels
		{
			get
			{
				return this.Context.GetIncomingLabels(this.Next);
			}
		}

		// Token: 0x170007F0 RID: 2032
		// (get) Token: 0x06002847 RID: 10311 RVA: 0x00088F44 File Offset: 0x00087144
		public MethodDefinition Method
		{
			get
			{
				return this.Context.Method;
			}
		}

		// Token: 0x170007F1 RID: 2033
		// (get) Token: 0x06002848 RID: 10312 RVA: 0x00088F51 File Offset: 0x00087151
		public ILProcessor IL
		{
			get
			{
				return this.Context.IL;
			}
		}

		// Token: 0x170007F2 RID: 2034
		// (get) Token: 0x06002849 RID: 10313 RVA: 0x00088F5E File Offset: 0x0008715E
		public Mono.Cecil.Cil.MethodBody Body
		{
			get
			{
				return this.Context.Body;
			}
		}

		// Token: 0x170007F3 RID: 2035
		// (get) Token: 0x0600284A RID: 10314 RVA: 0x00088F6B File Offset: 0x0008716B
		public ModuleDefinition Module
		{
			get
			{
				return this.Context.Module;
			}
		}

		// Token: 0x170007F4 RID: 2036
		// (get) Token: 0x0600284B RID: 10315 RVA: 0x00088F78 File Offset: 0x00087178
		public Collection<Instruction> Instrs
		{
			get
			{
				return this.Context.Instrs;
			}
		}

		// Token: 0x0600284C RID: 10316 RVA: 0x00088F85 File Offset: 0x00087185
		public ILCursor(ILContext context)
		{
			this.Context = context;
			this.Index = 0;
		}

		// Token: 0x0600284D RID: 10317 RVA: 0x00088F9C File Offset: 0x0008719C
		public ILCursor(ILCursor c)
		{
			Helpers.ThrowIfArgumentNull<ILCursor>(c, "c");
			this.Context = c.Context;
			this._next = c._next;
			this._searchTarget = c._searchTarget;
			this._afterLabels = c._afterLabels;
			this._afterHandlerStarts = c._afterHandlerStarts;
			this._afterHandlerEnds = c._afterHandlerEnds;
		}

		// Token: 0x0600284E RID: 10318 RVA: 0x00089002 File Offset: 0x00087202
		public ILCursor Clone()
		{
			return new ILCursor(this);
		}

		// Token: 0x0600284F RID: 10319 RVA: 0x0008900A File Offset: 0x0008720A
		public bool IsBefore(Instruction instr)
		{
			return this.Index <= this.Context.IndexOf(instr);
		}

		// Token: 0x06002850 RID: 10320 RVA: 0x00089023 File Offset: 0x00087223
		public bool IsAfter(Instruction instr)
		{
			return this.Index > this.Context.IndexOf(instr);
		}

		// Token: 0x06002851 RID: 10321 RVA: 0x0008903C File Offset: 0x0008723C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(17, 3);
			defaultInterpolatedStringHandler.AppendLiteral("// ILCursor: ");
			defaultInterpolatedStringHandler.AppendFormatted<MethodDefinition>(this.Method);
			defaultInterpolatedStringHandler.AppendLiteral(", ");
			defaultInterpolatedStringHandler.AppendFormatted<int>(this.Index);
			defaultInterpolatedStringHandler.AppendLiteral(", ");
			defaultInterpolatedStringHandler.AppendFormatted<SearchTarget>(this.SearchTarget);
			stringBuilder.AppendLine(defaultInterpolatedStringHandler.ToStringAndClear());
			ILContext.ToString(stringBuilder, this.Prev);
			ILContext.ToString(stringBuilder, this.Next);
			return stringBuilder.ToString();
		}

		// Token: 0x06002852 RID: 10322 RVA: 0x000890D0 File Offset: 0x000872D0
		public ILCursor Goto([Nullable(2)] Instruction insn, MoveType moveType = MoveType.Before, bool setTarget = false)
		{
			if (moveType == MoveType.After)
			{
				this._next = ((insn != null) ? insn.Next : null);
			}
			else
			{
				this._next = insn;
			}
			if (setTarget)
			{
				this._searchTarget = ((moveType == MoveType.After) ? SearchTarget.Prev : SearchTarget.Next);
			}
			else
			{
				this._searchTarget = SearchTarget.None;
			}
			if (moveType == MoveType.AfterLabel)
			{
				this.MoveAfterLabels();
			}
			else
			{
				this.MoveBeforeLabels();
			}
			return this;
		}

		// Token: 0x06002853 RID: 10323 RVA: 0x0008912B File Offset: 0x0008732B
		public ILCursor MoveAfterLabels()
		{
			this.MoveAfterLabels(true);
			return this;
		}

		// Token: 0x06002854 RID: 10324 RVA: 0x00089136 File Offset: 0x00087336
		public ILCursor MoveAfterLabels(bool intoEHRanges)
		{
			this._afterLabels = this.IncomingLabels.ToArray<ILLabel>();
			this._afterHandlerStarts = intoEHRanges;
			this._afterHandlerEnds = true;
			return this;
		}

		// Token: 0x06002855 RID: 10325 RVA: 0x00089158 File Offset: 0x00087358
		public ILCursor MoveBeforeLabels()
		{
			this._afterLabels = null;
			this._afterHandlerStarts = false;
			this._afterHandlerEnds = false;
			return this;
		}

		// Token: 0x06002856 RID: 10326 RVA: 0x00089170 File Offset: 0x00087370
		public ILCursor Goto(int index, MoveType moveType = MoveType.Before, bool setTarget = false)
		{
			if (index < 0)
			{
				index += this.Instrs.Count;
			}
			return this.Goto((index == this.Instrs.Count) ? null : this.Instrs[index], moveType, setTarget);
		}

		// Token: 0x06002857 RID: 10327 RVA: 0x000891AA File Offset: 0x000873AA
		public ILCursor GotoLabel(ILLabel label, MoveType moveType = MoveType.AfterLabel, bool setTarget = false)
		{
			return this.Goto(Helpers.ThrowIfNull<ILLabel>(label, "label").Target, moveType, setTarget);
		}

		// Token: 0x06002858 RID: 10328 RVA: 0x000891C4 File Offset: 0x000873C4
		public ILCursor GotoNext(MoveType moveType = MoveType.Before, params Func<Instruction, bool>[] predicates)
		{
			if (!this.TryGotoNext(moveType, predicates))
			{
				throw new KeyNotFoundException();
			}
			return this;
		}

		// Token: 0x06002859 RID: 10329 RVA: 0x000891D8 File Offset: 0x000873D8
		public bool TryGotoNext(MoveType moveType = MoveType.Before, params Func<Instruction, bool>[] predicates)
		{
			Helpers.ThrowIfArgumentNull<Func<Instruction, bool>[]>(predicates, "predicates");
			Collection<Instruction> instrs = this.Instrs;
			int num = this.Index;
			if (this.SearchTarget == SearchTarget.Next)
			{
				num++;
			}
			IL_006D:
			while (num + predicates.Length <= instrs.Count)
			{
				for (int i = 0; i < predicates.Length; i++)
				{
					Func<Instruction, bool> func = predicates[i];
					if (func != null && !func(instrs[num + i]))
					{
						num++;
						goto IL_006D;
					}
				}
				this.Goto((moveType == MoveType.After) ? (num + predicates.Length - 1) : num, moveType, true);
				return true;
			}
			return false;
		}

		// Token: 0x0600285A RID: 10330 RVA: 0x00089260 File Offset: 0x00087460
		public ILCursor GotoPrev(MoveType moveType = MoveType.Before, params Func<Instruction, bool>[] predicates)
		{
			if (!this.TryGotoPrev(moveType, predicates))
			{
				throw new KeyNotFoundException();
			}
			return this;
		}

		// Token: 0x0600285B RID: 10331 RVA: 0x00089274 File Offset: 0x00087474
		public bool TryGotoPrev(MoveType moveType = MoveType.Before, params Func<Instruction, bool>[] predicates)
		{
			Helpers.ThrowIfArgumentNull<Func<Instruction, bool>[]>(predicates, "predicates");
			Collection<Instruction> instrs = this.Instrs;
			int i = this.Index - 1;
			if (this.SearchTarget == SearchTarget.Prev)
			{
				i--;
			}
			i = Math.Min(i, instrs.Count - predicates.Length);
			IL_0080:
			while (i >= 0)
			{
				for (int j = 0; j < predicates.Length; j++)
				{
					Func<Instruction, bool> func = predicates[j];
					if (func != null && !func(instrs[i + j]))
					{
						i--;
						goto IL_0080;
					}
				}
				this.Goto((moveType == MoveType.After) ? (i + predicates.Length - 1) : i, moveType, true);
				return true;
			}
			return false;
		}

		// Token: 0x0600285C RID: 10332 RVA: 0x00089306 File Offset: 0x00087506
		public ILCursor GotoNext(params Func<Instruction, bool>[] predicates)
		{
			return this.GotoNext(MoveType.Before, predicates);
		}

		// Token: 0x0600285D RID: 10333 RVA: 0x00089310 File Offset: 0x00087510
		public bool TryGotoNext(params Func<Instruction, bool>[] predicates)
		{
			return this.TryGotoNext(MoveType.Before, predicates);
		}

		// Token: 0x0600285E RID: 10334 RVA: 0x0008931A File Offset: 0x0008751A
		public ILCursor GotoPrev(params Func<Instruction, bool>[] predicates)
		{
			return this.GotoPrev(MoveType.Before, predicates);
		}

		// Token: 0x0600285F RID: 10335 RVA: 0x00089324 File Offset: 0x00087524
		public bool TryGotoPrev(params Func<Instruction, bool>[] predicates)
		{
			return this.TryGotoPrev(MoveType.Before, predicates);
		}

		// Token: 0x06002860 RID: 10336 RVA: 0x0008932E File Offset: 0x0008752E
		public void FindNext(out ILCursor[] cursors, params Func<Instruction, bool>[] predicates)
		{
			if (!this.TryFindNext(out cursors, predicates))
			{
				throw new KeyNotFoundException();
			}
		}

		// Token: 0x06002861 RID: 10337 RVA: 0x00089340 File Offset: 0x00087540
		public bool TryFindNext(out ILCursor[] cursors, params Func<Instruction, bool>[] predicates)
		{
			Helpers.ThrowIfArgumentNull<Func<Instruction, bool>[]>(predicates, "predicates");
			cursors = new ILCursor[predicates.Length];
			ILCursor ilcursor = this;
			for (int i = 0; i < predicates.Length; i++)
			{
				ilcursor = ilcursor.Clone();
				if (!ilcursor.TryGotoNext(new Func<Instruction, bool>[] { predicates[i] }))
				{
					return false;
				}
				cursors[i] = ilcursor;
			}
			return true;
		}

		// Token: 0x06002862 RID: 10338 RVA: 0x00089395 File Offset: 0x00087595
		public void FindPrev(out ILCursor[] cursors, params Func<Instruction, bool>[] predicates)
		{
			if (!this.TryFindPrev(out cursors, predicates))
			{
				throw new KeyNotFoundException();
			}
		}

		// Token: 0x06002863 RID: 10339 RVA: 0x000893A8 File Offset: 0x000875A8
		public bool TryFindPrev(out ILCursor[] cursors, params Func<Instruction, bool>[] predicates)
		{
			Helpers.ThrowIfArgumentNull<Func<Instruction, bool>[]>(predicates, "predicates");
			cursors = new ILCursor[predicates.Length];
			ILCursor ilcursor = this;
			for (int i = predicates.Length - 1; i >= 0; i--)
			{
				ilcursor = ilcursor.Clone();
				if (!ilcursor.TryGotoPrev(new Func<Instruction, bool>[] { predicates[i] }))
				{
					return false;
				}
				cursors[i] = ilcursor;
			}
			return true;
		}

		// Token: 0x06002864 RID: 10340 RVA: 0x00089400 File Offset: 0x00087600
		[NullableContext(2)]
		public void MarkLabel(ILLabel label)
		{
			if (label == null)
			{
				label = new ILLabel(this.Context);
			}
			label.Target = this.Next;
			if (this._afterLabels != null)
			{
				Array.Resize<ILLabel>(ref this._afterLabels, this._afterLabels.Length + 1);
				this._afterLabels[this._afterLabels.Length - 1] = label;
				return;
			}
			this._afterLabels = new ILLabel[] { label };
		}

		// Token: 0x06002865 RID: 10341 RVA: 0x0008946C File Offset: 0x0008766C
		public ILLabel MarkLabel(Instruction inst)
		{
			ILLabel illabel = this.Context.DefineLabel();
			if (inst == this.Next)
			{
				this.MarkLabel(illabel);
				return illabel;
			}
			illabel.Target = inst;
			return illabel;
		}

		// Token: 0x06002866 RID: 10342 RVA: 0x000894A0 File Offset: 0x000876A0
		public ILLabel MarkLabel()
		{
			ILLabel illabel = this.DefineLabel();
			this.MarkLabel(illabel);
			return illabel;
		}

		// Token: 0x06002867 RID: 10343 RVA: 0x000894BC File Offset: 0x000876BC
		public ILLabel DefineLabel()
		{
			return this.Context.DefineLabel();
		}

		// Token: 0x06002868 RID: 10344 RVA: 0x000894CC File Offset: 0x000876CC
		private ILCursor _Insert(Instruction instr)
		{
			if (this._afterLabels != null)
			{
				ILLabel[] afterLabels = this._afterLabels;
				for (int i = 0; i < afterLabels.Length; i++)
				{
					afterLabels[i].Target = instr;
				}
			}
			if (this._afterHandlerStarts)
			{
				foreach (ExceptionHandler exceptionHandler in this.Body.ExceptionHandlers)
				{
					if (exceptionHandler.TryStart == this.Next)
					{
						exceptionHandler.TryStart = instr;
					}
					if (exceptionHandler.HandlerStart == this.Next)
					{
						exceptionHandler.HandlerStart = instr;
					}
					if (exceptionHandler.FilterStart == this.Next)
					{
						exceptionHandler.FilterStart = instr;
					}
				}
			}
			if (this._afterHandlerEnds)
			{
				foreach (ExceptionHandler exceptionHandler2 in this.Body.ExceptionHandlers)
				{
					if (exceptionHandler2.TryEnd == this.Next)
					{
						exceptionHandler2.TryEnd = instr;
					}
					if (exceptionHandler2.HandlerEnd == this.Next)
					{
						exceptionHandler2.HandlerEnd = instr;
					}
				}
			}
			this.Instrs.Insert(this.Index, instr);
			this.Goto(instr, MoveType.After, false);
			return this;
		}

		// Token: 0x06002869 RID: 10345 RVA: 0x00089620 File Offset: 0x00087820
		public ILCursor Remove()
		{
			return this.RemoveRange(1);
		}

		// Token: 0x0600286A RID: 10346 RVA: 0x0008962C File Offset: 0x0008782C
		public ILCursor RemoveRange(int num)
		{
			int index = this.Index;
			Instruction instruction = ((index + num < this.Instrs.Count) ? this.Instrs[index + num] : null);
			foreach (ILLabel illabel in this.IncomingLabels)
			{
				illabel.Target = instruction;
			}
			using (Collection<ExceptionHandler>.Enumerator enumerator2 = this.Body.ExceptionHandlers.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					ExceptionHandler exceptionHandler = enumerator2.Current;
					if (exceptionHandler.TryStart == this.Next)
					{
						exceptionHandler.TryStart = instruction;
					}
					if (exceptionHandler.TryEnd == this.Next)
					{
						exceptionHandler.TryEnd = instruction;
					}
					if (exceptionHandler.HandlerStart == this.Next)
					{
						exceptionHandler.HandlerStart = instruction;
					}
					if (exceptionHandler.FilterStart == this.Next)
					{
						exceptionHandler.FilterStart = instruction;
					}
					if (exceptionHandler.HandlerEnd == this.Next)
					{
						exceptionHandler.HandlerEnd = instruction;
					}
				}
				goto IL_010E;
			}
			IL_0102:
			this.Instrs.RemoveAt(index);
			IL_010E:
			if (num-- <= 0)
			{
				this._searchTarget = SearchTarget.None;
				this._next = instruction;
				return this;
			}
			goto IL_0102;
		}

		// Token: 0x0600286B RID: 10347 RVA: 0x0008977C File Offset: 0x0008797C
		public ILCursor Emit(OpCode opcode, ParameterDefinition parameter)
		{
			return this._Insert(this.IL.Create(opcode, parameter));
		}

		// Token: 0x0600286C RID: 10348 RVA: 0x00089791 File Offset: 0x00087991
		public ILCursor Emit(OpCode opcode, VariableDefinition variable)
		{
			return this._Insert(this.IL.Create(opcode, variable));
		}

		// Token: 0x0600286D RID: 10349 RVA: 0x000897A6 File Offset: 0x000879A6
		public ILCursor Emit(OpCode opcode, Instruction[] targets)
		{
			return this._Insert(this.IL.Create(opcode, targets));
		}

		// Token: 0x0600286E RID: 10350 RVA: 0x000897BB File Offset: 0x000879BB
		public ILCursor Emit(OpCode opcode, Instruction target)
		{
			return this._Insert(this.IL.Create(opcode, target));
		}

		// Token: 0x0600286F RID: 10351 RVA: 0x000897D0 File Offset: 0x000879D0
		public ILCursor Emit(OpCode opcode, double value)
		{
			return this._Insert(this.IL.Create(opcode, value));
		}

		// Token: 0x06002870 RID: 10352 RVA: 0x000897E5 File Offset: 0x000879E5
		public ILCursor Emit(OpCode opcode, float value)
		{
			return this._Insert(this.IL.Create(opcode, value));
		}

		// Token: 0x06002871 RID: 10353 RVA: 0x000897FA File Offset: 0x000879FA
		public ILCursor Emit(OpCode opcode, long value)
		{
			return this._Insert(this.IL.Create(opcode, value));
		}

		// Token: 0x06002872 RID: 10354 RVA: 0x0008980F File Offset: 0x00087A0F
		public ILCursor Emit(OpCode opcode, sbyte value)
		{
			return this._Insert(this.IL.Create(opcode, value));
		}

		// Token: 0x06002873 RID: 10355 RVA: 0x00089824 File Offset: 0x00087A24
		public ILCursor Emit(OpCode opcode, byte value)
		{
			return this._Insert(this.IL.Create(opcode, value));
		}

		// Token: 0x06002874 RID: 10356 RVA: 0x00089839 File Offset: 0x00087A39
		public ILCursor Emit(OpCode opcode, string value)
		{
			return this._Insert(this.IL.Create(opcode, value));
		}

		// Token: 0x06002875 RID: 10357 RVA: 0x0008984E File Offset: 0x00087A4E
		public ILCursor Emit(OpCode opcode, FieldReference field)
		{
			return this._Insert(this.IL.Create(opcode, field));
		}

		// Token: 0x06002876 RID: 10358 RVA: 0x00089863 File Offset: 0x00087A63
		public ILCursor Emit(OpCode opcode, Mono.Cecil.CallSite site)
		{
			return this._Insert(this.IL.Create(opcode, site));
		}

		// Token: 0x06002877 RID: 10359 RVA: 0x00089878 File Offset: 0x00087A78
		public ILCursor Emit(OpCode opcode, TypeReference type)
		{
			return this._Insert(this.IL.Create(opcode, type));
		}

		// Token: 0x06002878 RID: 10360 RVA: 0x0008988D File Offset: 0x00087A8D
		public ILCursor Emit(OpCode opcode)
		{
			return this._Insert(this.IL.Create(opcode));
		}

		// Token: 0x06002879 RID: 10361 RVA: 0x000898A1 File Offset: 0x00087AA1
		public ILCursor Emit(OpCode opcode, int value)
		{
			return this._Insert(this.IL.Create(opcode, value));
		}

		// Token: 0x0600287A RID: 10362 RVA: 0x000898B6 File Offset: 0x00087AB6
		public ILCursor Emit(OpCode opcode, MethodReference method)
		{
			return this._Insert(this.IL.Create(opcode, method));
		}

		// Token: 0x0600287B RID: 10363 RVA: 0x000898CB File Offset: 0x00087ACB
		public ILCursor Emit(OpCode opcode, FieldInfo field)
		{
			return this._Insert(this.IL.Create(opcode, field));
		}

		// Token: 0x0600287C RID: 10364 RVA: 0x000898E0 File Offset: 0x00087AE0
		public ILCursor Emit(OpCode opcode, MethodBase method)
		{
			return this._Insert(this.IL.Create(opcode, method));
		}

		// Token: 0x0600287D RID: 10365 RVA: 0x000898F5 File Offset: 0x00087AF5
		public ILCursor Emit(OpCode opcode, Type type)
		{
			return this._Insert(this.IL.Create(opcode, type));
		}

		// Token: 0x0600287E RID: 10366 RVA: 0x0008990A File Offset: 0x00087B0A
		public ILCursor Emit(OpCode opcode, object operand)
		{
			return this._Insert(this.IL.Create(opcode, operand));
		}

		// Token: 0x0600287F RID: 10367 RVA: 0x0008991F File Offset: 0x00087B1F
		public ILCursor Emit<[Nullable(2)] T>(OpCode opcode, string memberName)
		{
			return this._Insert(this.IL.Create(opcode, typeof(T).GetMember(memberName, (BindingFlags)(-1)).First<MemberInfo>()));
		}

		// Token: 0x06002880 RID: 10368 RVA: 0x00089949 File Offset: 0x00087B49
		public int AddReference<[Nullable(2)] T>(in T t)
		{
			return this.Context.AddReference<T>(in t);
		}

		// Token: 0x06002881 RID: 10369 RVA: 0x00089957 File Offset: 0x00087B57
		[NullableContext(2)]
		public void EmitGetReference<T>(int id)
		{
			this.EmitLoadTypedReference(this.Context.GetReferenceCell(id), typeof(T));
		}

		// Token: 0x06002882 RID: 10370 RVA: 0x00089978 File Offset: 0x00087B78
		[NullableContext(2)]
		public int EmitReference<T>(in T t)
		{
			int num = this.AddReference<T>(in t);
			this.EmitLoadTypedReferenceUnsafe(this.Context.GetReferenceCell(num), typeof(T));
			return num;
		}

		// Token: 0x06002883 RID: 10371 RVA: 0x000899AC File Offset: 0x00087BAC
		public int EmitDelegate<[Nullable(0)] T>(T cb) where T : Delegate
		{
			Helpers.ThrowIfArgumentNull<T>(cb, "cb");
			if (cb.GetInvocationList().Length == 1 && cb.Target == null)
			{
				this.Emit(OpCodes.Call, cb.Method);
				return -1;
			}
			ValueTuple<MethodInfo, Type>? delegateInvoker = FastDelegateInvokers.GetDelegateInvoker(typeof(T));
			int num;
			if (delegateInvoker != null)
			{
				ValueTuple<MethodInfo, Type> valueOrDefault = delegateInvoker.GetValueOrDefault();
				Delegate @delegate = cb.CastDelegate(valueOrDefault.Item2);
				num = this.EmitReference<Delegate>(in @delegate);
				this.AddReference<MethodInfo>(in valueOrDefault.Item1);
				this.Emit(OpCodes.Call, valueOrDefault.Item1);
			}
			else
			{
				num = this.EmitReference<T>(in cb);
				MethodInfo method = typeof(T).GetMethod("Invoke");
				this.Emit(OpCodes.Callvirt, method);
			}
			return num;
		}

		// Token: 0x06002884 RID: 10372 RVA: 0x00089A86 File Offset: 0x00087C86
		public ILCursor EmitAdd()
		{
			return this._Insert(this.IL.Create(OpCodes.Add));
		}

		// Token: 0x06002885 RID: 10373 RVA: 0x00089A9E File Offset: 0x00087C9E
		public ILCursor EmitAddOvf()
		{
			return this._Insert(this.IL.Create(OpCodes.Add_Ovf));
		}

		// Token: 0x06002886 RID: 10374 RVA: 0x00089AB6 File Offset: 0x00087CB6
		public ILCursor EmitAddOvfUn()
		{
			return this._Insert(this.IL.Create(OpCodes.Add_Ovf_Un));
		}

		// Token: 0x06002887 RID: 10375 RVA: 0x00089ACE File Offset: 0x00087CCE
		public ILCursor EmitAnd()
		{
			return this._Insert(this.IL.Create(OpCodes.And));
		}

		// Token: 0x06002888 RID: 10376 RVA: 0x00089AE6 File Offset: 0x00087CE6
		public ILCursor EmitArglist()
		{
			return this._Insert(this.IL.Create(OpCodes.Arglist));
		}

		// Token: 0x06002889 RID: 10377 RVA: 0x00089AFE File Offset: 0x00087CFE
		public ILCursor EmitBeq(ILLabel operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Beq, operand));
		}

		// Token: 0x0600288A RID: 10378 RVA: 0x00089B17 File Offset: 0x00087D17
		public ILCursor EmitBeq(Instruction operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Beq, this.MarkLabel(operand)));
		}

		// Token: 0x0600288B RID: 10379 RVA: 0x00089B36 File Offset: 0x00087D36
		public ILCursor EmitBge(ILLabel operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Bge, operand));
		}

		// Token: 0x0600288C RID: 10380 RVA: 0x00089B4F File Offset: 0x00087D4F
		public ILCursor EmitBge(Instruction operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Bge, this.MarkLabel(operand)));
		}

		// Token: 0x0600288D RID: 10381 RVA: 0x00089B6E File Offset: 0x00087D6E
		public ILCursor EmitBgeUn(ILLabel operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Bge_Un, operand));
		}

		// Token: 0x0600288E RID: 10382 RVA: 0x00089B87 File Offset: 0x00087D87
		public ILCursor EmitBgeUn(Instruction operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Bge_Un, this.MarkLabel(operand)));
		}

		// Token: 0x0600288F RID: 10383 RVA: 0x00089BA6 File Offset: 0x00087DA6
		public ILCursor EmitBgt(ILLabel operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Bgt, operand));
		}

		// Token: 0x06002890 RID: 10384 RVA: 0x00089BBF File Offset: 0x00087DBF
		public ILCursor EmitBgt(Instruction operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Bgt, this.MarkLabel(operand)));
		}

		// Token: 0x06002891 RID: 10385 RVA: 0x00089BDE File Offset: 0x00087DDE
		public ILCursor EmitBgtUn(ILLabel operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Bgt_Un, operand));
		}

		// Token: 0x06002892 RID: 10386 RVA: 0x00089BF7 File Offset: 0x00087DF7
		public ILCursor EmitBgtUn(Instruction operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Bgt_Un, this.MarkLabel(operand)));
		}

		// Token: 0x06002893 RID: 10387 RVA: 0x00089C16 File Offset: 0x00087E16
		public ILCursor EmitBle(ILLabel operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Ble, operand));
		}

		// Token: 0x06002894 RID: 10388 RVA: 0x00089C2F File Offset: 0x00087E2F
		public ILCursor EmitBle(Instruction operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Ble, this.MarkLabel(operand)));
		}

		// Token: 0x06002895 RID: 10389 RVA: 0x00089C4E File Offset: 0x00087E4E
		public ILCursor EmitBleUn(ILLabel operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Ble_Un, operand));
		}

		// Token: 0x06002896 RID: 10390 RVA: 0x00089C67 File Offset: 0x00087E67
		public ILCursor EmitBleUn(Instruction operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Ble_Un, this.MarkLabel(operand)));
		}

		// Token: 0x06002897 RID: 10391 RVA: 0x00089C86 File Offset: 0x00087E86
		public ILCursor EmitBlt(ILLabel operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Blt, operand));
		}

		// Token: 0x06002898 RID: 10392 RVA: 0x00089C9F File Offset: 0x00087E9F
		public ILCursor EmitBlt(Instruction operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Blt, this.MarkLabel(operand)));
		}

		// Token: 0x06002899 RID: 10393 RVA: 0x00089CBE File Offset: 0x00087EBE
		public ILCursor EmitBltUn(ILLabel operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Blt_Un, operand));
		}

		// Token: 0x0600289A RID: 10394 RVA: 0x00089CD7 File Offset: 0x00087ED7
		public ILCursor EmitBltUn(Instruction operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Blt_Un, this.MarkLabel(operand)));
		}

		// Token: 0x0600289B RID: 10395 RVA: 0x00089CF6 File Offset: 0x00087EF6
		public ILCursor EmitBneUn(ILLabel operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Bne_Un, operand));
		}

		// Token: 0x0600289C RID: 10396 RVA: 0x00089D0F File Offset: 0x00087F0F
		public ILCursor EmitBneUn(Instruction operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Bne_Un, this.MarkLabel(operand)));
		}

		// Token: 0x0600289D RID: 10397 RVA: 0x00089D2E File Offset: 0x00087F2E
		public ILCursor EmitBox(TypeReference operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Box, operand));
		}

		// Token: 0x0600289E RID: 10398 RVA: 0x00089D47 File Offset: 0x00087F47
		public ILCursor EmitBox(Type operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Box, this.Context.Import(operand)));
		}

		// Token: 0x0600289F RID: 10399 RVA: 0x00089D6B File Offset: 0x00087F6B
		public ILCursor EmitBr(ILLabel operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Br, operand));
		}

		// Token: 0x060028A0 RID: 10400 RVA: 0x00089D84 File Offset: 0x00087F84
		public ILCursor EmitBr(Instruction operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Br, this.MarkLabel(operand)));
		}

		// Token: 0x060028A1 RID: 10401 RVA: 0x00089DA3 File Offset: 0x00087FA3
		public ILCursor EmitBreak()
		{
			return this._Insert(this.IL.Create(OpCodes.Break));
		}

		// Token: 0x060028A2 RID: 10402 RVA: 0x00089DBB File Offset: 0x00087FBB
		public ILCursor EmitBrfalse(ILLabel operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Brfalse, operand));
		}

		// Token: 0x060028A3 RID: 10403 RVA: 0x00089DD4 File Offset: 0x00087FD4
		public ILCursor EmitBrfalse(Instruction operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Brfalse, this.MarkLabel(operand)));
		}

		// Token: 0x060028A4 RID: 10404 RVA: 0x00089DF3 File Offset: 0x00087FF3
		public ILCursor EmitBrtrue(ILLabel operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Brtrue, operand));
		}

		// Token: 0x060028A5 RID: 10405 RVA: 0x00089E0C File Offset: 0x0008800C
		public ILCursor EmitBrtrue(Instruction operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Brtrue, this.MarkLabel(operand)));
		}

		// Token: 0x060028A6 RID: 10406 RVA: 0x00089E2B File Offset: 0x0008802B
		public ILCursor EmitCall(MethodReference operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Call, operand));
		}

		// Token: 0x060028A7 RID: 10407 RVA: 0x00089E44 File Offset: 0x00088044
		public ILCursor EmitCall(MethodBase operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Call, this.Context.Import(operand)));
		}

		// Token: 0x060028A8 RID: 10408 RVA: 0x00089E68 File Offset: 0x00088068
		public ILCursor EmitCalli(IMethodSignature operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Calli, operand));
		}

		// Token: 0x060028A9 RID: 10409 RVA: 0x00089E81 File Offset: 0x00088081
		public ILCursor EmitCallvirt(MethodReference operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Callvirt, operand));
		}

		// Token: 0x060028AA RID: 10410 RVA: 0x00089E9A File Offset: 0x0008809A
		public ILCursor EmitCallvirt(MethodBase operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Callvirt, this.Context.Import(operand)));
		}

		// Token: 0x060028AB RID: 10411 RVA: 0x00089EBE File Offset: 0x000880BE
		public ILCursor EmitCastclass(TypeReference operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Castclass, operand));
		}

		// Token: 0x060028AC RID: 10412 RVA: 0x00089ED7 File Offset: 0x000880D7
		public ILCursor EmitCastclass(Type operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Castclass, this.Context.Import(operand)));
		}

		// Token: 0x060028AD RID: 10413 RVA: 0x00089EFB File Offset: 0x000880FB
		public ILCursor EmitCeq()
		{
			return this._Insert(this.IL.Create(OpCodes.Ceq));
		}

		// Token: 0x060028AE RID: 10414 RVA: 0x00089F13 File Offset: 0x00088113
		public ILCursor EmitCgt()
		{
			return this._Insert(this.IL.Create(OpCodes.Cgt));
		}

		// Token: 0x060028AF RID: 10415 RVA: 0x00089F2B File Offset: 0x0008812B
		public ILCursor EmitCgtUn()
		{
			return this._Insert(this.IL.Create(OpCodes.Cgt_Un));
		}

		// Token: 0x060028B0 RID: 10416 RVA: 0x00089F43 File Offset: 0x00088143
		public ILCursor EmitCkfinite()
		{
			return this._Insert(this.IL.Create(OpCodes.Ckfinite));
		}

		// Token: 0x060028B1 RID: 10417 RVA: 0x00089F5B File Offset: 0x0008815B
		public ILCursor EmitClt()
		{
			return this._Insert(this.IL.Create(OpCodes.Clt));
		}

		// Token: 0x060028B2 RID: 10418 RVA: 0x00089F73 File Offset: 0x00088173
		public ILCursor EmitCltUn()
		{
			return this._Insert(this.IL.Create(OpCodes.Clt_Un));
		}

		// Token: 0x060028B3 RID: 10419 RVA: 0x00089F8B File Offset: 0x0008818B
		public ILCursor EmitConstrained(TypeReference operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Constrained, operand));
		}

		// Token: 0x060028B4 RID: 10420 RVA: 0x00089FA4 File Offset: 0x000881A4
		public ILCursor EmitConstrained(Type operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Constrained, this.Context.Import(operand)));
		}

		// Token: 0x060028B5 RID: 10421 RVA: 0x00089FC8 File Offset: 0x000881C8
		public ILCursor EmitConvI()
		{
			return this._Insert(this.IL.Create(OpCodes.Conv_I));
		}

		// Token: 0x060028B6 RID: 10422 RVA: 0x00089FE0 File Offset: 0x000881E0
		public ILCursor EmitConvI1()
		{
			return this._Insert(this.IL.Create(OpCodes.Conv_I1));
		}

		// Token: 0x060028B7 RID: 10423 RVA: 0x00089FF8 File Offset: 0x000881F8
		public ILCursor EmitConvI2()
		{
			return this._Insert(this.IL.Create(OpCodes.Conv_I2));
		}

		// Token: 0x060028B8 RID: 10424 RVA: 0x0008A010 File Offset: 0x00088210
		public ILCursor EmitConvI4()
		{
			return this._Insert(this.IL.Create(OpCodes.Conv_I4));
		}

		// Token: 0x060028B9 RID: 10425 RVA: 0x0008A028 File Offset: 0x00088228
		public ILCursor EmitConvI8()
		{
			return this._Insert(this.IL.Create(OpCodes.Conv_I8));
		}

		// Token: 0x060028BA RID: 10426 RVA: 0x0008A040 File Offset: 0x00088240
		public ILCursor EmitConvOvfI()
		{
			return this._Insert(this.IL.Create(OpCodes.Conv_Ovf_I));
		}

		// Token: 0x060028BB RID: 10427 RVA: 0x0008A058 File Offset: 0x00088258
		public ILCursor EmitConvOvfIUn()
		{
			return this._Insert(this.IL.Create(OpCodes.Conv_Ovf_I_Un));
		}

		// Token: 0x060028BC RID: 10428 RVA: 0x0008A070 File Offset: 0x00088270
		public ILCursor EmitConvOvfI1()
		{
			return this._Insert(this.IL.Create(OpCodes.Conv_Ovf_I1));
		}

		// Token: 0x060028BD RID: 10429 RVA: 0x0008A088 File Offset: 0x00088288
		public ILCursor EmitConvOvfI1Un()
		{
			return this._Insert(this.IL.Create(OpCodes.Conv_Ovf_I1_Un));
		}

		// Token: 0x060028BE RID: 10430 RVA: 0x0008A0A0 File Offset: 0x000882A0
		public ILCursor EmitConvOvfI2()
		{
			return this._Insert(this.IL.Create(OpCodes.Conv_Ovf_I2));
		}

		// Token: 0x060028BF RID: 10431 RVA: 0x0008A0B8 File Offset: 0x000882B8
		public ILCursor EmitConvOvfI2Un()
		{
			return this._Insert(this.IL.Create(OpCodes.Conv_Ovf_I2_Un));
		}

		// Token: 0x060028C0 RID: 10432 RVA: 0x0008A0D0 File Offset: 0x000882D0
		public ILCursor EmitConvOvfI4()
		{
			return this._Insert(this.IL.Create(OpCodes.Conv_Ovf_I4));
		}

		// Token: 0x060028C1 RID: 10433 RVA: 0x0008A0E8 File Offset: 0x000882E8
		public ILCursor EmitConvOvfI4Un()
		{
			return this._Insert(this.IL.Create(OpCodes.Conv_Ovf_I4_Un));
		}

		// Token: 0x060028C2 RID: 10434 RVA: 0x0008A100 File Offset: 0x00088300
		public ILCursor EmitConvOvfI8()
		{
			return this._Insert(this.IL.Create(OpCodes.Conv_Ovf_I8));
		}

		// Token: 0x060028C3 RID: 10435 RVA: 0x0008A118 File Offset: 0x00088318
		public ILCursor EmitConvOvfI8Un()
		{
			return this._Insert(this.IL.Create(OpCodes.Conv_Ovf_I8_Un));
		}

		// Token: 0x060028C4 RID: 10436 RVA: 0x0008A130 File Offset: 0x00088330
		public ILCursor EmitConvOvfU()
		{
			return this._Insert(this.IL.Create(OpCodes.Conv_Ovf_U));
		}

		// Token: 0x060028C5 RID: 10437 RVA: 0x0008A148 File Offset: 0x00088348
		public ILCursor EmitConvOvfUUn()
		{
			return this._Insert(this.IL.Create(OpCodes.Conv_Ovf_U_Un));
		}

		// Token: 0x060028C6 RID: 10438 RVA: 0x0008A160 File Offset: 0x00088360
		public ILCursor EmitConvOvfU1()
		{
			return this._Insert(this.IL.Create(OpCodes.Conv_Ovf_U1));
		}

		// Token: 0x060028C7 RID: 10439 RVA: 0x0008A178 File Offset: 0x00088378
		public ILCursor EmitConvOvfU1Un()
		{
			return this._Insert(this.IL.Create(OpCodes.Conv_Ovf_U1_Un));
		}

		// Token: 0x060028C8 RID: 10440 RVA: 0x0008A190 File Offset: 0x00088390
		public ILCursor EmitConvOvfU2()
		{
			return this._Insert(this.IL.Create(OpCodes.Conv_Ovf_U2));
		}

		// Token: 0x060028C9 RID: 10441 RVA: 0x0008A1A8 File Offset: 0x000883A8
		public ILCursor EmitConvOvfU2Un()
		{
			return this._Insert(this.IL.Create(OpCodes.Conv_Ovf_U2_Un));
		}

		// Token: 0x060028CA RID: 10442 RVA: 0x0008A1C0 File Offset: 0x000883C0
		public ILCursor EmitConvOvfU4()
		{
			return this._Insert(this.IL.Create(OpCodes.Conv_Ovf_U4));
		}

		// Token: 0x060028CB RID: 10443 RVA: 0x0008A1D8 File Offset: 0x000883D8
		public ILCursor EmitConvOvfU4Un()
		{
			return this._Insert(this.IL.Create(OpCodes.Conv_Ovf_U4_Un));
		}

		// Token: 0x060028CC RID: 10444 RVA: 0x0008A1F0 File Offset: 0x000883F0
		public ILCursor EmitConvOvfU8()
		{
			return this._Insert(this.IL.Create(OpCodes.Conv_Ovf_U8));
		}

		// Token: 0x060028CD RID: 10445 RVA: 0x0008A208 File Offset: 0x00088408
		public ILCursor EmitConvOvfU8Un()
		{
			return this._Insert(this.IL.Create(OpCodes.Conv_Ovf_U8_Un));
		}

		// Token: 0x060028CE RID: 10446 RVA: 0x0008A220 File Offset: 0x00088420
		public ILCursor EmitConvRUn()
		{
			return this._Insert(this.IL.Create(OpCodes.Conv_R_Un));
		}

		// Token: 0x060028CF RID: 10447 RVA: 0x0008A238 File Offset: 0x00088438
		public ILCursor EmitConvR4()
		{
			return this._Insert(this.IL.Create(OpCodes.Conv_R4));
		}

		// Token: 0x060028D0 RID: 10448 RVA: 0x0008A250 File Offset: 0x00088450
		public ILCursor EmitConvR8()
		{
			return this._Insert(this.IL.Create(OpCodes.Conv_R8));
		}

		// Token: 0x060028D1 RID: 10449 RVA: 0x0008A268 File Offset: 0x00088468
		public ILCursor EmitConvU()
		{
			return this._Insert(this.IL.Create(OpCodes.Conv_U));
		}

		// Token: 0x060028D2 RID: 10450 RVA: 0x0008A280 File Offset: 0x00088480
		public ILCursor EmitConvU1()
		{
			return this._Insert(this.IL.Create(OpCodes.Conv_U1));
		}

		// Token: 0x060028D3 RID: 10451 RVA: 0x0008A298 File Offset: 0x00088498
		public ILCursor EmitConvU2()
		{
			return this._Insert(this.IL.Create(OpCodes.Conv_U2));
		}

		// Token: 0x060028D4 RID: 10452 RVA: 0x0008A2B0 File Offset: 0x000884B0
		public ILCursor EmitConvU4()
		{
			return this._Insert(this.IL.Create(OpCodes.Conv_U4));
		}

		// Token: 0x060028D5 RID: 10453 RVA: 0x0008A2C8 File Offset: 0x000884C8
		public ILCursor EmitConvU8()
		{
			return this._Insert(this.IL.Create(OpCodes.Conv_U8));
		}

		// Token: 0x060028D6 RID: 10454 RVA: 0x0008A2E0 File Offset: 0x000884E0
		public ILCursor EmitCpblk()
		{
			return this._Insert(this.IL.Create(OpCodes.Cpblk));
		}

		// Token: 0x060028D7 RID: 10455 RVA: 0x0008A2F8 File Offset: 0x000884F8
		public ILCursor EmitCpobj(TypeReference operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Cpobj, operand));
		}

		// Token: 0x060028D8 RID: 10456 RVA: 0x0008A311 File Offset: 0x00088511
		public ILCursor EmitCpobj(Type operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Cpobj, this.Context.Import(operand)));
		}

		// Token: 0x060028D9 RID: 10457 RVA: 0x0008A335 File Offset: 0x00088535
		public ILCursor EmitDiv()
		{
			return this._Insert(this.IL.Create(OpCodes.Div));
		}

		// Token: 0x060028DA RID: 10458 RVA: 0x0008A34D File Offset: 0x0008854D
		public ILCursor EmitDivUn()
		{
			return this._Insert(this.IL.Create(OpCodes.Div_Un));
		}

		// Token: 0x060028DB RID: 10459 RVA: 0x0008A365 File Offset: 0x00088565
		public ILCursor EmitDup()
		{
			return this._Insert(this.IL.Create(OpCodes.Dup));
		}

		// Token: 0x060028DC RID: 10460 RVA: 0x0008A37D File Offset: 0x0008857D
		public ILCursor EmitEndfilter()
		{
			return this._Insert(this.IL.Create(OpCodes.Endfilter));
		}

		// Token: 0x060028DD RID: 10461 RVA: 0x0008A395 File Offset: 0x00088595
		public ILCursor EmitEndfinally()
		{
			return this._Insert(this.IL.Create(OpCodes.Endfinally));
		}

		// Token: 0x060028DE RID: 10462 RVA: 0x0008A3AD File Offset: 0x000885AD
		public ILCursor EmitInitblk()
		{
			return this._Insert(this.IL.Create(OpCodes.Initblk));
		}

		// Token: 0x060028DF RID: 10463 RVA: 0x0008A3C5 File Offset: 0x000885C5
		public ILCursor EmitInitobj(TypeReference operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Initobj, operand));
		}

		// Token: 0x060028E0 RID: 10464 RVA: 0x0008A3DE File Offset: 0x000885DE
		public ILCursor EmitInitobj(Type operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Initobj, this.Context.Import(operand)));
		}

		// Token: 0x060028E1 RID: 10465 RVA: 0x0008A402 File Offset: 0x00088602
		public ILCursor EmitIsinst(TypeReference operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Isinst, operand));
		}

		// Token: 0x060028E2 RID: 10466 RVA: 0x0008A41B File Offset: 0x0008861B
		public ILCursor EmitIsinst(Type operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Isinst, this.Context.Import(operand)));
		}

		// Token: 0x060028E3 RID: 10467 RVA: 0x0008A43F File Offset: 0x0008863F
		public ILCursor EmitJmp(MethodReference operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Jmp, operand));
		}

		// Token: 0x060028E4 RID: 10468 RVA: 0x0008A458 File Offset: 0x00088658
		public ILCursor EmitJmp(MethodBase operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Jmp, this.Context.Import(operand)));
		}

		// Token: 0x060028E5 RID: 10469 RVA: 0x0008A47C File Offset: 0x0008867C
		public ILCursor EmitLdarg0()
		{
			return this._Insert(this.IL.Create(OpCodes.Ldarg_0));
		}

		// Token: 0x060028E6 RID: 10470 RVA: 0x0008A494 File Offset: 0x00088694
		public ILCursor EmitLdarg1()
		{
			return this._Insert(this.IL.Create(OpCodes.Ldarg_1));
		}

		// Token: 0x060028E7 RID: 10471 RVA: 0x0008A4AC File Offset: 0x000886AC
		public ILCursor EmitLdarg2()
		{
			return this._Insert(this.IL.Create(OpCodes.Ldarg_2));
		}

		// Token: 0x060028E8 RID: 10472 RVA: 0x0008A4C4 File Offset: 0x000886C4
		public ILCursor EmitLdarg3()
		{
			return this._Insert(this.IL.Create(OpCodes.Ldarg_3));
		}

		// Token: 0x060028E9 RID: 10473 RVA: 0x0008A4DC File Offset: 0x000886DC
		public ILCursor EmitLdarg(int operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Ldarg, operand));
		}

		// Token: 0x060028EA RID: 10474 RVA: 0x0008A4DC File Offset: 0x000886DC
		public ILCursor EmitLdarg(uint operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Ldarg, (int)operand));
		}

		// Token: 0x060028EB RID: 10475 RVA: 0x0008A4F5 File Offset: 0x000886F5
		public ILCursor EmitLdarg(ParameterReference operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Ldarg, operand));
		}

		// Token: 0x060028EC RID: 10476 RVA: 0x0008A50E File Offset: 0x0008870E
		public ILCursor EmitLdarga(int operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Ldarga, operand));
		}

		// Token: 0x060028ED RID: 10477 RVA: 0x0008A50E File Offset: 0x0008870E
		public ILCursor EmitLdarga(uint operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Ldarga, (int)operand));
		}

		// Token: 0x060028EE RID: 10478 RVA: 0x0008A527 File Offset: 0x00088727
		public ILCursor EmitLdarga(ParameterReference operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Ldarga, operand));
		}

		// Token: 0x060028EF RID: 10479 RVA: 0x0008A540 File Offset: 0x00088740
		public ILCursor EmitLdcI4(int operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Ldc_I4, operand));
		}

		// Token: 0x060028F0 RID: 10480 RVA: 0x0008A540 File Offset: 0x00088740
		public ILCursor EmitLdcI4(uint operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Ldc_I4, (int)operand));
		}

		// Token: 0x060028F1 RID: 10481 RVA: 0x0008A559 File Offset: 0x00088759
		public ILCursor EmitLdcI8(long operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Ldc_I8, operand));
		}

		// Token: 0x060028F2 RID: 10482 RVA: 0x0008A559 File Offset: 0x00088759
		public ILCursor EmitLdcI8(ulong operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Ldc_I8, (long)operand));
		}

		// Token: 0x060028F3 RID: 10483 RVA: 0x0008A572 File Offset: 0x00088772
		public ILCursor EmitLdcR4(float operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Ldc_R4, operand));
		}

		// Token: 0x060028F4 RID: 10484 RVA: 0x0008A58B File Offset: 0x0008878B
		public ILCursor EmitLdcR8(double operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Ldc_R8, operand));
		}

		// Token: 0x060028F5 RID: 10485 RVA: 0x0008A5A4 File Offset: 0x000887A4
		public ILCursor EmitLdelemAny(TypeReference operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Ldelem_Any, operand));
		}

		// Token: 0x060028F6 RID: 10486 RVA: 0x0008A5BD File Offset: 0x000887BD
		public ILCursor EmitLdelemAny(Type operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Ldelem_Any, this.Context.Import(operand)));
		}

		// Token: 0x060028F7 RID: 10487 RVA: 0x0008A5E1 File Offset: 0x000887E1
		public ILCursor EmitLdelemI()
		{
			return this._Insert(this.IL.Create(OpCodes.Ldelem_I));
		}

		// Token: 0x060028F8 RID: 10488 RVA: 0x0008A5F9 File Offset: 0x000887F9
		public ILCursor EmitLdelemI1()
		{
			return this._Insert(this.IL.Create(OpCodes.Ldelem_I1));
		}

		// Token: 0x060028F9 RID: 10489 RVA: 0x0008A611 File Offset: 0x00088811
		public ILCursor EmitLdelemI2()
		{
			return this._Insert(this.IL.Create(OpCodes.Ldelem_I2));
		}

		// Token: 0x060028FA RID: 10490 RVA: 0x0008A629 File Offset: 0x00088829
		public ILCursor EmitLdelemI4()
		{
			return this._Insert(this.IL.Create(OpCodes.Ldelem_I4));
		}

		// Token: 0x060028FB RID: 10491 RVA: 0x0008A641 File Offset: 0x00088841
		public ILCursor EmitLdelemI8()
		{
			return this._Insert(this.IL.Create(OpCodes.Ldelem_I8));
		}

		// Token: 0x060028FC RID: 10492 RVA: 0x0008A659 File Offset: 0x00088859
		public ILCursor EmitLdelemR4()
		{
			return this._Insert(this.IL.Create(OpCodes.Ldelem_R4));
		}

		// Token: 0x060028FD RID: 10493 RVA: 0x0008A671 File Offset: 0x00088871
		public ILCursor EmitLdelemR8()
		{
			return this._Insert(this.IL.Create(OpCodes.Ldelem_R8));
		}

		// Token: 0x060028FE RID: 10494 RVA: 0x0008A689 File Offset: 0x00088889
		public ILCursor EmitLdelemRef()
		{
			return this._Insert(this.IL.Create(OpCodes.Ldelem_Ref));
		}

		// Token: 0x060028FF RID: 10495 RVA: 0x0008A6A1 File Offset: 0x000888A1
		public ILCursor EmitLdelemU1()
		{
			return this._Insert(this.IL.Create(OpCodes.Ldelem_U1));
		}

		// Token: 0x06002900 RID: 10496 RVA: 0x0008A6B9 File Offset: 0x000888B9
		public ILCursor EmitLdelemU2()
		{
			return this._Insert(this.IL.Create(OpCodes.Ldelem_U2));
		}

		// Token: 0x06002901 RID: 10497 RVA: 0x0008A6D1 File Offset: 0x000888D1
		public ILCursor EmitLdelemU4()
		{
			return this._Insert(this.IL.Create(OpCodes.Ldelem_U4));
		}

		// Token: 0x06002902 RID: 10498 RVA: 0x0008A6E9 File Offset: 0x000888E9
		public ILCursor EmitLdelema(TypeReference operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Ldelema, operand));
		}

		// Token: 0x06002903 RID: 10499 RVA: 0x0008A702 File Offset: 0x00088902
		public ILCursor EmitLdelema(Type operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Ldelema, this.Context.Import(operand)));
		}

		// Token: 0x06002904 RID: 10500 RVA: 0x0008A726 File Offset: 0x00088926
		public ILCursor EmitLdfld(FieldReference operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Ldfld, operand));
		}

		// Token: 0x06002905 RID: 10501 RVA: 0x0008A73F File Offset: 0x0008893F
		public ILCursor EmitLdfld(FieldInfo operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Ldfld, this.Context.Import(operand)));
		}

		// Token: 0x06002906 RID: 10502 RVA: 0x0008A763 File Offset: 0x00088963
		public ILCursor EmitLdflda(FieldReference operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Ldflda, operand));
		}

		// Token: 0x06002907 RID: 10503 RVA: 0x0008A77C File Offset: 0x0008897C
		public ILCursor EmitLdflda(FieldInfo operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Ldflda, this.Context.Import(operand)));
		}

		// Token: 0x06002908 RID: 10504 RVA: 0x0008A7A0 File Offset: 0x000889A0
		public ILCursor EmitLdftn(MethodReference operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Ldftn, operand));
		}

		// Token: 0x06002909 RID: 10505 RVA: 0x0008A7B9 File Offset: 0x000889B9
		public ILCursor EmitLdftn(MethodBase operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Ldftn, this.Context.Import(operand)));
		}

		// Token: 0x0600290A RID: 10506 RVA: 0x0008A7DD File Offset: 0x000889DD
		public ILCursor EmitLdindI()
		{
			return this._Insert(this.IL.Create(OpCodes.Ldind_I));
		}

		// Token: 0x0600290B RID: 10507 RVA: 0x0008A7F5 File Offset: 0x000889F5
		public ILCursor EmitLdindI1()
		{
			return this._Insert(this.IL.Create(OpCodes.Ldind_I1));
		}

		// Token: 0x0600290C RID: 10508 RVA: 0x0008A80D File Offset: 0x00088A0D
		public ILCursor EmitLdindI2()
		{
			return this._Insert(this.IL.Create(OpCodes.Ldind_I2));
		}

		// Token: 0x0600290D RID: 10509 RVA: 0x0008A825 File Offset: 0x00088A25
		public ILCursor EmitLdindI4()
		{
			return this._Insert(this.IL.Create(OpCodes.Ldind_I4));
		}

		// Token: 0x0600290E RID: 10510 RVA: 0x0008A83D File Offset: 0x00088A3D
		public ILCursor EmitLdindI8()
		{
			return this._Insert(this.IL.Create(OpCodes.Ldind_I8));
		}

		// Token: 0x0600290F RID: 10511 RVA: 0x0008A855 File Offset: 0x00088A55
		public ILCursor EmitLdindR4()
		{
			return this._Insert(this.IL.Create(OpCodes.Ldind_R4));
		}

		// Token: 0x06002910 RID: 10512 RVA: 0x0008A86D File Offset: 0x00088A6D
		public ILCursor EmitLdindR8()
		{
			return this._Insert(this.IL.Create(OpCodes.Ldind_R8));
		}

		// Token: 0x06002911 RID: 10513 RVA: 0x0008A885 File Offset: 0x00088A85
		public ILCursor EmitLdindRef()
		{
			return this._Insert(this.IL.Create(OpCodes.Ldind_Ref));
		}

		// Token: 0x06002912 RID: 10514 RVA: 0x0008A89D File Offset: 0x00088A9D
		public ILCursor EmitLdindU1()
		{
			return this._Insert(this.IL.Create(OpCodes.Ldind_U1));
		}

		// Token: 0x06002913 RID: 10515 RVA: 0x0008A8B5 File Offset: 0x00088AB5
		public ILCursor EmitLdindU2()
		{
			return this._Insert(this.IL.Create(OpCodes.Ldind_U2));
		}

		// Token: 0x06002914 RID: 10516 RVA: 0x0008A8CD File Offset: 0x00088ACD
		public ILCursor EmitLdindU4()
		{
			return this._Insert(this.IL.Create(OpCodes.Ldind_U4));
		}

		// Token: 0x06002915 RID: 10517 RVA: 0x0008A8E5 File Offset: 0x00088AE5
		public ILCursor EmitLdlen()
		{
			return this._Insert(this.IL.Create(OpCodes.Ldlen));
		}

		// Token: 0x06002916 RID: 10518 RVA: 0x0008A8FD File Offset: 0x00088AFD
		public ILCursor EmitLdloc0()
		{
			return this._Insert(this.IL.Create(OpCodes.Ldloc_0));
		}

		// Token: 0x06002917 RID: 10519 RVA: 0x0008A915 File Offset: 0x00088B15
		public ILCursor EmitLdloc1()
		{
			return this._Insert(this.IL.Create(OpCodes.Ldloc_1));
		}

		// Token: 0x06002918 RID: 10520 RVA: 0x0008A92D File Offset: 0x00088B2D
		public ILCursor EmitLdloc2()
		{
			return this._Insert(this.IL.Create(OpCodes.Ldloc_2));
		}

		// Token: 0x06002919 RID: 10521 RVA: 0x0008A945 File Offset: 0x00088B45
		public ILCursor EmitLdloc3()
		{
			return this._Insert(this.IL.Create(OpCodes.Ldloc_3));
		}

		// Token: 0x0600291A RID: 10522 RVA: 0x0008A95D File Offset: 0x00088B5D
		public ILCursor EmitLdloc(int operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Ldloc, operand));
		}

		// Token: 0x0600291B RID: 10523 RVA: 0x0008A95D File Offset: 0x00088B5D
		public ILCursor EmitLdloc(uint operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Ldloc, (int)operand));
		}

		// Token: 0x0600291C RID: 10524 RVA: 0x0008A976 File Offset: 0x00088B76
		public ILCursor EmitLdloc(VariableReference operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Ldloc, operand));
		}

		// Token: 0x0600291D RID: 10525 RVA: 0x0008A98F File Offset: 0x00088B8F
		public ILCursor EmitLdloca(int operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Ldloca, operand));
		}

		// Token: 0x0600291E RID: 10526 RVA: 0x0008A98F File Offset: 0x00088B8F
		public ILCursor EmitLdloca(uint operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Ldloca, (int)operand));
		}

		// Token: 0x0600291F RID: 10527 RVA: 0x0008A9A8 File Offset: 0x00088BA8
		public ILCursor EmitLdloca(VariableReference operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Ldloca, operand));
		}

		// Token: 0x06002920 RID: 10528 RVA: 0x0008A9C1 File Offset: 0x00088BC1
		public ILCursor EmitLdnull()
		{
			return this._Insert(this.IL.Create(OpCodes.Ldnull));
		}

		// Token: 0x06002921 RID: 10529 RVA: 0x0008A9D9 File Offset: 0x00088BD9
		public ILCursor EmitLdobj(TypeReference operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Ldobj, operand));
		}

		// Token: 0x06002922 RID: 10530 RVA: 0x0008A9F2 File Offset: 0x00088BF2
		public ILCursor EmitLdobj(Type operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Ldobj, this.Context.Import(operand)));
		}

		// Token: 0x06002923 RID: 10531 RVA: 0x0008AA16 File Offset: 0x00088C16
		public ILCursor EmitLdsfld(FieldReference operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Ldsfld, operand));
		}

		// Token: 0x06002924 RID: 10532 RVA: 0x0008AA2F File Offset: 0x00088C2F
		public ILCursor EmitLdsfld(FieldInfo operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Ldsfld, this.Context.Import(operand)));
		}

		// Token: 0x06002925 RID: 10533 RVA: 0x0008AA53 File Offset: 0x00088C53
		public ILCursor EmitLdsflda(FieldReference operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Ldsflda, operand));
		}

		// Token: 0x06002926 RID: 10534 RVA: 0x0008AA6C File Offset: 0x00088C6C
		public ILCursor EmitLdsflda(FieldInfo operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Ldsflda, this.Context.Import(operand)));
		}

		// Token: 0x06002927 RID: 10535 RVA: 0x0008AA90 File Offset: 0x00088C90
		public ILCursor EmitLdstr(string operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Ldstr, operand));
		}

		// Token: 0x06002928 RID: 10536 RVA: 0x0008AAA9 File Offset: 0x00088CA9
		public ILCursor EmitLdtoken(IMetadataTokenProvider operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Ldtoken, operand));
		}

		// Token: 0x06002929 RID: 10537 RVA: 0x0008AAC2 File Offset: 0x00088CC2
		public ILCursor EmitLdtoken(Type operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Ldtoken, this.Context.Import(operand)));
		}

		// Token: 0x0600292A RID: 10538 RVA: 0x0008AAE6 File Offset: 0x00088CE6
		public ILCursor EmitLdtoken(FieldInfo operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Ldtoken, this.Context.Import(operand)));
		}

		// Token: 0x0600292B RID: 10539 RVA: 0x0008AB0A File Offset: 0x00088D0A
		public ILCursor EmitLdtoken(MethodBase operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Ldtoken, this.Context.Import(operand)));
		}

		// Token: 0x0600292C RID: 10540 RVA: 0x0008AB2E File Offset: 0x00088D2E
		public ILCursor EmitLdvirtftn(MethodReference operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Ldvirtftn, operand));
		}

		// Token: 0x0600292D RID: 10541 RVA: 0x0008AB47 File Offset: 0x00088D47
		public ILCursor EmitLdvirtftn(MethodBase operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Ldvirtftn, this.Context.Import(operand)));
		}

		// Token: 0x0600292E RID: 10542 RVA: 0x0008AB6B File Offset: 0x00088D6B
		public ILCursor EmitLeave(ILLabel operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Leave, operand));
		}

		// Token: 0x0600292F RID: 10543 RVA: 0x0008AB84 File Offset: 0x00088D84
		public ILCursor EmitLeave(Instruction operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Leave, this.MarkLabel(operand)));
		}

		// Token: 0x06002930 RID: 10544 RVA: 0x0008ABA3 File Offset: 0x00088DA3
		public ILCursor EmitLocalloc()
		{
			return this._Insert(this.IL.Create(OpCodes.Localloc));
		}

		// Token: 0x06002931 RID: 10545 RVA: 0x0008ABBB File Offset: 0x00088DBB
		public ILCursor EmitMkrefany(TypeReference operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Mkrefany, operand));
		}

		// Token: 0x06002932 RID: 10546 RVA: 0x0008ABD4 File Offset: 0x00088DD4
		public ILCursor EmitMkrefany(Type operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Mkrefany, this.Context.Import(operand)));
		}

		// Token: 0x06002933 RID: 10547 RVA: 0x0008ABF8 File Offset: 0x00088DF8
		public ILCursor EmitMul()
		{
			return this._Insert(this.IL.Create(OpCodes.Mul));
		}

		// Token: 0x06002934 RID: 10548 RVA: 0x0008AC10 File Offset: 0x00088E10
		public ILCursor EmitMulOvf()
		{
			return this._Insert(this.IL.Create(OpCodes.Mul_Ovf));
		}

		// Token: 0x06002935 RID: 10549 RVA: 0x0008AC28 File Offset: 0x00088E28
		public ILCursor EmitMulOvfUn()
		{
			return this._Insert(this.IL.Create(OpCodes.Mul_Ovf_Un));
		}

		// Token: 0x06002936 RID: 10550 RVA: 0x0008AC40 File Offset: 0x00088E40
		public ILCursor EmitNeg()
		{
			return this._Insert(this.IL.Create(OpCodes.Neg));
		}

		// Token: 0x06002937 RID: 10551 RVA: 0x0008AC58 File Offset: 0x00088E58
		public ILCursor EmitNewarr(TypeReference operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Newarr, operand));
		}

		// Token: 0x06002938 RID: 10552 RVA: 0x0008AC71 File Offset: 0x00088E71
		public ILCursor EmitNewarr(Type operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Newarr, this.Context.Import(operand)));
		}

		// Token: 0x06002939 RID: 10553 RVA: 0x0008AC95 File Offset: 0x00088E95
		public ILCursor EmitNewobj(MethodReference operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Newobj, operand));
		}

		// Token: 0x0600293A RID: 10554 RVA: 0x0008ACAE File Offset: 0x00088EAE
		public ILCursor EmitNewobj(MethodBase operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Newobj, this.Context.Import(operand)));
		}

		// Token: 0x0600293B RID: 10555 RVA: 0x0008ACD2 File Offset: 0x00088ED2
		public ILCursor EmitNop()
		{
			return this._Insert(this.IL.Create(OpCodes.Nop));
		}

		// Token: 0x0600293C RID: 10556 RVA: 0x0008ACEA File Offset: 0x00088EEA
		public ILCursor EmitNot()
		{
			return this._Insert(this.IL.Create(OpCodes.Not));
		}

		// Token: 0x0600293D RID: 10557 RVA: 0x0008AD02 File Offset: 0x00088F02
		public ILCursor EmitOr()
		{
			return this._Insert(this.IL.Create(OpCodes.Or));
		}

		// Token: 0x0600293E RID: 10558 RVA: 0x0008AD1A File Offset: 0x00088F1A
		public ILCursor EmitPop()
		{
			return this._Insert(this.IL.Create(OpCodes.Pop));
		}

		// Token: 0x0600293F RID: 10559 RVA: 0x0008AD32 File Offset: 0x00088F32
		public ILCursor EmitReadonly()
		{
			return this._Insert(this.IL.Create(OpCodes.Readonly));
		}

		// Token: 0x06002940 RID: 10560 RVA: 0x0008AD4A File Offset: 0x00088F4A
		public ILCursor EmitRefanytype()
		{
			return this._Insert(this.IL.Create(OpCodes.Refanytype));
		}

		// Token: 0x06002941 RID: 10561 RVA: 0x0008AD62 File Offset: 0x00088F62
		public ILCursor EmitRefanyval(TypeReference operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Refanyval, operand));
		}

		// Token: 0x06002942 RID: 10562 RVA: 0x0008AD7B File Offset: 0x00088F7B
		public ILCursor EmitRefanyval(Type operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Refanyval, this.Context.Import(operand)));
		}

		// Token: 0x06002943 RID: 10563 RVA: 0x0008AD9F File Offset: 0x00088F9F
		public ILCursor EmitRem()
		{
			return this._Insert(this.IL.Create(OpCodes.Rem));
		}

		// Token: 0x06002944 RID: 10564 RVA: 0x0008ADB7 File Offset: 0x00088FB7
		public ILCursor EmitRemUn()
		{
			return this._Insert(this.IL.Create(OpCodes.Rem_Un));
		}

		// Token: 0x06002945 RID: 10565 RVA: 0x0008ADCF File Offset: 0x00088FCF
		public ILCursor EmitRet()
		{
			return this._Insert(this.IL.Create(OpCodes.Ret));
		}

		// Token: 0x06002946 RID: 10566 RVA: 0x0008ADE7 File Offset: 0x00088FE7
		public ILCursor EmitRethrow()
		{
			return this._Insert(this.IL.Create(OpCodes.Rethrow));
		}

		// Token: 0x06002947 RID: 10567 RVA: 0x0008ADFF File Offset: 0x00088FFF
		public ILCursor EmitShl()
		{
			return this._Insert(this.IL.Create(OpCodes.Shl));
		}

		// Token: 0x06002948 RID: 10568 RVA: 0x0008AE17 File Offset: 0x00089017
		public ILCursor EmitShr()
		{
			return this._Insert(this.IL.Create(OpCodes.Shr));
		}

		// Token: 0x06002949 RID: 10569 RVA: 0x0008AE2F File Offset: 0x0008902F
		public ILCursor EmitShrUn()
		{
			return this._Insert(this.IL.Create(OpCodes.Shr_Un));
		}

		// Token: 0x0600294A RID: 10570 RVA: 0x0008AE47 File Offset: 0x00089047
		public ILCursor EmitSizeof(TypeReference operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Sizeof, operand));
		}

		// Token: 0x0600294B RID: 10571 RVA: 0x0008AE60 File Offset: 0x00089060
		public ILCursor EmitSizeof(Type operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Sizeof, this.Context.Import(operand)));
		}

		// Token: 0x0600294C RID: 10572 RVA: 0x0008AE84 File Offset: 0x00089084
		public ILCursor EmitStarg(int operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Starg, operand));
		}

		// Token: 0x0600294D RID: 10573 RVA: 0x0008AE84 File Offset: 0x00089084
		public ILCursor EmitStarg(uint operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Starg, (int)operand));
		}

		// Token: 0x0600294E RID: 10574 RVA: 0x0008AE9D File Offset: 0x0008909D
		public ILCursor EmitStarg(ParameterReference operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Starg, operand));
		}

		// Token: 0x0600294F RID: 10575 RVA: 0x0008AEB6 File Offset: 0x000890B6
		public ILCursor EmitStelemAny(TypeReference operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Stelem_Any, operand));
		}

		// Token: 0x06002950 RID: 10576 RVA: 0x0008AECF File Offset: 0x000890CF
		public ILCursor EmitStelemAny(Type operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Stelem_Any, this.Context.Import(operand)));
		}

		// Token: 0x06002951 RID: 10577 RVA: 0x0008AEF3 File Offset: 0x000890F3
		public ILCursor EmitStelemI()
		{
			return this._Insert(this.IL.Create(OpCodes.Stelem_I));
		}

		// Token: 0x06002952 RID: 10578 RVA: 0x0008AF0B File Offset: 0x0008910B
		public ILCursor EmitStelemI1()
		{
			return this._Insert(this.IL.Create(OpCodes.Stelem_I1));
		}

		// Token: 0x06002953 RID: 10579 RVA: 0x0008AF23 File Offset: 0x00089123
		public ILCursor EmitStelemI2()
		{
			return this._Insert(this.IL.Create(OpCodes.Stelem_I2));
		}

		// Token: 0x06002954 RID: 10580 RVA: 0x0008AF3B File Offset: 0x0008913B
		public ILCursor EmitStelemI4()
		{
			return this._Insert(this.IL.Create(OpCodes.Stelem_I4));
		}

		// Token: 0x06002955 RID: 10581 RVA: 0x0008AF53 File Offset: 0x00089153
		public ILCursor EmitStelemI8()
		{
			return this._Insert(this.IL.Create(OpCodes.Stelem_I8));
		}

		// Token: 0x06002956 RID: 10582 RVA: 0x0008AF6B File Offset: 0x0008916B
		public ILCursor EmitStelemR4()
		{
			return this._Insert(this.IL.Create(OpCodes.Stelem_R4));
		}

		// Token: 0x06002957 RID: 10583 RVA: 0x0008AF83 File Offset: 0x00089183
		public ILCursor EmitStelemR8()
		{
			return this._Insert(this.IL.Create(OpCodes.Stelem_R8));
		}

		// Token: 0x06002958 RID: 10584 RVA: 0x0008AF9B File Offset: 0x0008919B
		public ILCursor EmitStelemRef()
		{
			return this._Insert(this.IL.Create(OpCodes.Stelem_Ref));
		}

		// Token: 0x06002959 RID: 10585 RVA: 0x0008AFB3 File Offset: 0x000891B3
		public ILCursor EmitStfld(FieldReference operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Stfld, operand));
		}

		// Token: 0x0600295A RID: 10586 RVA: 0x0008AFCC File Offset: 0x000891CC
		public ILCursor EmitStfld(FieldInfo operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Stfld, this.Context.Import(operand)));
		}

		// Token: 0x0600295B RID: 10587 RVA: 0x0008AFF0 File Offset: 0x000891F0
		public ILCursor EmitStindI()
		{
			return this._Insert(this.IL.Create(OpCodes.Stind_I));
		}

		// Token: 0x0600295C RID: 10588 RVA: 0x0008B008 File Offset: 0x00089208
		public ILCursor EmitStindI1()
		{
			return this._Insert(this.IL.Create(OpCodes.Stind_I1));
		}

		// Token: 0x0600295D RID: 10589 RVA: 0x0008B020 File Offset: 0x00089220
		public ILCursor EmitStindI2()
		{
			return this._Insert(this.IL.Create(OpCodes.Stind_I2));
		}

		// Token: 0x0600295E RID: 10590 RVA: 0x0008B038 File Offset: 0x00089238
		public ILCursor EmitStindI4()
		{
			return this._Insert(this.IL.Create(OpCodes.Stind_I4));
		}

		// Token: 0x0600295F RID: 10591 RVA: 0x0008B050 File Offset: 0x00089250
		public ILCursor EmitStindI8()
		{
			return this._Insert(this.IL.Create(OpCodes.Stind_I8));
		}

		// Token: 0x06002960 RID: 10592 RVA: 0x0008B068 File Offset: 0x00089268
		public ILCursor EmitStindR4()
		{
			return this._Insert(this.IL.Create(OpCodes.Stind_R4));
		}

		// Token: 0x06002961 RID: 10593 RVA: 0x0008B080 File Offset: 0x00089280
		public ILCursor EmitStindR8()
		{
			return this._Insert(this.IL.Create(OpCodes.Stind_R8));
		}

		// Token: 0x06002962 RID: 10594 RVA: 0x0008B098 File Offset: 0x00089298
		public ILCursor EmitStindRef()
		{
			return this._Insert(this.IL.Create(OpCodes.Stind_Ref));
		}

		// Token: 0x06002963 RID: 10595 RVA: 0x0008B0B0 File Offset: 0x000892B0
		public ILCursor EmitStloc0()
		{
			return this._Insert(this.IL.Create(OpCodes.Stloc_0));
		}

		// Token: 0x06002964 RID: 10596 RVA: 0x0008B0C8 File Offset: 0x000892C8
		public ILCursor EmitStloc1()
		{
			return this._Insert(this.IL.Create(OpCodes.Stloc_1));
		}

		// Token: 0x06002965 RID: 10597 RVA: 0x0008B0E0 File Offset: 0x000892E0
		public ILCursor EmitStloc2()
		{
			return this._Insert(this.IL.Create(OpCodes.Stloc_2));
		}

		// Token: 0x06002966 RID: 10598 RVA: 0x0008B0F8 File Offset: 0x000892F8
		public ILCursor EmitStloc3()
		{
			return this._Insert(this.IL.Create(OpCodes.Stloc_3));
		}

		// Token: 0x06002967 RID: 10599 RVA: 0x0008B110 File Offset: 0x00089310
		public ILCursor EmitStloc(int operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Stloc, operand));
		}

		// Token: 0x06002968 RID: 10600 RVA: 0x0008B110 File Offset: 0x00089310
		public ILCursor EmitStloc(uint operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Stloc, (int)operand));
		}

		// Token: 0x06002969 RID: 10601 RVA: 0x0008B129 File Offset: 0x00089329
		public ILCursor EmitStloc(VariableReference operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Stloc, operand));
		}

		// Token: 0x0600296A RID: 10602 RVA: 0x0008B142 File Offset: 0x00089342
		public ILCursor EmitStobj(TypeReference operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Stobj, operand));
		}

		// Token: 0x0600296B RID: 10603 RVA: 0x0008B15B File Offset: 0x0008935B
		public ILCursor EmitStobj(Type operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Stobj, this.Context.Import(operand)));
		}

		// Token: 0x0600296C RID: 10604 RVA: 0x0008B17F File Offset: 0x0008937F
		public ILCursor EmitStsfld(FieldReference operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Stsfld, operand));
		}

		// Token: 0x0600296D RID: 10605 RVA: 0x0008B198 File Offset: 0x00089398
		public ILCursor EmitStsfld(FieldInfo operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Stsfld, this.Context.Import(operand)));
		}

		// Token: 0x0600296E RID: 10606 RVA: 0x0008B1BC File Offset: 0x000893BC
		public ILCursor EmitSub()
		{
			return this._Insert(this.IL.Create(OpCodes.Sub));
		}

		// Token: 0x0600296F RID: 10607 RVA: 0x0008B1D4 File Offset: 0x000893D4
		public ILCursor EmitSubOvf()
		{
			return this._Insert(this.IL.Create(OpCodes.Sub_Ovf));
		}

		// Token: 0x06002970 RID: 10608 RVA: 0x0008B1EC File Offset: 0x000893EC
		public ILCursor EmitSubOvfUn()
		{
			return this._Insert(this.IL.Create(OpCodes.Sub_Ovf_Un));
		}

		// Token: 0x06002971 RID: 10609 RVA: 0x0008B204 File Offset: 0x00089404
		public ILCursor EmitSwitch(ILLabel[] operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Switch, operand));
		}

		// Token: 0x06002972 RID: 10610 RVA: 0x0008B21D File Offset: 0x0008941D
		public ILCursor EmitSwitch(Instruction[] operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Switch, operand.Select<Instruction, ILLabel>(new Func<Instruction, ILLabel>(this.MarkLabel)).ToArray<ILLabel>()));
		}

		// Token: 0x06002973 RID: 10611 RVA: 0x0008B24C File Offset: 0x0008944C
		public ILCursor EmitTail()
		{
			return this._Insert(this.IL.Create(OpCodes.Tail));
		}

		// Token: 0x06002974 RID: 10612 RVA: 0x0008B264 File Offset: 0x00089464
		public ILCursor EmitThrow()
		{
			return this._Insert(this.IL.Create(OpCodes.Throw));
		}

		// Token: 0x06002975 RID: 10613 RVA: 0x0008B27C File Offset: 0x0008947C
		public ILCursor EmitUnaligned(byte operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Unaligned, operand));
		}

		// Token: 0x06002976 RID: 10614 RVA: 0x0008B295 File Offset: 0x00089495
		public ILCursor EmitUnbox(TypeReference operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Unbox, operand));
		}

		// Token: 0x06002977 RID: 10615 RVA: 0x0008B2AE File Offset: 0x000894AE
		public ILCursor EmitUnbox(Type operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Unbox, this.Context.Import(operand)));
		}

		// Token: 0x06002978 RID: 10616 RVA: 0x0008B2D2 File Offset: 0x000894D2
		public ILCursor EmitUnboxAny(TypeReference operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Unbox_Any, operand));
		}

		// Token: 0x06002979 RID: 10617 RVA: 0x0008B2EB File Offset: 0x000894EB
		public ILCursor EmitUnboxAny(Type operand)
		{
			return this._Insert(this.IL.Create(OpCodes.Unbox_Any, this.Context.Import(operand)));
		}

		// Token: 0x0600297A RID: 10618 RVA: 0x0008B30F File Offset: 0x0008950F
		public ILCursor EmitVolatile()
		{
			return this._Insert(this.IL.Create(OpCodes.Volatile));
		}

		// Token: 0x0600297B RID: 10619 RVA: 0x0008B327 File Offset: 0x00089527
		public ILCursor EmitXor()
		{
			return this._Insert(this.IL.Create(OpCodes.Xor));
		}

		// Token: 0x04003976 RID: 14710
		[Nullable(2)]
		private Instruction _next;

		// Token: 0x04003977 RID: 14711
		[Nullable(new byte[] { 2, 1 })]
		private ILLabel[] _afterLabels;

		// Token: 0x04003978 RID: 14712
		private bool _afterHandlerStarts;

		// Token: 0x04003979 RID: 14713
		private bool _afterHandlerEnds;

		// Token: 0x0400397A RID: 14714
		private SearchTarget _searchTarget;
	}
}
