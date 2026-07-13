using System;
using System.Collections.Generic;
using System.Threading;
using Mono.Collections.Generic;

namespace Mono.Cecil.Cil
{
	// Token: 0x020002FF RID: 767
	internal sealed class MethodDebugInformation : DebugInformation
	{
		// Token: 0x17000523 RID: 1315
		// (get) Token: 0x0600138B RID: 5003 RVA: 0x0003E1D3 File Offset: 0x0003C3D3
		public MethodDefinition Method
		{
			get
			{
				return this.method;
			}
		}

		// Token: 0x17000524 RID: 1316
		// (get) Token: 0x0600138C RID: 5004 RVA: 0x0003E1DB File Offset: 0x0003C3DB
		public bool HasSequencePoints
		{
			get
			{
				return !this.sequence_points.IsNullOrEmpty<SequencePoint>();
			}
		}

		// Token: 0x17000525 RID: 1317
		// (get) Token: 0x0600138D RID: 5005 RVA: 0x0003E1EB File Offset: 0x0003C3EB
		public Collection<SequencePoint> SequencePoints
		{
			get
			{
				if (this.sequence_points == null)
				{
					Interlocked.CompareExchange<Collection<SequencePoint>>(ref this.sequence_points, new Collection<SequencePoint>(), null);
				}
				return this.sequence_points;
			}
		}

		// Token: 0x17000526 RID: 1318
		// (get) Token: 0x0600138E RID: 5006 RVA: 0x0003E20D File Offset: 0x0003C40D
		// (set) Token: 0x0600138F RID: 5007 RVA: 0x0003E215 File Offset: 0x0003C415
		public ScopeDebugInformation Scope
		{
			get
			{
				return this.scope;
			}
			set
			{
				this.scope = value;
			}
		}

		// Token: 0x17000527 RID: 1319
		// (get) Token: 0x06001390 RID: 5008 RVA: 0x0003E21E File Offset: 0x0003C41E
		// (set) Token: 0x06001391 RID: 5009 RVA: 0x0003E226 File Offset: 0x0003C426
		public MethodDefinition StateMachineKickOffMethod
		{
			get
			{
				return this.kickoff_method;
			}
			set
			{
				this.kickoff_method = value;
			}
		}

		// Token: 0x06001392 RID: 5010 RVA: 0x0003E230 File Offset: 0x0003C430
		internal MethodDebugInformation(MethodDefinition method)
		{
			if (method == null)
			{
				throw new ArgumentNullException("method");
			}
			this.method = method;
			this.token = new MetadataToken(TokenType.MethodDebugInformation, method.MetadataToken.RID);
		}

		// Token: 0x06001393 RID: 5011 RVA: 0x0003E278 File Offset: 0x0003C478
		public SequencePoint GetSequencePoint(Instruction instruction)
		{
			if (!this.HasSequencePoints)
			{
				return null;
			}
			for (int i = 0; i < this.sequence_points.Count; i++)
			{
				if (this.sequence_points[i].Offset == instruction.Offset)
				{
					return this.sequence_points[i];
				}
			}
			return null;
		}

		// Token: 0x06001394 RID: 5012 RVA: 0x0003E2CC File Offset: 0x0003C4CC
		public IDictionary<Instruction, SequencePoint> GetSequencePointMapping()
		{
			Dictionary<Instruction, SequencePoint> dictionary = new Dictionary<Instruction, SequencePoint>();
			if (!this.HasSequencePoints || !this.method.HasBody)
			{
				return dictionary;
			}
			Dictionary<int, SequencePoint> dictionary2 = new Dictionary<int, SequencePoint>(this.sequence_points.Count);
			for (int i = 0; i < this.sequence_points.Count; i++)
			{
				if (!dictionary2.ContainsKey(this.sequence_points[i].Offset))
				{
					dictionary2.Add(this.sequence_points[i].Offset, this.sequence_points[i]);
				}
			}
			Collection<Instruction> instructions = this.method.Body.Instructions;
			for (int j = 0; j < instructions.Count; j++)
			{
				SequencePoint sequencePoint;
				if (dictionary2.TryGetValue(instructions[j].Offset, out sequencePoint))
				{
					dictionary.Add(instructions[j], sequencePoint);
				}
			}
			return dictionary;
		}

		// Token: 0x06001395 RID: 5013 RVA: 0x0003E3A7 File Offset: 0x0003C5A7
		public IEnumerable<ScopeDebugInformation> GetScopes()
		{
			if (this.scope == null)
			{
				return Empty<ScopeDebugInformation>.Array;
			}
			return MethodDebugInformation.GetScopes(new ScopeDebugInformation[] { this.scope });
		}

		// Token: 0x06001396 RID: 5014 RVA: 0x0003E3CB File Offset: 0x0003C5CB
		private static IEnumerable<ScopeDebugInformation> GetScopes(IList<ScopeDebugInformation> scopes)
		{
			int num;
			for (int i = 0; i < scopes.Count; i = num + 1)
			{
				ScopeDebugInformation scope = scopes[i];
				yield return scope;
				if (scope.HasScopes)
				{
					foreach (ScopeDebugInformation scopeDebugInformation in MethodDebugInformation.GetScopes(scope.Scopes))
					{
						yield return scopeDebugInformation;
					}
					IEnumerator<ScopeDebugInformation> enumerator = null;
					scope = null;
				}
				num = i;
			}
			yield break;
			yield break;
		}

		// Token: 0x06001397 RID: 5015 RVA: 0x0003E3DC File Offset: 0x0003C5DC
		public bool TryGetName(VariableDefinition variable, out string name)
		{
			name = null;
			bool flag = false;
			string text = "";
			using (IEnumerator<ScopeDebugInformation> enumerator = this.GetScopes().GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					string text2;
					if (enumerator.Current.TryGetName(variable, out text2))
					{
						if (!flag)
						{
							flag = true;
							text = text2;
						}
						else if (text != text2)
						{
							return false;
						}
					}
				}
			}
			name = text;
			return flag;
		}

		// Token: 0x040009C4 RID: 2500
		internal MethodDefinition method;

		// Token: 0x040009C5 RID: 2501
		internal Collection<SequencePoint> sequence_points;

		// Token: 0x040009C6 RID: 2502
		internal ScopeDebugInformation scope;

		// Token: 0x040009C7 RID: 2503
		internal MethodDefinition kickoff_method;

		// Token: 0x040009C8 RID: 2504
		internal int code_size;

		// Token: 0x040009C9 RID: 2505
		internal MetadataToken local_var_token;
	}
}
