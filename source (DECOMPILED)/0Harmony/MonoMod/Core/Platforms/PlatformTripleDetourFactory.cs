using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using MonoMod.Utils;

namespace MonoMod.Core.Platforms
{
	// Token: 0x020004EA RID: 1258
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class PlatformTripleDetourFactory : IDetourFactory
	{
		// Token: 0x06001BCA RID: 7114 RVA: 0x000595BE File Offset: 0x000577BE
		public PlatformTripleDetourFactory(PlatformTriple triple)
		{
			this.triple = triple;
		}

		// Token: 0x06001BCB RID: 7115 RVA: 0x000595D0 File Offset: 0x000577D0
		public ICoreDetour CreateDetour(CreateDetourRequest request)
		{
			Helpers.ThrowIfArgumentNull<MethodBase>(request.Source, "request.Source");
			Helpers.ThrowIfArgumentNull<MethodBase>(request.Target, "request.Target");
			if (!this.triple.TryDisableInlining(request.Source))
			{
				bool flag;
				<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogWarningStringHandler debugLogWarningStringHandler = new <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogWarningStringHandler(66, 1, out flag);
				if (flag)
				{
					debugLogWarningStringHandler.AppendLiteral("Could not disable inlining of method ");
					debugLogWarningStringHandler.AppendFormatted<MethodBase>(request.Source);
					debugLogWarningStringHandler.AppendLiteral("; detours may not be reliable");
				}
				<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Warning(ref debugLogWarningStringHandler);
			}
			PlatformTripleDetourFactory.Detour detour = new PlatformTripleDetourFactory.Detour(this.triple, request.Source, request.Target);
			if (request.ApplyByDefault)
			{
				detour.Apply();
			}
			return detour;
		}

		// Token: 0x06001BCC RID: 7116 RVA: 0x00059678 File Offset: 0x00057878
		public ICoreNativeDetour CreateNativeDetour(CreateNativeDetourRequest request)
		{
			PlatformTripleDetourFactory.NativeDetour nativeDetour = new PlatformTripleDetourFactory.NativeDetour(this.triple, request.Source, request.Target);
			if (request.ApplyByDefault)
			{
				nativeDetour.Apply();
			}
			return nativeDetour;
		}

		// Token: 0x0400113A RID: 4410
		private readonly PlatformTriple triple;

		// Token: 0x020004EB RID: 1259
		[Nullable(0)]
		private abstract class DetourBase : ICoreDetourBase, IDisposable
		{
			// Token: 0x06001BCD RID: 7117 RVA: 0x000596AF File Offset: 0x000578AF
			protected DetourBase(PlatformTriple triple)
			{
				this.Triple = triple;
				this.DetourBox = null;
			}

			// Token: 0x06001BCE RID: 7118 RVA: 0x000596C5 File Offset: 0x000578C5
			protected TBox GetDetourBox<[Nullable(0)] TBox>() where TBox : PlatformTripleDetourFactory.DetourBase.DetourBoxBase
			{
				return Unsafe.As<TBox>(this.DetourBox);
			}

			// Token: 0x1700061B RID: 1563
			// (get) Token: 0x06001BCF RID: 7119 RVA: 0x000596D2 File Offset: 0x000578D2
			public bool IsApplied
			{
				get
				{
					return this.DetourBox.IsApplied;
				}
			}

			// Token: 0x06001BD0 RID: 7120 RVA: 0x000596DF File Offset: 0x000578DF
			[NullableContext(2)]
			protected static void ReplaceDetourInLock([Nullable(1)] PlatformTripleDetourFactory.DetourBase.DetourBoxBase nativeDetour, SimpleNativeDetour newDetour, out SimpleNativeDetour oldDetour)
			{
				Thread.MemoryBarrier();
				oldDetour = Interlocked.Exchange<SimpleNativeDetour>(ref nativeDetour.Detour, newDetour);
			}

			// Token: 0x06001BD1 RID: 7121
			protected abstract SimpleNativeDetour CreateDetour();

			// Token: 0x06001BD2 RID: 7122 RVA: 0x000596F4 File Offset: 0x000578F4
			public void Apply()
			{
				PlatformTripleDetourFactory.DetourBase.DetourBoxBase detourBox = this.DetourBox;
				lock (detourBox)
				{
					if (this.IsApplied)
					{
						throw new InvalidOperationException("Cannot apply a detour which is already applied");
					}
					try
					{
						this.DetourBox.IsApplying = true;
						this.DetourBox.IsApplied = true;
						SimpleNativeDetour simpleNativeDetour;
						PlatformTripleDetourFactory.DetourBase.ReplaceDetourInLock(this.DetourBox, this.CreateDetour(), out simpleNativeDetour);
					}
					catch
					{
						this.DetourBox.IsApplied = false;
						throw;
					}
					finally
					{
						this.DetourBox.IsApplying = false;
					}
				}
			}

			// Token: 0x06001BD3 RID: 7123
			protected abstract void BeforeUndo();

			// Token: 0x06001BD4 RID: 7124
			protected abstract void AfterUndo();

			// Token: 0x06001BD5 RID: 7125 RVA: 0x000597A4 File Offset: 0x000579A4
			public void Undo()
			{
				PlatformTripleDetourFactory.DetourBase.DetourBoxBase detourBox = this.DetourBox;
				lock (detourBox)
				{
					if (!this.IsApplied)
					{
						throw new InvalidOperationException("Cannot undo a detour which is not applied");
					}
					try
					{
						this.DetourBox.IsApplying = true;
						SimpleNativeDetour simpleNativeDetour;
						this.UndoCore(out simpleNativeDetour);
						if (simpleNativeDetour != null)
						{
							simpleNativeDetour.Dispose();
						}
					}
					finally
					{
						this.DetourBox.IsApplying = false;
					}
				}
			}

			// Token: 0x06001BD6 RID: 7126 RVA: 0x0005982C File Offset: 0x00057A2C
			[NullableContext(2)]
			private void UndoCore(out SimpleNativeDetour oldDetour)
			{
				this.BeforeUndo();
				this.DetourBox.IsApplied = false;
				PlatformTripleDetourFactory.DetourBase.ReplaceDetourInLock(this.DetourBox, null, out oldDetour);
				this.AfterUndo();
			}

			// Token: 0x06001BD7 RID: 7127
			protected abstract void BeforeDispose();

			// Token: 0x06001BD8 RID: 7128 RVA: 0x00059854 File Offset: 0x00057A54
			private void Dispose(bool disposing)
			{
				if (!this.disposedValue)
				{
					this.BeforeDispose();
					PlatformTripleDetourFactory.DetourBase.DetourBoxBase detourBox = this.DetourBox;
					lock (detourBox)
					{
						SimpleNativeDetour simpleNativeDetour;
						this.UndoCore(out simpleNativeDetour);
						if (simpleNativeDetour != null)
						{
							simpleNativeDetour.Dispose();
						}
					}
					this.disposedValue = true;
				}
			}

			// Token: 0x06001BD9 RID: 7129 RVA: 0x000598B8 File Offset: 0x00057AB8
			~DetourBase()
			{
				this.Dispose(false);
			}

			// Token: 0x06001BDA RID: 7130 RVA: 0x000598E8 File Offset: 0x00057AE8
			public void Dispose()
			{
				this.Dispose(true);
				GC.SuppressFinalize(this);
			}

			// Token: 0x0400113B RID: 4411
			protected readonly PlatformTriple Triple;

			// Token: 0x0400113C RID: 4412
			protected PlatformTripleDetourFactory.DetourBase.DetourBoxBase DetourBox;

			// Token: 0x0400113D RID: 4413
			private bool disposedValue;

			// Token: 0x020004EC RID: 1260
			[Nullable(0)]
			protected abstract class DetourBoxBase
			{
				// Token: 0x1700061C RID: 1564
				// (get) Token: 0x06001BDB RID: 7131 RVA: 0x000598F7 File Offset: 0x00057AF7
				// (set) Token: 0x06001BDC RID: 7132 RVA: 0x00059904 File Offset: 0x00057B04
				public bool IsApplied
				{
					get
					{
						return Volatile.Read(ref this.applyDetours);
					}
					set
					{
						Volatile.Write(ref this.applyDetours, value);
						Thread.MemoryBarrier();
					}
				}

				// Token: 0x1700061D RID: 1565
				// (get) Token: 0x06001BDD RID: 7133 RVA: 0x00059917 File Offset: 0x00057B17
				// (set) Token: 0x06001BDE RID: 7134 RVA: 0x00059924 File Offset: 0x00057B24
				public bool IsApplying
				{
					get
					{
						return Volatile.Read(ref this.isApplying);
					}
					set
					{
						Volatile.Write(ref this.isApplying, value);
						Thread.MemoryBarrier();
					}
				}

				// Token: 0x06001BDF RID: 7135 RVA: 0x00059937 File Offset: 0x00057B37
				protected DetourBoxBase(PlatformTriple triple)
				{
					this.Triple = triple;
					this.applyDetours = false;
					this.isApplying = false;
				}

				// Token: 0x0400113E RID: 4414
				[Nullable(2)]
				public SimpleNativeDetour Detour;

				// Token: 0x0400113F RID: 4415
				protected readonly PlatformTriple Triple;

				// Token: 0x04001140 RID: 4416
				protected readonly object Sync = new object();

				// Token: 0x04001141 RID: 4417
				private bool applyDetours;

				// Token: 0x04001142 RID: 4418
				private bool isApplying;
			}
		}

		// Token: 0x020004ED RID: 1261
		[Nullable(0)]
		private sealed class Detour : PlatformTripleDetourFactory.DetourBase, ICoreDetour, ICoreDetourBase, IDisposable
		{
			// Token: 0x1700061E RID: 1566
			// (get) Token: 0x06001BE0 RID: 7136 RVA: 0x0005995F File Offset: 0x00057B5F
			private new PlatformTripleDetourFactory.Detour.ManagedDetourBox DetourBox
			{
				get
				{
					return base.GetDetourBox<PlatformTripleDetourFactory.Detour.ManagedDetourBox>();
				}
			}

			// Token: 0x06001BE1 RID: 7137 RVA: 0x00059968 File Offset: 0x00057B68
			public Detour(PlatformTriple triple, MethodBase src, MethodBase dst)
				: base(triple)
			{
				this.Source = triple.GetIdentifiable(src);
				this.Target = dst;
				this.realTarget = triple.GetRealDetourTarget(src, dst);
				this.DetourBox = new PlatformTripleDetourFactory.Detour.ManagedDetourBox(triple, this.Source, this.realTarget);
				if (triple.SupportedFeatures.Has(RuntimeFeature.CompileMethodHook))
				{
					PlatformTripleDetourFactory.Detour.EnsureSubscribed(triple);
					this.DetourBox.SubscribeCompileMethod();
				}
			}

			// Token: 0x06001BE2 RID: 7138 RVA: 0x000599D8 File Offset: 0x00057BD8
			private static void EnsureSubscribed(PlatformTriple triple)
			{
				if (Volatile.Read(ref PlatformTripleDetourFactory.Detour.hasSubscribed))
				{
					return;
				}
				object obj = PlatformTripleDetourFactory.Detour.subLock;
				lock (obj)
				{
					if (!Volatile.Read(ref PlatformTripleDetourFactory.Detour.hasSubscribed))
					{
						Volatile.Write(ref PlatformTripleDetourFactory.Detour.hasSubscribed, true);
						IRuntime runtime = triple.Runtime;
						OnMethodCompiledCallback onMethodCompiledCallback;
						if ((onMethodCompiledCallback = PlatformTripleDetourFactory.Detour.<>O.<0>__OnMethodCompiled) == null)
						{
							onMethodCompiledCallback = (PlatformTripleDetourFactory.Detour.<>O.<0>__OnMethodCompiled = new OnMethodCompiledCallback(PlatformTripleDetourFactory.Detour.OnMethodCompiled));
						}
						runtime.OnMethodCompiled += onMethodCompiledCallback;
					}
				}
			}

			// Token: 0x06001BE3 RID: 7139 RVA: 0x00059A60 File Offset: 0x00057C60
			private static void AddRelatedDetour(MethodBase m, PlatformTripleDetourFactory.Detour.ManagedDetourBox cmh)
			{
				for (;;)
				{
					PlatformTripleDetourFactory.Detour.RelatedDetourBag orAdd = PlatformTripleDetourFactory.Detour.relatedDetours.GetOrAdd(m, (MethodBase m) => new PlatformTripleDetourFactory.Detour.RelatedDetourBag(m));
					PlatformTripleDetourFactory.Detour.RelatedDetourBag relatedDetourBag = orAdd;
					lock (relatedDetourBag)
					{
						if (!orAdd.IsValid)
						{
							continue;
						}
						orAdd.RelatedDetours.Add(cmh);
						if (orAdd.RelatedDetours.Count > 1)
						{
							bool flag2;
							<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogWarningStringHandler debugLogWarningStringHandler = new <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogWarningStringHandler(115, 1, out flag2);
							if (flag2)
							{
								debugLogWarningStringHandler.AppendLiteral("Multiple related detours for method ");
								debugLogWarningStringHandler.AppendFormatted<MethodBase>(m);
								debugLogWarningStringHandler.AppendLiteral("! This means that the method has been detoured twice. Detour cleanup will fail.");
							}
							<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Warning(ref debugLogWarningStringHandler);
						}
					}
					break;
				}
			}

			// Token: 0x06001BE4 RID: 7140 RVA: 0x00059B1C File Offset: 0x00057D1C
			private static void RemoveRelatedDetour(MethodBase m, PlatformTripleDetourFactory.Detour.ManagedDetourBox cmh)
			{
				PlatformTripleDetourFactory.Detour.RelatedDetourBag relatedDetourBag;
				if (PlatformTripleDetourFactory.Detour.relatedDetours.TryGetValue(m, out relatedDetourBag))
				{
					PlatformTripleDetourFactory.Detour.RelatedDetourBag relatedDetourBag2 = relatedDetourBag;
					lock (relatedDetourBag2)
					{
						relatedDetourBag.RelatedDetours.Remove(cmh);
						if (relatedDetourBag.RelatedDetours.Count == 0)
						{
							relatedDetourBag.IsValid = false;
							PlatformTripleDetourFactory.Detour.RelatedDetourBag relatedDetourBag3;
							Helpers.Assert(PlatformTripleDetourFactory.Detour.relatedDetours.TryRemove(relatedDetourBag.Method, out relatedDetourBag3), null, "relatedDetours.TryRemove(related.Method, out _)");
						}
						return;
					}
				}
				bool flag;
				<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogWarningStringHandler debugLogWarningStringHandler = new <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogWarningStringHandler(79, 1, out flag);
				if (flag)
				{
					debugLogWarningStringHandler.AppendLiteral("Attempted to remove a related detour from method ");
					debugLogWarningStringHandler.AppendFormatted<MethodBase>(m);
					debugLogWarningStringHandler.AppendLiteral(" which has no RelatedDetourBag");
				}
				<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Warning(ref debugLogWarningStringHandler);
			}

			// Token: 0x06001BE5 RID: 7141 RVA: 0x00059BD4 File Offset: 0x00057DD4
			[NullableContext(2)]
			private static void OnMethodCompiled(RuntimeMethodHandle methodHandle, MethodBase method, IntPtr codeStart, IntPtr codeStartRw, ulong codeSize)
			{
				if (method == null)
				{
					return;
				}
				method = PlatformTriple.Current.GetIdentifiable(method);
				PlatformTripleDetourFactory.Detour.RelatedDetourBag relatedDetourBag;
				if (PlatformTripleDetourFactory.Detour.relatedDetours.TryGetValue(method, out relatedDetourBag))
				{
					PlatformTripleDetourFactory.Detour.RelatedDetourBag relatedDetourBag2 = relatedDetourBag;
					lock (relatedDetourBag2)
					{
						foreach (PlatformTripleDetourFactory.Detour.ManagedDetourBox managedDetourBox in relatedDetourBag.RelatedDetours)
						{
							managedDetourBox.OnMethodCompiled(method, codeStart, codeStartRw, codeSize);
						}
					}
				}
			}

			// Token: 0x1700061F RID: 1567
			// (get) Token: 0x06001BE6 RID: 7142 RVA: 0x00059C6C File Offset: 0x00057E6C
			public MethodBase Source { get; }

			// Token: 0x17000620 RID: 1568
			// (get) Token: 0x06001BE7 RID: 7143 RVA: 0x00059C74 File Offset: 0x00057E74
			public MethodBase Target { get; }

			// Token: 0x06001BE8 RID: 7144 RVA: 0x00059C7C File Offset: 0x00057E7C
			protected override SimpleNativeDetour CreateDetour()
			{
				bool flag;
				<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogTraceStringHandler debugLogTraceStringHandler = new <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogTraceStringHandler(33, 2, out flag);
				if (flag)
				{
					debugLogTraceStringHandler.AppendLiteral("Applying managed detour from ");
					debugLogTraceStringHandler.AppendFormatted<MethodBase>(this.Source);
					debugLogTraceStringHandler.AppendLiteral(" to ");
					debugLogTraceStringHandler.AppendFormatted<MethodBase>(this.realTarget);
				}
				<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Trace(ref debugLogTraceStringHandler);
				this.srcPin = this.Triple.PinMethodIfNeeded(this.Source);
				this.dstPin = this.Triple.PinMethodIfNeeded(this.realTarget);
				this.Triple.Compile(this.Source);
				IntPtr nativeMethodBody = this.Triple.GetNativeMethodBody(this.Source);
				this.Triple.Compile(this.realTarget);
				IntPtr functionPointer = this.Triple.Runtime.GetMethodHandle(this.realTarget).GetFunctionPointer();
				return this.Triple.CreateSimpleDetour(nativeMethodBody, functionPointer, -1, (IntPtr)0);
			}

			// Token: 0x06001BE9 RID: 7145 RVA: 0x00059D64 File Offset: 0x00057F64
			protected override void BeforeUndo()
			{
				bool flag;
				<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogTraceStringHandler debugLogTraceStringHandler = new <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogTraceStringHandler(32, 2, out flag);
				if (flag)
				{
					debugLogTraceStringHandler.AppendLiteral("Undoing managed detour from ");
					debugLogTraceStringHandler.AppendFormatted<MethodBase>(this.Source);
					debugLogTraceStringHandler.AppendLiteral(" to ");
					debugLogTraceStringHandler.AppendFormatted<MethodBase>(this.realTarget);
				}
				<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Trace(ref debugLogTraceStringHandler);
			}

			// Token: 0x06001BEA RID: 7146 RVA: 0x00059DB8 File Offset: 0x00057FB8
			protected override void AfterUndo()
			{
				IDisposable disposable = Interlocked.Exchange<IDisposable>(ref this.srcPin, null);
				if (disposable != null)
				{
					disposable.Dispose();
				}
				IDisposable disposable2 = Interlocked.Exchange<IDisposable>(ref this.dstPin, null);
				if (disposable2 == null)
				{
					return;
				}
				disposable2.Dispose();
			}

			// Token: 0x06001BEB RID: 7147 RVA: 0x00059DE8 File Offset: 0x00057FE8
			protected override void BeforeDispose()
			{
				if (this.Triple.SupportedFeatures.Has(RuntimeFeature.CompileMethodHook))
				{
					this.DetourBox.UnsubscribeCompileMethod();
				}
			}

			// Token: 0x04001143 RID: 4419
			private readonly MethodBase realTarget;

			// Token: 0x04001144 RID: 4420
			private static readonly object subLock = new object();

			// Token: 0x04001145 RID: 4421
			private static bool hasSubscribed;

			// Token: 0x04001146 RID: 4422
			private static readonly ConcurrentDictionary<MethodBase, PlatformTripleDetourFactory.Detour.RelatedDetourBag> relatedDetours = new ConcurrentDictionary<MethodBase, PlatformTripleDetourFactory.Detour.RelatedDetourBag>();

			// Token: 0x04001149 RID: 4425
			[Nullable(2)]
			private IDisposable srcPin;

			// Token: 0x0400114A RID: 4426
			[Nullable(2)]
			private IDisposable dstPin;

			// Token: 0x020004EE RID: 1262
			[Nullable(0)]
			private sealed class ManagedDetourBox : PlatformTripleDetourFactory.DetourBase.DetourBoxBase
			{
				// Token: 0x06001BED RID: 7149 RVA: 0x00059E2C File Offset: 0x0005802C
				public ManagedDetourBox(PlatformTriple triple, MethodBase src, MethodBase target)
					: base(triple)
				{
					this.src = src;
					this.target = target;
					this.Detour = null;
				}

				// Token: 0x06001BEE RID: 7150 RVA: 0x00059E4A File Offset: 0x0005804A
				public void SubscribeCompileMethod()
				{
					PlatformTripleDetourFactory.Detour.AddRelatedDetour(this.src, this);
				}

				// Token: 0x06001BEF RID: 7151 RVA: 0x00059E58 File Offset: 0x00058058
				public void UnsubscribeCompileMethod()
				{
					PlatformTripleDetourFactory.Detour.RemoveRelatedDetour(this.src, this);
				}

				// Token: 0x06001BF0 RID: 7152 RVA: 0x00059E68 File Offset: 0x00058068
				public void OnMethodCompiled(MethodBase method, IntPtr codeStart, IntPtr codeStartRw, ulong codeSize)
				{
					if (!base.IsApplied)
					{
						return;
					}
					method = this.Triple.GetIdentifiable(method);
					object sync = this.Sync;
					lock (sync)
					{
						if (base.IsApplied)
						{
							if (!base.IsApplying)
							{
								bool flag2;
								<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogTraceStringHandler debugLogTraceStringHandler = new <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogTraceStringHandler(43, 4, out flag2);
								if (flag2)
								{
									debugLogTraceStringHandler.AppendLiteral("Updating detour from ");
									debugLogTraceStringHandler.AppendFormatted<MethodBase>(this.src);
									debugLogTraceStringHandler.AppendLiteral(" to ");
									debugLogTraceStringHandler.AppendFormatted<MethodBase>(this.target);
									debugLogTraceStringHandler.AppendLiteral(" (recompiled ");
									debugLogTraceStringHandler.AppendFormatted<MethodBase>(method);
									debugLogTraceStringHandler.AppendLiteral(" to ");
									debugLogTraceStringHandler.AppendFormatted<IntPtr>(codeStart, "x16");
									debugLogTraceStringHandler.AppendLiteral(")");
								}
								<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Trace(ref debugLogTraceStringHandler);
								try
								{
									base.IsApplying = true;
									SimpleNativeDetour detour = this.Detour;
									IntPtr intPtr;
									IntPtr intPtr2;
									IntPtr intPtr3;
									if (detour != null)
									{
										IntPtr source = detour.Source;
										intPtr = detour.Destination;
										intPtr2 = codeStart;
										intPtr3 = codeStartRw;
									}
									else
									{
										intPtr2 = codeStart;
										intPtr3 = codeStartRw;
										intPtr = this.Triple.Runtime.GetMethodHandle(this.target).GetFunctionPointer();
									}
									SimpleNativeDetour simpleNativeDetour = this.Triple.CreateSimpleDetour(intPtr2, intPtr, (int)codeSize, intPtr3);
									SimpleNativeDetour simpleNativeDetour2;
									PlatformTripleDetourFactory.DetourBase.ReplaceDetourInLock(this, simpleNativeDetour, out simpleNativeDetour2);
								}
								finally
								{
									base.IsApplying = false;
								}
							}
						}
					}
				}

				// Token: 0x0400114B RID: 4427
				private readonly MethodBase src;

				// Token: 0x0400114C RID: 4428
				private readonly MethodBase target;
			}

			// Token: 0x020004EF RID: 1263
			[Nullable(0)]
			private sealed class RelatedDetourBag
			{
				// Token: 0x06001BF1 RID: 7153 RVA: 0x00059FF4 File Offset: 0x000581F4
				public RelatedDetourBag(MethodBase method)
				{
					this.Method = method;
				}

				// Token: 0x0400114D RID: 4429
				public readonly MethodBase Method;

				// Token: 0x0400114E RID: 4430
				public readonly List<PlatformTripleDetourFactory.Detour.ManagedDetourBox> RelatedDetours = new List<PlatformTripleDetourFactory.Detour.ManagedDetourBox>();

				// Token: 0x0400114F RID: 4431
				public bool IsValid = true;
			}

			// Token: 0x020004F0 RID: 1264
			[CompilerGenerated]
			private static class <>O
			{
				// Token: 0x04001150 RID: 4432
				[Nullable(0)]
				public static OnMethodCompiledCallback <0>__OnMethodCompiled;
			}
		}

		// Token: 0x020004F2 RID: 1266
		[NullableContext(0)]
		private sealed class NativeDetour : PlatformTripleDetourFactory.DetourBase, ICoreNativeDetour, ICoreDetourBase, IDisposable
		{
			// Token: 0x17000621 RID: 1569
			// (get) Token: 0x06001BF5 RID: 7157 RVA: 0x0005A029 File Offset: 0x00058229
			public IntPtr Source
			{
				get
				{
					return this.DetourBox.From;
				}
			}

			// Token: 0x17000622 RID: 1570
			// (get) Token: 0x06001BF6 RID: 7158 RVA: 0x0005A036 File Offset: 0x00058236
			public IntPtr Target
			{
				get
				{
					return this.DetourBox.To;
				}
			}

			// Token: 0x17000623 RID: 1571
			// (get) Token: 0x06001BF7 RID: 7159 RVA: 0x0005A043 File Offset: 0x00058243
			public bool HasOrigEntrypoint
			{
				get
				{
					return this.OrigEntrypoint != IntPtr.Zero;
				}
			}

			// Token: 0x17000624 RID: 1572
			// (get) Token: 0x06001BF8 RID: 7160 RVA: 0x0005A055 File Offset: 0x00058255
			// (set) Token: 0x06001BF9 RID: 7161 RVA: 0x0005A05D File Offset: 0x0005825D
			public IntPtr OrigEntrypoint { get; private set; }

			// Token: 0x17000625 RID: 1573
			// (get) Token: 0x06001BFA RID: 7162 RVA: 0x0005A066 File Offset: 0x00058266
			[Nullable(1)]
			private new PlatformTripleDetourFactory.NativeDetour.NativeDetourBox DetourBox
			{
				[NullableContext(1)]
				get
				{
					return base.GetDetourBox<PlatformTripleDetourFactory.NativeDetour.NativeDetourBox>();
				}
			}

			// Token: 0x06001BFB RID: 7163 RVA: 0x0005A06E File Offset: 0x0005826E
			[NullableContext(1)]
			public NativeDetour(PlatformTriple triple, IntPtr from, IntPtr to)
				: base(triple)
			{
				this.DetourBox = new PlatformTripleDetourFactory.NativeDetour.NativeDetourBox(triple, from, to);
			}

			// Token: 0x06001BFC RID: 7164 RVA: 0x0005A088 File Offset: 0x00058288
			[NullableContext(1)]
			protected override SimpleNativeDetour CreateDetour()
			{
				bool flag;
				<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogTraceStringHandler debugLogTraceStringHandler = new <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogTraceStringHandler(32, 2, out flag);
				if (flag)
				{
					debugLogTraceStringHandler.AppendLiteral("Applying native detour from ");
					debugLogTraceStringHandler.AppendFormatted<IntPtr>(this.Source, "x16");
					debugLogTraceStringHandler.AppendLiteral(" to ");
					debugLogTraceStringHandler.AppendFormatted<IntPtr>(this.Target, "x16");
				}
				<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Trace(ref debugLogTraceStringHandler);
				SimpleNativeDetour simpleNativeDetour;
				IntPtr intPtr;
				IDisposable disposable;
				this.Triple.CreateNativeDetour(this.Source, this.Target, -1, (IntPtr)0).Deconstruct(out simpleNativeDetour, out intPtr, out disposable);
				SimpleNativeDetour simpleNativeDetour2 = simpleNativeDetour;
				IntPtr intPtr2 = intPtr;
				IDisposable disposable2 = disposable;
				IDisposable disposable3 = this.origHandle;
				disposable = disposable2;
				this.origHandle = disposable;
				this.OrigEntrypoint = intPtr2;
				return simpleNativeDetour2;
			}

			// Token: 0x06001BFD RID: 7165 RVA: 0x0005A130 File Offset: 0x00058330
			protected override void BeforeUndo()
			{
				bool flag;
				<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogTraceStringHandler debugLogTraceStringHandler = new <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogTraceStringHandler(31, 2, out flag);
				if (flag)
				{
					debugLogTraceStringHandler.AppendLiteral("Undoing native detour from ");
					debugLogTraceStringHandler.AppendFormatted<IntPtr>(this.Source, "x16");
					debugLogTraceStringHandler.AppendLiteral(" to ");
					debugLogTraceStringHandler.AppendFormatted<IntPtr>(this.Target, "x16");
				}
				<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Trace(ref debugLogTraceStringHandler);
			}

			// Token: 0x06001BFE RID: 7166 RVA: 0x0005A18E File Offset: 0x0005838E
			protected override void AfterUndo()
			{
				this.OrigEntrypoint = IntPtr.Zero;
				IDisposable disposable = this.origHandle;
				if (disposable != null)
				{
					disposable.Dispose();
				}
				this.origHandle = null;
			}

			// Token: 0x06001BFF RID: 7167 RVA: 0x000193CD File Offset: 0x000175CD
			protected override void BeforeDispose()
			{
			}

			// Token: 0x04001154 RID: 4436
			[Nullable(2)]
			private IDisposable origHandle;

			// Token: 0x020004F3 RID: 1267
			private sealed class NativeDetourBox : PlatformTripleDetourFactory.DetourBase.DetourBoxBase
			{
				// Token: 0x06001C00 RID: 7168 RVA: 0x0005A1B3 File Offset: 0x000583B3
				[NullableContext(1)]
				public NativeDetourBox(PlatformTriple triple, IntPtr from, IntPtr to)
					: base(triple)
				{
					this.From = from;
					this.To = to;
				}

				// Token: 0x04001155 RID: 4437
				public readonly IntPtr From;

				// Token: 0x04001156 RID: 4438
				public readonly IntPtr To;
			}
		}
	}
}
