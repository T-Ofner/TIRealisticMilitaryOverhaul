using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;

namespace HarmonyLib
{
	// Token: 0x0200019E RID: 414
	public class CodeMatcher
	{
		// Token: 0x170001DE RID: 478
		// (get) Token: 0x06000694 RID: 1684 RVA: 0x0001548C File Offset: 0x0001368C
		// (set) Token: 0x06000695 RID: 1685 RVA: 0x00015494 File Offset: 0x00013694
		public int Pos { get; private set; } = -1;

		// Token: 0x06000696 RID: 1686 RVA: 0x0001549D File Offset: 0x0001369D
		private void FixStart()
		{
			this.Pos = Math.Max(0, this.Pos);
		}

		// Token: 0x06000697 RID: 1687 RVA: 0x000154B1 File Offset: 0x000136B1
		private void SetOutOfBounds(int direction)
		{
			this.Pos = ((direction > 0) ? this.Length : (-1));
		}

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x06000698 RID: 1688 RVA: 0x000154C6 File Offset: 0x000136C6
		public int Length
		{
			get
			{
				return this.codes.Count;
			}
		}

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x06000699 RID: 1689 RVA: 0x000154D3 File Offset: 0x000136D3
		public bool IsValid
		{
			get
			{
				return this.Pos >= 0 && this.Pos < this.Length;
			}
		}

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x0600069A RID: 1690 RVA: 0x000154EE File Offset: 0x000136EE
		public bool IsInvalid
		{
			get
			{
				return this.Pos < 0 || this.Pos >= this.Length;
			}
		}

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x0600069B RID: 1691 RVA: 0x0001550C File Offset: 0x0001370C
		public int Remaining
		{
			get
			{
				return this.Length - Math.Max(0, this.Pos);
			}
		}

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x0600069C RID: 1692 RVA: 0x00015521 File Offset: 0x00013721
		public ref OpCode Opcode
		{
			get
			{
				return ref this.codes[this.Pos].opcode;
			}
		}

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x0600069D RID: 1693 RVA: 0x00015539 File Offset: 0x00013739
		public ref object Operand
		{
			get
			{
				return ref this.codes[this.Pos].operand;
			}
		}

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x0600069E RID: 1694 RVA: 0x00015551 File Offset: 0x00013751
		public ref List<Label> Labels
		{
			get
			{
				return ref this.codes[this.Pos].labels;
			}
		}

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x0600069F RID: 1695 RVA: 0x00015569 File Offset: 0x00013769
		public ref List<ExceptionBlock> Blocks
		{
			get
			{
				return ref this.codes[this.Pos].blocks;
			}
		}

		// Token: 0x060006A0 RID: 1696 RVA: 0x00015581 File Offset: 0x00013781
		public CodeMatcher()
		{
		}

		// Token: 0x060006A1 RID: 1697 RVA: 0x000155A8 File Offset: 0x000137A8
		public CodeMatcher(IEnumerable<CodeInstruction> instructions, ILGenerator generator = null)
		{
			this.generator = generator;
			this.codes = instructions.Select<CodeInstruction, CodeInstruction>((CodeInstruction c) => new CodeInstruction(c)).ToList<CodeInstruction>();
		}

		// Token: 0x060006A2 RID: 1698 RVA: 0x00015610 File Offset: 0x00013810
		public CodeMatcher Clone()
		{
			return new CodeMatcher(this.codes, this.generator)
			{
				Pos = this.Pos,
				lastMatches = this.lastMatches,
				lastError = this.lastError,
				lastMatchCall = this.lastMatchCall
			};
		}

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x060006A3 RID: 1699 RVA: 0x0001565E File Offset: 0x0001385E
		public CodeInstruction Instruction
		{
			get
			{
				return this.codes[this.Pos];
			}
		}

		// Token: 0x060006A4 RID: 1700 RVA: 0x00015671 File Offset: 0x00013871
		public CodeInstruction InstructionAt(int offset)
		{
			return this.codes[this.Pos + offset];
		}

		// Token: 0x060006A5 RID: 1701 RVA: 0x00015686 File Offset: 0x00013886
		public List<CodeInstruction> Instructions()
		{
			return this.codes;
		}

		// Token: 0x060006A6 RID: 1702 RVA: 0x0001568E File Offset: 0x0001388E
		public IEnumerable<CodeInstruction> InstructionEnumeration()
		{
			return this.codes.AsEnumerable<CodeInstruction>();
		}

		// Token: 0x060006A7 RID: 1703 RVA: 0x0001569C File Offset: 0x0001389C
		public List<CodeInstruction> Instructions(int count)
		{
			if (this.Pos < 0 || this.Pos + count > this.Length)
			{
				throw new InvalidOperationException("Cannot retrieve instructions: range is out-of-bounds.");
			}
			return (from c in this.codes.GetRange(this.Pos, count)
				select new CodeInstruction(c)).ToList<CodeInstruction>();
		}

		// Token: 0x060006A8 RID: 1704 RVA: 0x00015708 File Offset: 0x00013908
		public List<CodeInstruction> InstructionsInRange(int start, int end)
		{
			List<CodeInstruction> range = this.codes;
			if (start > end)
			{
				int num = start;
				start = end;
				end = num;
			}
			if (start < 0 || end >= this.Length)
			{
				throw new InvalidOperationException("Cannot retrieve instructions: range is out-of-bounds.");
			}
			range = range.GetRange(start, end - start + 1);
			return range.Select<CodeInstruction, CodeInstruction>((CodeInstruction c) => new CodeInstruction(c)).ToList<CodeInstruction>();
		}

		// Token: 0x060006A9 RID: 1705 RVA: 0x00015775 File Offset: 0x00013975
		public List<CodeInstruction> InstructionsWithOffsets(int startOffset, int endOffset)
		{
			return this.InstructionsInRange(this.Pos + startOffset, this.Pos + endOffset);
		}

		// Token: 0x060006AA RID: 1706 RVA: 0x0001578D File Offset: 0x0001398D
		public List<Label> DistinctLabels(IEnumerable<CodeInstruction> instructions)
		{
			return instructions.SelectMany<CodeInstruction, Label>((CodeInstruction instruction) => instruction.labels).Distinct<Label>().ToList<Label>();
		}

		// Token: 0x060006AB RID: 1707 RVA: 0x000157C0 File Offset: 0x000139C0
		public bool ReportFailure(MethodBase method, Action<string> logger)
		{
			if (this.IsValid)
			{
				return false;
			}
			string text = this.lastError ?? "Unexpected code";
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(4, 2);
			defaultInterpolatedStringHandler.AppendFormatted(text);
			defaultInterpolatedStringHandler.AppendLiteral(" in ");
			defaultInterpolatedStringHandler.AppendFormatted<MethodBase>(method);
			logger(defaultInterpolatedStringHandler.ToStringAndClear());
			return true;
		}

		// Token: 0x060006AC RID: 1708 RVA: 0x0001581A File Offset: 0x00013A1A
		public CodeMatcher ThrowIfInvalid(string explanation)
		{
			if (explanation == null)
			{
				throw new ArgumentNullException("explanation");
			}
			if (this.IsInvalid)
			{
				throw new InvalidOperationException(explanation + " - Current state is invalid");
			}
			return this;
		}

		// Token: 0x060006AD RID: 1709 RVA: 0x00015844 File Offset: 0x00013A44
		public CodeMatcher ThrowIfNotMatch(string explanation, params CodeMatch[] matches)
		{
			this.ThrowIfInvalid(explanation);
			if (!this.MatchSequence(this.Pos, matches))
			{
				throw new InvalidOperationException(explanation + " - Match failed");
			}
			return this;
		}

		// Token: 0x060006AE RID: 1710 RVA: 0x00015870 File Offset: 0x00013A70
		private void ThrowIfNotMatch(string explanation, int direction, CodeMatch[] matches)
		{
			this.ThrowIfInvalid(explanation);
			int pos = this.Pos;
			try
			{
				if (this.Match(matches, direction, false, false).IsInvalid)
				{
					throw new InvalidOperationException(explanation + " - Match failed");
				}
			}
			finally
			{
				this.Pos = pos;
			}
		}

		// Token: 0x060006AF RID: 1711 RVA: 0x000158C8 File Offset: 0x00013AC8
		public CodeMatcher ThrowIfNotMatchForward(string explanation, params CodeMatch[] matches)
		{
			this.ThrowIfNotMatch(explanation, 1, matches);
			return this;
		}

		// Token: 0x060006B0 RID: 1712 RVA: 0x000158D4 File Offset: 0x00013AD4
		public CodeMatcher ThrowIfNotMatchBack(string explanation, params CodeMatch[] matches)
		{
			this.ThrowIfNotMatch(explanation, -1, matches);
			return this;
		}

		// Token: 0x060006B1 RID: 1713 RVA: 0x000158E0 File Offset: 0x00013AE0
		public CodeMatcher ThrowIfFalse(string explanation, Func<CodeMatcher, bool> stateCheckFunc)
		{
			if (stateCheckFunc == null)
			{
				throw new ArgumentNullException("stateCheckFunc");
			}
			this.ThrowIfInvalid(explanation);
			if (!stateCheckFunc(this))
			{
				throw new InvalidOperationException(explanation + " - Check function returned false");
			}
			return this;
		}

		// Token: 0x060006B2 RID: 1714 RVA: 0x00015913 File Offset: 0x00013B13
		public CodeMatcher SetInstruction(CodeInstruction instruction)
		{
			if (this.IsInvalid)
			{
				throw new InvalidOperationException("Cannot set instruction/opcode at invalid position.");
			}
			this.codes[this.Pos] = instruction;
			return this;
		}

		// Token: 0x060006B3 RID: 1715 RVA: 0x0001593C File Offset: 0x00013B3C
		public CodeMatcher SetInstructionAndAdvance(CodeInstruction instruction)
		{
			this.SetInstruction(instruction);
			int pos = this.Pos;
			this.Pos = pos + 1;
			return this;
		}

		// Token: 0x060006B4 RID: 1716 RVA: 0x00015962 File Offset: 0x00013B62
		public unsafe CodeMatcher Set(OpCode opcode, object operand)
		{
			if (this.IsInvalid)
			{
				throw new InvalidOperationException("Cannot set values at invalid position.");
			}
			*this.Opcode = opcode;
			*this.Operand = operand;
			return this;
		}

		// Token: 0x060006B5 RID: 1717 RVA: 0x0001598C File Offset: 0x00013B8C
		public CodeMatcher SetAndAdvance(OpCode opcode, object operand)
		{
			this.Set(opcode, operand);
			int pos = this.Pos;
			this.Pos = pos + 1;
			return this;
		}

		// Token: 0x060006B6 RID: 1718 RVA: 0x000159B4 File Offset: 0x00013BB4
		public unsafe CodeMatcher SetOpcodeAndAdvance(OpCode opcode)
		{
			if (this.IsInvalid)
			{
				throw new InvalidOperationException("Cannot set values at invalid position.");
			}
			*this.Opcode = opcode;
			int pos = this.Pos;
			this.Pos = pos + 1;
			return this;
		}

		// Token: 0x060006B7 RID: 1719 RVA: 0x000159F4 File Offset: 0x00013BF4
		public unsafe CodeMatcher SetOperandAndAdvance(object operand)
		{
			if (this.IsInvalid)
			{
				throw new InvalidOperationException("Cannot set values at invalid position.");
			}
			*this.Operand = operand;
			int pos = this.Pos;
			this.Pos = pos + 1;
			return this;
		}

		// Token: 0x060006B8 RID: 1720 RVA: 0x00015A2D File Offset: 0x00013C2D
		public CodeMatcher DeclareLocal(Type variableType, out LocalBuilder localVariable)
		{
			if (this.generator == null)
			{
				throw new InvalidOperationException("Generator must be provided to use this method");
			}
			localVariable = this.generator.DeclareLocal(variableType);
			return this;
		}

		// Token: 0x060006B9 RID: 1721 RVA: 0x00015A51 File Offset: 0x00013C51
		public CodeMatcher DefineLabel(out Label label)
		{
			if (this.generator == null)
			{
				throw new InvalidOperationException("Generator must be provided to use this method");
			}
			label = this.generator.DefineLabel();
			return this;
		}

		// Token: 0x060006BA RID: 1722 RVA: 0x00015A78 File Offset: 0x00013C78
		public unsafe CodeMatcher CreateLabel(out Label label)
		{
			if (this.generator == null)
			{
				throw new InvalidOperationException("Generator must be provided to use this method");
			}
			label = this.generator.DefineLabel();
			this.Labels->Add(label);
			return this;
		}

		// Token: 0x060006BB RID: 1723 RVA: 0x00015AB4 File Offset: 0x00013CB4
		public CodeMatcher CreateLabelAt(int position, out Label label)
		{
			if (this.generator == null)
			{
				throw new InvalidOperationException("Generator must be provided to use this method");
			}
			label = this.generator.DefineLabel();
			this.AddLabelsAt(position, new Label[] { label });
			return this;
		}

		// Token: 0x060006BC RID: 1724 RVA: 0x00015B04 File Offset: 0x00013D04
		public CodeMatcher CreateLabelWithOffsets(int offset, out Label label)
		{
			if (this.generator == null)
			{
				throw new InvalidOperationException("Generator must be provided to use this method");
			}
			label = this.generator.DefineLabel();
			return this.AddLabelsAt(this.Pos + offset, new Label[] { label });
		}

		// Token: 0x060006BD RID: 1725 RVA: 0x00015B56 File Offset: 0x00013D56
		public unsafe CodeMatcher AddLabels(IEnumerable<Label> labels)
		{
			this.Labels->AddRange(labels);
			return this;
		}

		// Token: 0x060006BE RID: 1726 RVA: 0x00015B66 File Offset: 0x00013D66
		public CodeMatcher AddLabelsAt(int position, IEnumerable<Label> labels)
		{
			if (position < 0 || position >= this.Length)
			{
				throw new InvalidOperationException("Cannot add labels at invalid position.");
			}
			this.codes[position].labels.AddRange(labels);
			return this;
		}

		// Token: 0x060006BF RID: 1727 RVA: 0x00015B98 File Offset: 0x00013D98
		public CodeMatcher SetJumpTo(OpCode opcode, int destination, out Label label)
		{
			this.CreateLabelAt(destination, out label);
			return this.Set(opcode, label);
		}

		// Token: 0x060006C0 RID: 1728 RVA: 0x00015BB5 File Offset: 0x00013DB5
		public CodeMatcher Insert(params CodeInstruction[] instructions)
		{
			if (this.IsInvalid)
			{
				throw new InvalidOperationException("Cannot insert instructions at invalid position.");
			}
			this.codes.InsertRange(this.Pos, instructions);
			return this;
		}

		// Token: 0x060006C1 RID: 1729 RVA: 0x00015BB5 File Offset: 0x00013DB5
		public CodeMatcher Insert(IEnumerable<CodeInstruction> instructions)
		{
			if (this.IsInvalid)
			{
				throw new InvalidOperationException("Cannot insert instructions at invalid position.");
			}
			this.codes.InsertRange(this.Pos, instructions);
			return this;
		}

		// Token: 0x060006C2 RID: 1730 RVA: 0x00015BE0 File Offset: 0x00013DE0
		public CodeMatcher InsertBranch(OpCode opcode, int destination)
		{
			if (this.IsInvalid)
			{
				throw new InvalidOperationException("Cannot insert instructions at invalid position.");
			}
			Label label;
			this.CreateLabelAt(destination, out label);
			this.codes.Insert(this.Pos, new CodeInstruction(opcode, label));
			return this;
		}

		// Token: 0x060006C3 RID: 1731 RVA: 0x00015C28 File Offset: 0x00013E28
		public CodeMatcher InsertAndAdvance(params CodeInstruction[] instructions)
		{
			foreach (CodeInstruction codeInstruction in instructions)
			{
				this.Insert(new CodeInstruction[] { codeInstruction });
				int pos = this.Pos;
				this.Pos = pos + 1;
			}
			return this;
		}

		// Token: 0x060006C4 RID: 1732 RVA: 0x00015C6C File Offset: 0x00013E6C
		public CodeMatcher InsertAndAdvance(IEnumerable<CodeInstruction> instructions)
		{
			foreach (CodeInstruction codeInstruction in instructions)
			{
				this.InsertAndAdvance(new CodeInstruction[] { codeInstruction });
			}
			return this;
		}

		// Token: 0x060006C5 RID: 1733 RVA: 0x00015CC0 File Offset: 0x00013EC0
		public CodeMatcher InsertBranchAndAdvance(OpCode opcode, int destination)
		{
			this.InsertBranch(opcode, destination);
			int pos = this.Pos;
			this.Pos = pos + 1;
			return this;
		}

		// Token: 0x060006C6 RID: 1734 RVA: 0x00015CE7 File Offset: 0x00013EE7
		public CodeMatcher InsertAfter(params CodeInstruction[] instructions)
		{
			if (this.IsInvalid)
			{
				throw new InvalidOperationException("Cannot insert instructions at invalid position.");
			}
			this.codes.InsertRange(this.Pos + 1, instructions);
			return this;
		}

		// Token: 0x060006C7 RID: 1735 RVA: 0x00015CE7 File Offset: 0x00013EE7
		public CodeMatcher InsertAfter(IEnumerable<CodeInstruction> instructions)
		{
			if (this.IsInvalid)
			{
				throw new InvalidOperationException("Cannot insert instructions at invalid position.");
			}
			this.codes.InsertRange(this.Pos + 1, instructions);
			return this;
		}

		// Token: 0x060006C8 RID: 1736 RVA: 0x00015D14 File Offset: 0x00013F14
		public CodeMatcher InsertBranchAfter(OpCode opcode, int destination)
		{
			if (this.IsInvalid)
			{
				throw new InvalidOperationException("Cannot insert instructions at invalid position.");
			}
			Label label;
			this.CreateLabelAt(destination, out label);
			this.codes.Insert(this.Pos + 1, new CodeInstruction(opcode, label));
			return this;
		}

		// Token: 0x060006C9 RID: 1737 RVA: 0x00015D5E File Offset: 0x00013F5E
		public CodeMatcher InsertAfterAndAdvance(params CodeInstruction[] instructions)
		{
			this.InsertAfter(instructions);
			this.Pos += instructions.Length;
			return this;
		}

		// Token: 0x060006CA RID: 1738 RVA: 0x00015D7C File Offset: 0x00013F7C
		public CodeMatcher InsertAfterAndAdvance(IEnumerable<CodeInstruction> instructions)
		{
			List<CodeInstruction> list = instructions.ToList<CodeInstruction>();
			this.InsertAfter(list);
			this.Pos += list.Count;
			return this;
		}

		// Token: 0x060006CB RID: 1739 RVA: 0x00015DAC File Offset: 0x00013FAC
		public CodeMatcher InsertBranchAfterAndAdvance(OpCode opcode, int destination)
		{
			this.InsertBranchAfter(opcode, destination);
			int pos = this.Pos;
			this.Pos = pos + 1;
			return this;
		}

		// Token: 0x060006CC RID: 1740 RVA: 0x00015DD3 File Offset: 0x00013FD3
		public CodeMatcher RemoveInstruction()
		{
			if (this.IsInvalid)
			{
				throw new InvalidOperationException("Cannot remove instructions from an invalid position.");
			}
			this.codes.RemoveAt(this.Pos);
			return this;
		}

		// Token: 0x060006CD RID: 1741 RVA: 0x00015DFA File Offset: 0x00013FFA
		public CodeMatcher RemoveInstructions(int count)
		{
			if (this.IsInvalid || this.Pos + count > this.Length)
			{
				throw new InvalidOperationException("Cannot remove instructions from an invalid or out-of-range position.");
			}
			this.codes.RemoveRange(this.Pos, count);
			return this;
		}

		// Token: 0x060006CE RID: 1742 RVA: 0x00015E32 File Offset: 0x00014032
		public CodeMatcher RemoveInstructionsInRange(int start, int end)
		{
			if (start > end)
			{
				int num = start;
				start = end;
				end = num;
			}
			this.codes.RemoveRange(start, end - start + 1);
			return this;
		}

		// Token: 0x060006CF RID: 1743 RVA: 0x00015E50 File Offset: 0x00014050
		public CodeMatcher RemoveInstructionsWithOffsets(int startOffset, int endOffset)
		{
			return this.RemoveInstructionsInRange(this.Pos + startOffset, this.Pos + endOffset);
		}

		// Token: 0x060006D0 RID: 1744 RVA: 0x00015E68 File Offset: 0x00014068
		public CodeMatcher Advance(int offset)
		{
			this.Pos += offset;
			if (!this.IsValid)
			{
				this.SetOutOfBounds(offset);
			}
			return this;
		}

		// Token: 0x060006D1 RID: 1745 RVA: 0x00015E88 File Offset: 0x00014088
		public CodeMatcher Start()
		{
			this.Pos = 0;
			return this;
		}

		// Token: 0x060006D2 RID: 1746 RVA: 0x00015E92 File Offset: 0x00014092
		public CodeMatcher End()
		{
			this.Pos = this.Length - 1;
			return this;
		}

		// Token: 0x060006D3 RID: 1747 RVA: 0x00015EA3 File Offset: 0x000140A3
		public CodeMatcher SearchForward(Func<CodeInstruction, bool> predicate)
		{
			return this.Search(predicate, 1);
		}

		// Token: 0x060006D4 RID: 1748 RVA: 0x00015EAD File Offset: 0x000140AD
		public CodeMatcher SearchBackwards(Func<CodeInstruction, bool> predicate)
		{
			return this.Search(predicate, -1);
		}

		// Token: 0x060006D5 RID: 1749 RVA: 0x00015EB8 File Offset: 0x000140B8
		private CodeMatcher Search(Func<CodeInstruction, bool> predicate, int direction)
		{
			this.FixStart();
			while (this.IsValid && !predicate(this.Instruction))
			{
				this.Pos += direction;
			}
			string text;
			if (!this.IsInvalid)
			{
				text = null;
			}
			else
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(12, 1);
				defaultInterpolatedStringHandler.AppendLiteral("Cannot find ");
				defaultInterpolatedStringHandler.AppendFormatted<Func<CodeInstruction, bool>>(predicate);
				text = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			this.lastError = text;
			return this;
		}

		// Token: 0x060006D6 RID: 1750 RVA: 0x00015F28 File Offset: 0x00014128
		public CodeMatcher MatchStartForward(params CodeMatch[] matches)
		{
			return this.Match(matches, 1, false, false);
		}

		// Token: 0x060006D7 RID: 1751 RVA: 0x00015F34 File Offset: 0x00014134
		public CodeMatcher PrepareMatchStartForward(params CodeMatch[] matches)
		{
			return this.Match(matches, 1, false, true);
		}

		// Token: 0x060006D8 RID: 1752 RVA: 0x00015F40 File Offset: 0x00014140
		public CodeMatcher MatchEndForward(params CodeMatch[] matches)
		{
			return this.Match(matches, 1, true, false);
		}

		// Token: 0x060006D9 RID: 1753 RVA: 0x00015F4C File Offset: 0x0001414C
		public CodeMatcher PrepareMatchEndForward(params CodeMatch[] matches)
		{
			return this.Match(matches, 1, true, true);
		}

		// Token: 0x060006DA RID: 1754 RVA: 0x00015F58 File Offset: 0x00014158
		public CodeMatcher MatchStartBackwards(params CodeMatch[] matches)
		{
			return this.Match(matches, -1, false, false);
		}

		// Token: 0x060006DB RID: 1755 RVA: 0x00015F64 File Offset: 0x00014164
		public CodeMatcher PrepareMatchStartBackwards(params CodeMatch[] matches)
		{
			return this.Match(matches, -1, false, true);
		}

		// Token: 0x060006DC RID: 1756 RVA: 0x00015F70 File Offset: 0x00014170
		public CodeMatcher MatchEndBackwards(params CodeMatch[] matches)
		{
			return this.Match(matches, -1, true, false);
		}

		// Token: 0x060006DD RID: 1757 RVA: 0x00015F7C File Offset: 0x0001417C
		public CodeMatcher PrepareMatchEndBackwards(params CodeMatch[] matches)
		{
			return this.Match(matches, -1, true, true);
		}

		// Token: 0x060006DE RID: 1758 RVA: 0x00015F88 File Offset: 0x00014188
		private CodeMatcher Match(CodeMatch[] matches, int direction, bool useEnd, bool prepareOnly)
		{
			this.lastMatchCall = delegate
			{
				while (this.IsValid)
				{
					if (this.MatchSequence(this.Pos, matches))
					{
						if (useEnd)
						{
							this.Pos += matches.Length - 1;
							break;
						}
						break;
					}
					else
					{
						this.Pos += direction;
					}
				}
				this.lastError = (this.IsInvalid ? ("Cannot find " + matches.Join<CodeMatch>(null, ", ")) : null);
				return this;
			};
			if (prepareOnly)
			{
				return this;
			}
			this.FixStart();
			return this.lastMatchCall();
		}

		// Token: 0x060006DF RID: 1759 RVA: 0x00015FE0 File Offset: 0x000141E0
		public CodeMatcher Repeat(Action<CodeMatcher> matchAction, Action<string> notFoundAction = null)
		{
			int num = 0;
			if (this.lastMatchCall == null)
			{
				throw new InvalidOperationException("No previous Match operation - cannot repeat");
			}
			while (this.IsValid)
			{
				matchAction(this);
				this.lastMatchCall();
				num++;
			}
			this.lastMatchCall = null;
			if (num == 0 && notFoundAction != null)
			{
				notFoundAction(this.lastError);
			}
			return this;
		}

		// Token: 0x060006E0 RID: 1760 RVA: 0x0001603B File Offset: 0x0001423B
		public CodeInstruction NamedMatch(string name)
		{
			return this.lastMatches[name];
		}

		// Token: 0x060006E1 RID: 1761 RVA: 0x0001604C File Offset: 0x0001424C
		private bool MatchSequence(int start, CodeMatch[] matches)
		{
			if (start < 0)
			{
				return false;
			}
			this.lastMatches = new Dictionary<string, CodeInstruction>();
			foreach (CodeMatch codeMatch in matches)
			{
				if (start >= this.Length || !codeMatch.Matches(this.codes, this.codes[start]))
				{
					return false;
				}
				if (codeMatch.name != null)
				{
					this.lastMatches.Add(codeMatch.name, this.codes[start]);
				}
				start++;
			}
			return true;
		}

		// Token: 0x04000208 RID: 520
		private readonly ILGenerator generator;

		// Token: 0x04000209 RID: 521
		private readonly List<CodeInstruction> codes = new List<CodeInstruction>();

		// Token: 0x0400020B RID: 523
		private Dictionary<string, CodeInstruction> lastMatches = new Dictionary<string, CodeInstruction>();

		// Token: 0x0400020C RID: 524
		private string lastError;

		// Token: 0x0400020D RID: 525
		private CodeMatcher.MatchDelegate lastMatchCall;

		// Token: 0x0200019F RID: 415
		// (Invoke) Token: 0x060006E3 RID: 1763
		private delegate CodeMatcher MatchDelegate();
	}
}
