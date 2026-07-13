using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.Serialization;
using System.Text.RegularExpressions;

namespace HarmonyLib
{
	// Token: 0x0200006A RID: 106
	[Serializable]
	public class HarmonyException : Exception
	{
		// Token: 0x060001E3 RID: 483 RVA: 0x0000CA1E File Offset: 0x0000AC1E
		internal HarmonyException()
		{
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x0000CA26 File Offset: 0x0000AC26
		internal HarmonyException(string message)
			: base(message)
		{
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x0000CA2F File Offset: 0x0000AC2F
		internal HarmonyException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x0000CA39 File Offset: 0x0000AC39
		protected HarmonyException(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x0000CA46 File Offset: 0x0000AC46
		internal HarmonyException(Exception innerException, Dictionary<int, CodeInstruction> instructions, int errorOffset)
			: base("IL Compile Error", innerException)
		{
			this.instructions = instructions;
			this.errorOffset = errorOffset;
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x0000CA64 File Offset: 0x0000AC64
		internal static Exception Create(Exception ex, Dictionary<int, CodeInstruction> finalInstructions)
		{
			Match match = Regex.Match(ex.Message.TrimEnd(Array.Empty<char>()), "Reason: Invalid IL code in.+: IL_(\\d{4}): (.+)$");
			if (!match.Success)
			{
				return ex;
			}
			int num = int.Parse(match.Groups[1].Value, NumberStyles.HexNumber);
			Regex.Replace(match.Groups[2].Value, " {2,}", " ");
			HarmonyException ex2 = ex as HarmonyException;
			if (ex2 != null)
			{
				ex2.instructions = finalInstructions;
				ex2.errorOffset = num;
				return ex2;
			}
			return new HarmonyException(ex, finalInstructions, num);
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x0000CAF5 File Offset: 0x0000ACF5
		public List<KeyValuePair<int, CodeInstruction>> GetInstructionsWithOffsets()
		{
			return this.instructions.OrderBy<KeyValuePair<int, CodeInstruction>, int>((KeyValuePair<int, CodeInstruction> ins) => ins.Key).ToList<KeyValuePair<int, CodeInstruction>>();
		}

		// Token: 0x060001EA RID: 490 RVA: 0x0000CB28 File Offset: 0x0000AD28
		public List<CodeInstruction> GetInstructions()
		{
			return (from ins in this.instructions
				orderby ins.Key
				select ins.Value).ToList<CodeInstruction>();
		}

		// Token: 0x060001EB RID: 491 RVA: 0x0000CB88 File Offset: 0x0000AD88
		public int GetErrorOffset()
		{
			return this.errorOffset;
		}

		// Token: 0x060001EC RID: 492 RVA: 0x0000CB90 File Offset: 0x0000AD90
		public int GetErrorIndex()
		{
			CodeInstruction codeInstruction;
			if (this.instructions.TryGetValue(this.errorOffset, out codeInstruction))
			{
				return this.GetInstructions().IndexOf(codeInstruction);
			}
			return -1;
		}

		// Token: 0x0400012A RID: 298
		private Dictionary<int, CodeInstruction> instructions;

		// Token: 0x0400012B RID: 299
		private int errorOffset;
	}
}
