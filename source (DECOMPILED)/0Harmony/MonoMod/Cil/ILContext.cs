using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using Mono.Cecil;
using Mono.Cecil.Cil;
using Mono.Collections.Generic;
using MonoMod.Utils;

namespace MonoMod.Cil
{
	// Token: 0x02000840 RID: 2112
	[NullableContext(1)]
	[Nullable(0)]
	internal class ILContext : IDisposable
	{
		// Token: 0x170007E2 RID: 2018
		// (get) Token: 0x0600280F RID: 10255 RVA: 0x000887DC File Offset: 0x000869DC
		// (set) Token: 0x06002810 RID: 10256 RVA: 0x000887E4 File Offset: 0x000869E4
		public MethodDefinition Method { get; private set; }

		// Token: 0x170007E3 RID: 2019
		// (get) Token: 0x06002811 RID: 10257 RVA: 0x000887ED File Offset: 0x000869ED
		// (set) Token: 0x06002812 RID: 10258 RVA: 0x000887F5 File Offset: 0x000869F5
		public ILProcessor IL { get; private set; }

		// Token: 0x170007E4 RID: 2020
		// (get) Token: 0x06002813 RID: 10259 RVA: 0x000887FE File Offset: 0x000869FE
		public Mono.Cecil.Cil.MethodBody Body
		{
			get
			{
				return this.Method.Body;
			}
		}

		// Token: 0x170007E5 RID: 2021
		// (get) Token: 0x06002814 RID: 10260 RVA: 0x0008880B File Offset: 0x00086A0B
		public ModuleDefinition Module
		{
			get
			{
				return this.Method.Module;
			}
		}

		// Token: 0x170007E6 RID: 2022
		// (get) Token: 0x06002815 RID: 10261 RVA: 0x00088818 File Offset: 0x00086A18
		public Mono.Collections.Generic.Collection<Instruction> Instrs
		{
			get
			{
				return this.Body.Instructions;
			}
		}

		// Token: 0x170007E7 RID: 2023
		// (get) Token: 0x06002816 RID: 10262 RVA: 0x00088825 File Offset: 0x00086A25
		public global::System.Collections.ObjectModel.ReadOnlyCollection<ILLabel> Labels
		{
			get
			{
				return this._Labels.AsReadOnly();
			}
		}

		// Token: 0x170007E8 RID: 2024
		// (get) Token: 0x06002817 RID: 10263 RVA: 0x00088832 File Offset: 0x00086A32
		public bool IsReadOnly
		{
			get
			{
				return this.IL == null;
			}
		}

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x06002818 RID: 10264 RVA: 0x00088840 File Offset: 0x00086A40
		// (remove) Token: 0x06002819 RID: 10265 RVA: 0x00088878 File Offset: 0x00086A78
		[Nullable(2)]
		[method: NullableContext(2)]
		[field: Nullable(2)]
		public event Action OnDispose;

		// Token: 0x0600281A RID: 10266 RVA: 0x000888B0 File Offset: 0x00086AB0
		public ILContext(MethodDefinition method)
		{
			Helpers.ThrowIfArgumentNull<MethodDefinition>(method, "method");
			this.Method = method;
			this.IL = method.Body.GetILProcessor();
		}

		// Token: 0x0600281B RID: 10267 RVA: 0x000888FC File Offset: 0x00086AFC
		public void Invoke(ILContext.Manipulator manip)
		{
			Helpers.ThrowIfArgumentNull<ILContext.Manipulator>(manip, "manip");
			if (this.IsReadOnly)
			{
				throw new InvalidOperationException();
			}
			foreach (Instruction instruction in this.Instrs)
			{
				Instruction instruction2 = instruction.Operand as Instruction;
				if (instruction2 != null)
				{
					instruction.Operand = new ILLabel(this, instruction2);
				}
				else
				{
					Instruction[] array = instruction.Operand as Instruction[];
					if (array != null)
					{
						instruction.Operand = array.Select<Instruction, ILLabel>((Instruction t) => new ILLabel(this, t)).ToArray<ILLabel>();
					}
				}
			}
			manip(this);
			if (this.IsReadOnly)
			{
				return;
			}
			foreach (Instruction instruction3 in this.Instrs)
			{
				ILLabel illabel = instruction3.Operand as ILLabel;
				if (illabel != null)
				{
					instruction3.Operand = illabel.Target;
				}
				else
				{
					ILLabel[] array2 = instruction3.Operand as ILLabel[];
					if (array2 != null)
					{
						instruction3.Operand = array2.Select<ILLabel, Instruction>((ILLabel l) => l.Target).ToArray<Instruction>();
					}
				}
			}
			this.Method.FixShortLongOps();
		}

		// Token: 0x0600281C RID: 10268 RVA: 0x00088A68 File Offset: 0x00086C68
		public void MakeReadOnly()
		{
			this.Method = null;
			this.IL = null;
			this._Labels.Clear();
			this._Labels.Capacity = 0;
		}

		// Token: 0x0600281D RID: 10269 RVA: 0x00088A8F File Offset: 0x00086C8F
		[Obsolete("Use new ILCursor(il).Goto(index)")]
		public ILCursor At(int index)
		{
			return new ILCursor(this).Goto(index, MoveType.Before, false);
		}

		// Token: 0x0600281E RID: 10270 RVA: 0x00088A9F File Offset: 0x00086C9F
		[Obsolete("Use new ILCursor(il).Goto(index)")]
		public ILCursor At(ILLabel label)
		{
			return new ILCursor(this).GotoLabel(label, MoveType.AfterLabel, false);
		}

		// Token: 0x0600281F RID: 10271 RVA: 0x00088AAF File Offset: 0x00086CAF
		[Obsolete("Use new ILCursor(il).Goto(index)")]
		public ILCursor At(Instruction instr)
		{
			return new ILCursor(this).Goto(instr, MoveType.Before, false);
		}

		// Token: 0x06002820 RID: 10272 RVA: 0x00088ABF File Offset: 0x00086CBF
		public FieldReference Import(FieldInfo field)
		{
			return this.Module.ImportReference(field);
		}

		// Token: 0x06002821 RID: 10273 RVA: 0x00088ACD File Offset: 0x00086CCD
		public MethodReference Import(MethodBase method)
		{
			return this.Module.ImportReference(method);
		}

		// Token: 0x06002822 RID: 10274 RVA: 0x00088ADB File Offset: 0x00086CDB
		public TypeReference Import(Type type)
		{
			return this.Module.ImportReference(type);
		}

		// Token: 0x06002823 RID: 10275 RVA: 0x00088AE9 File Offset: 0x00086CE9
		public ILLabel DefineLabel()
		{
			return new ILLabel(this);
		}

		// Token: 0x06002824 RID: 10276 RVA: 0x00088AF1 File Offset: 0x00086CF1
		public ILLabel DefineLabel(Instruction target)
		{
			return new ILLabel(this, target);
		}

		// Token: 0x06002825 RID: 10277 RVA: 0x00088AFC File Offset: 0x00086CFC
		[NullableContext(2)]
		public int IndexOf(Instruction instr)
		{
			if (instr == null)
			{
				return this.Instrs.Count;
			}
			int num = this.Instrs.IndexOf(instr);
			if (num != -1)
			{
				return num;
			}
			return this.Instrs.Count;
		}

		// Token: 0x06002826 RID: 10278 RVA: 0x00088B38 File Offset: 0x00086D38
		public IEnumerable<ILLabel> GetIncomingLabels([Nullable(2)] Instruction instr)
		{
			return this._Labels.Where<ILLabel>((ILLabel l) => l.Target == instr);
		}

		// Token: 0x06002827 RID: 10279 RVA: 0x00088B6C File Offset: 0x00086D6C
		[NullableContext(2)]
		public int AddReference<T>(in T value)
		{
			int count = this.managedObjectRefs.Count;
			DynamicReferenceCell dynamicReferenceCell;
			DataScope<DynamicReferenceCell> dataScope = DynamicReferenceManager.AllocReference<T>(in value, out dynamicReferenceCell);
			this.managedObjectRefs.Add(dataScope);
			return count;
		}

		// Token: 0x06002828 RID: 10280 RVA: 0x00088B9C File Offset: 0x00086D9C
		[NullableContext(2)]
		public T GetReference<T>(int id)
		{
			if (id < 0 || id >= this.managedObjectRefs.Count)
			{
				throw new ArgumentOutOfRangeException("id");
			}
			return DynamicReferenceManager.GetValue<T>(this.managedObjectRefs[id].Data);
		}

		// Token: 0x06002829 RID: 10281 RVA: 0x00088BE0 File Offset: 0x00086DE0
		[NullableContext(2)]
		public void SetReference<T>(int id, in T value)
		{
			if (id < 0 || id >= this.managedObjectRefs.Count)
			{
				throw new ArgumentOutOfRangeException("id");
			}
			DynamicReferenceManager.SetValue<T>(this.managedObjectRefs[id].Data, in value);
		}

		// Token: 0x0600282A RID: 10282 RVA: 0x00088C24 File Offset: 0x00086E24
		public DynamicReferenceCell GetReferenceCell(int id)
		{
			if (id < 0 || id >= this.managedObjectRefs.Count)
			{
				throw new ArgumentOutOfRangeException("id");
			}
			return this.managedObjectRefs[id].Data;
		}

		// Token: 0x0600282B RID: 10283 RVA: 0x00088C64 File Offset: 0x00086E64
		public override string ToString()
		{
			if (this.Method == null)
			{
				return "// ILContext: READONLY";
			}
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = stringBuilder;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(14, 1);
			defaultInterpolatedStringHandler.AppendLiteral("// ILContext: ");
			defaultInterpolatedStringHandler.AppendFormatted<MethodDefinition>(this.Method);
			stringBuilder2.AppendLine(defaultInterpolatedStringHandler.ToStringAndClear());
			foreach (Instruction instruction in this.Instrs)
			{
				ILContext.ToString(stringBuilder, instruction);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600282C RID: 10284 RVA: 0x00088D04 File Offset: 0x00086F04
		internal static StringBuilder ToString(StringBuilder builder, [Nullable(2)] Instruction instr)
		{
			if (instr == null)
			{
				return builder;
			}
			object operand = instr.Operand;
			ILLabel illabel = operand as ILLabel;
			if (illabel != null)
			{
				instr.Operand = illabel.Target;
			}
			else
			{
				ILLabel[] array = operand as ILLabel[];
				if (array != null)
				{
					instr.Operand = array.Select<ILLabel, Instruction>((ILLabel l) => l.Target).ToArray<Instruction>();
				}
			}
			builder.AppendLine(instr.ToString());
			instr.Operand = operand;
			return builder;
		}

		// Token: 0x0600282D RID: 10285 RVA: 0x00088D84 File Offset: 0x00086F84
		protected virtual void Dispose(bool disposing)
		{
			if (!this.disposedValue)
			{
				Action onDispose = this.OnDispose;
				if (onDispose != null)
				{
					onDispose();
				}
				this.OnDispose = null;
				foreach (DataScope<DynamicReferenceCell> dataScope in this.managedObjectRefs)
				{
					dataScope.Dispose();
				}
				this.managedObjectRefs.Clear();
				this.managedObjectRefs.Capacity = 0;
				this.MakeReadOnly();
				this.disposedValue = true;
			}
		}

		// Token: 0x0600282E RID: 10286 RVA: 0x00088E1C File Offset: 0x0008701C
		~ILContext()
		{
			this.Dispose(false);
		}

		// Token: 0x0600282F RID: 10287 RVA: 0x00088E4C File Offset: 0x0008704C
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x04003965 RID: 14693
		internal List<ILLabel> _Labels = new List<ILLabel>();

		// Token: 0x04003966 RID: 14694
		private bool disposedValue;

		// Token: 0x04003967 RID: 14695
		[Nullable(new byte[] { 1, 0 })]
		private readonly List<DataScope<DynamicReferenceCell>> managedObjectRefs = new List<DataScope<DynamicReferenceCell>>();

		// Token: 0x02000841 RID: 2113
		// (Invoke) Token: 0x06002832 RID: 10290
		[NullableContext(0)]
		public delegate void Manipulator(ILContext il);
	}
}
