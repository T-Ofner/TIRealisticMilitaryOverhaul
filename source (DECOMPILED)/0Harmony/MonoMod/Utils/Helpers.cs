using System;
using System.Buffers;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using MonoMod.Logs;

namespace MonoMod.Utils
{
	// Token: 0x0200089D RID: 2205
	[NullableContext(1)]
	[Nullable(0)]
	internal static class Helpers
	{
		// Token: 0x06002D28 RID: 11560 RVA: 0x0009C1CC File Offset: 0x0009A3CC
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void Swap<[Nullable(2)] T>(ref T a, ref T b)
		{
			T t = a;
			a = b;
			b = t;
		}

		// Token: 0x06002D29 RID: 11561 RVA: 0x0009C1F4 File Offset: 0x0009A3F4
		[NullableContext(0)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static bool Has<T>(this T value, T flag) where T : struct, Enum
		{
			if (Unsafe.SizeOf<T>() == 8)
			{
				long num = *Unsafe.As<T, long>(ref flag);
				return (*Unsafe.As<T, long>(ref value) & num) == num;
			}
			if (Unsafe.SizeOf<T>() == 4)
			{
				int num2 = *Unsafe.As<T, int>(ref flag);
				return (*Unsafe.As<T, int>(ref value) & num2) == num2;
			}
			if (Unsafe.SizeOf<T>() == 2)
			{
				short num3 = *Unsafe.As<T, short>(ref flag);
				return (*Unsafe.As<T, short>(ref value) & num3) == num3;
			}
			if (Unsafe.SizeOf<T>() == 1)
			{
				byte b = *Unsafe.As<T, byte>(ref flag);
				return (*Unsafe.As<T, byte>(ref value) & b) == b;
			}
			throw new InvalidOperationException("unknown enum size?");
		}

		// Token: 0x06002D2A RID: 11562 RVA: 0x0009C287 File Offset: 0x0009A487
		[NullableContext(2)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void ThrowIfArgumentNull<T>([NotNull] T arg, [Nullable(1)] [CallerArgumentExpression("arg")] string name = "")
		{
			if (arg == null)
			{
				Helpers.ThrowArgumentNull(name);
			}
		}

		// Token: 0x06002D2B RID: 11563 RVA: 0x0009C297 File Offset: 0x0009A497
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static T ThrowIfNull<[Nullable(2)] T>([Nullable(2)] [NotNull] T arg, [CallerArgumentExpression("arg")] string name = "")
		{
			if (arg == null)
			{
				Helpers.ThrowArgumentNull(name);
			}
			return arg;
		}

		// Token: 0x06002D2C RID: 11564 RVA: 0x0009C2A8 File Offset: 0x0009A4A8
		public static T EventAdd<[Nullable(0)] T>([Nullable(2)] ref T evt, T del) where T : Delegate
		{
			T t;
			T t2;
			do
			{
				t = evt;
				t2 = (T)((object)Delegate.Combine(t, del));
			}
			while (Interlocked.CompareExchange<T>(ref evt, t2, t) != t);
			return t2;
		}

		// Token: 0x06002D2D RID: 11565 RVA: 0x0009C2F0 File Offset: 0x0009A4F0
		[return: Nullable(2)]
		public static T EventRemove<[Nullable(0)] T>([Nullable(2)] ref T evt, T del) where T : Delegate
		{
			T t;
			T t2;
			do
			{
				t = evt;
				t2 = (T)((object)Delegate.Remove(t, del));
			}
			while (Interlocked.CompareExchange<T>(ref evt, t2, t) != t);
			return t2;
		}

		// Token: 0x06002D2E RID: 11566 RVA: 0x0009C336 File Offset: 0x0009A536
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void Assert([DoesNotReturnIf(false)] bool value, [Nullable(2)] string message = null, [CallerArgumentExpression("value")] string expr = "")
		{
			if (!value)
			{
				Helpers.ThrowAssertionFailed(message, expr);
			}
		}

		// Token: 0x06002D2F RID: 11567 RVA: 0x0009C336 File Offset: 0x0009A536
		[Conditional("DEBUG")]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void DAssert([DoesNotReturnIf(false)] bool value, [Nullable(2)] string message = null, [CallerArgumentExpression("value")] string expr = "")
		{
			if (!value)
			{
				Helpers.ThrowAssertionFailed(message, expr);
			}
		}

		// Token: 0x06002D30 RID: 11568 RVA: 0x0009C342 File Offset: 0x0009A542
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void Assert([DoesNotReturnIf(false)] bool value, [InterpolatedStringHandlerArgument("value")] ref AssertionInterpolatedStringHandler message, [CallerArgumentExpression("value")] string expr = "")
		{
			if (!value)
			{
				Helpers.ThrowAssertionFailed(ref message, expr);
			}
		}

		// Token: 0x06002D31 RID: 11569 RVA: 0x0009C342 File Offset: 0x0009A542
		[Conditional("DEBUG")]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void DAssert([DoesNotReturnIf(false)] bool value, [InterpolatedStringHandlerArgument("value")] ref AssertionInterpolatedStringHandler message, [CallerArgumentExpression("value")] string expr = "")
		{
			if (!value)
			{
				Helpers.ThrowAssertionFailed(ref message, expr);
			}
		}

		// Token: 0x06002D32 RID: 11570 RVA: 0x0009C34E File Offset: 0x0009A54E
		[DoesNotReturn]
		private static void ThrowArgumentNull(string argName)
		{
			throw new ArgumentNullException(argName);
		}

		// Token: 0x06002D33 RID: 11571 RVA: 0x0009C358 File Offset: 0x0009A558
		[DoesNotReturn]
		private static void ThrowAssertionFailed([Nullable(2)] string msg, string expr)
		{
			LogLevel logLevel = LogLevel.Assert;
			LogLevel logLevel2 = logLevel;
			bool flag;
			DebugLogInterpolatedStringHandler debugLogInterpolatedStringHandler = new DebugLogInterpolatedStringHandler(19, 2, logLevel, out flag);
			if (flag)
			{
				debugLogInterpolatedStringHandler.AppendLiteral("Assertion failed! ");
				debugLogInterpolatedStringHandler.AppendFormatted(expr);
				debugLogInterpolatedStringHandler.AppendLiteral(" ");
				debugLogInterpolatedStringHandler.AppendFormatted(msg);
			}
			DebugLog.Log("MonoMod.Utils.Assert", logLevel2, ref debugLogInterpolatedStringHandler);
			throw new AssertionFailedException(msg, expr);
		}

		// Token: 0x06002D34 RID: 11572 RVA: 0x0009C3B4 File Offset: 0x0009A5B4
		[DoesNotReturn]
		private static void ThrowAssertionFailed(ref AssertionInterpolatedStringHandler message, string expr)
		{
			string text = message.ToStringAndClear();
			LogLevel logLevel = LogLevel.Assert;
			LogLevel logLevel2 = logLevel;
			bool flag;
			DebugLogInterpolatedStringHandler debugLogInterpolatedStringHandler = new DebugLogInterpolatedStringHandler(19, 2, logLevel, out flag);
			if (flag)
			{
				debugLogInterpolatedStringHandler.AppendLiteral("Assertion failed! ");
				debugLogInterpolatedStringHandler.AppendFormatted(expr);
				debugLogInterpolatedStringHandler.AppendLiteral(" ");
				debugLogInterpolatedStringHandler.AppendFormatted(text);
			}
			DebugLog.Log("MonoMod.Utils.Assert", logLevel2, ref debugLogInterpolatedStringHandler);
			throw new AssertionFailedException(text, expr);
		}

		// Token: 0x06002D35 RID: 11573 RVA: 0x0009C418 File Offset: 0x0009A618
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static T GetOrInit<T>([Nullable(2)] ref T location, Func<T> init) where T : class
		{
			if (location != null)
			{
				return location;
			}
			return Helpers.InitializeValue<T, Func<T>>(ref location, Helpers.FuncInvokeHolder<T>.InvokeFunc, init);
		}

		// Token: 0x06002D36 RID: 11574 RVA: 0x0009C43A File Offset: 0x0009A63A
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static T GetOrInitWithLock<T>([Nullable(2)] ref T location, object @lock, Func<T> init) where T : class
		{
			if (location != null)
			{
				return location;
			}
			return Helpers.InitializeValueWithLock<T, Func<T>>(ref location, @lock, Helpers.FuncInvokeHolder<T>.InvokeFunc, init);
		}

		// Token: 0x06002D37 RID: 11575 RVA: 0x0009C45D File Offset: 0x0009A65D
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static T GetOrInit<[Nullable(2)] TParam, T>([Nullable(2)] ref T location, Func<TParam, T> init, TParam param) where T : class
		{
			Helpers.ThrowIfArgumentNull<Func<TParam, T>>(init, "init");
			if (location != null)
			{
				return location;
			}
			return Helpers.InitializeValue<T, TParam>(ref location, init, param);
		}

		// Token: 0x06002D38 RID: 11576 RVA: 0x0009C486 File Offset: 0x0009A686
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static T GetOrInitWithLock<[Nullable(2)] TParam, T>([Nullable(2)] ref T location, object @lock, Func<TParam, T> init, TParam param) where T : class
		{
			Helpers.ThrowIfArgumentNull<Func<TParam, T>>(init, "init");
			if (location != null)
			{
				return location;
			}
			return Helpers.InitializeValueWithLock<T, TParam>(ref location, @lock, init, param);
		}

		// Token: 0x06002D39 RID: 11577 RVA: 0x0009C4B0 File Offset: 0x0009A6B0
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static T GetOrInit<T>([Nullable(2)] ref T location, [Nullable(new byte[] { 0, 1 })] delegate*<T> init) where T : class
		{
			if (location != null)
			{
				return location;
			}
			return Helpers.InitializeValue<T, IntPtr>(ref location, ldftn(TailCallDelegatePtr<T>), (IntPtr)init);
		}

		// Token: 0x06002D3A RID: 11578 RVA: 0x0009C4D8 File Offset: 0x0009A6D8
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static T GetOrInitWithLock<T>([Nullable(2)] ref T location, object @lock, [Nullable(new byte[] { 0, 1 })] delegate*<T> init) where T : class
		{
			if (location != null)
			{
				return location;
			}
			return Helpers.InitializeValueWithLock<T, IntPtr>(ref location, @lock, ldftn(TailCallDelegatePtr<T>), (IntPtr)init);
		}

		// Token: 0x06002D3B RID: 11579 RVA: 0x0009C501 File Offset: 0x0009A701
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static T GetOrInit<T, [Nullable(2)] TParam>([Nullable(2)] ref T location, [Nullable(new byte[] { 0, 1, 1 })] delegate*<TParam, T> init, TParam obj) where T : class
		{
			if (location != null)
			{
				return location;
			}
			return Helpers.InitializeValue<T, TParam>(ref location, init, obj);
		}

		// Token: 0x06002D3C RID: 11580 RVA: 0x0009C51F File Offset: 0x0009A71F
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static T GetOrInitWithLock<T, [Nullable(2)] TParam>([Nullable(2)] ref T location, object @lock, [Nullable(new byte[] { 0, 1, 1 })] delegate*<TParam, T> init, TParam obj) where T : class
		{
			if (location != null)
			{
				return location;
			}
			return Helpers.InitializeValueWithLock<T, TParam>(ref location, @lock, init, obj);
		}

		// Token: 0x06002D3D RID: 11581 RVA: 0x0009C540 File Offset: 0x0009A740
		[MethodImpl(MethodImplOptions.NoInlining)]
		private unsafe static T InitializeValue<T, [Nullable(2)] TParam>([Nullable(2)] ref T location, [Nullable(new byte[] { 0, 1, 1 })] delegate*<TParam, T> init, TParam obj) where T : class
		{
			Interlocked.CompareExchange<T>(ref location, calli(T(TParam), obj, init), default(T));
			return location;
		}

		// Token: 0x06002D3E RID: 11582 RVA: 0x0009C56C File Offset: 0x0009A76C
		[MethodImpl(MethodImplOptions.NoInlining)]
		private static T InitializeValue<T, [Nullable(2)] TParam>([Nullable(2)] ref T location, Func<TParam, T> init, TParam obj) where T : class
		{
			Interlocked.CompareExchange<T>(ref location, init(obj), default(T));
			return location;
		}

		// Token: 0x06002D3F RID: 11583 RVA: 0x0009C598 File Offset: 0x0009A798
		[MethodImpl(MethodImplOptions.NoInlining)]
		private unsafe static T InitializeValueWithLock<T, [Nullable(2)] TParam>([Nullable(2)] ref T location, object @lock, [Nullable(new byte[] { 0, 1, 1 })] delegate*<TParam, T> init, TParam obj) where T : class
		{
			T t;
			lock (@lock)
			{
				if (location != null)
				{
					t = location;
				}
				else
				{
					t = (location = calli(T(TParam), obj, init));
				}
			}
			return t;
		}

		// Token: 0x06002D40 RID: 11584 RVA: 0x0009C5FC File Offset: 0x0009A7FC
		[MethodImpl(MethodImplOptions.NoInlining)]
		private static T InitializeValueWithLock<T, [Nullable(2)] TParam>([Nullable(2)] ref T location, object @lock, Func<TParam, T> init, TParam obj) where T : class
		{
			T t;
			lock (@lock)
			{
				if (location != null)
				{
					t = location;
				}
				else
				{
					t = (location = init(obj));
				}
			}
			return t;
		}

		// Token: 0x06002D41 RID: 11585 RVA: 0x0009C65C File Offset: 0x0009A85C
		[NullableContext(0)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool MaskedSequenceEqual(global::System.ReadOnlySpan<byte> first, global::System.ReadOnlySpan<byte> second, global::System.ReadOnlySpan<byte> mask)
		{
			if (mask.Length < first.Length || mask.Length < second.Length)
			{
				Helpers.ThrowMaskTooShort();
			}
			return first.Length == second.Length && Helpers.MaskedSequenceEqualCore(MemoryMarshal.GetReference<byte>(first), MemoryMarshal.GetReference<byte>(second), MemoryMarshal.GetReference<byte>(mask), (UIntPtr)((IntPtr)first.Length));
		}

		// Token: 0x06002D42 RID: 11586 RVA: 0x0009C6BF File Offset: 0x0009A8BF
		[DoesNotReturn]
		private static void ThrowMaskTooShort()
		{
			throw new ArgumentException("Mask too short", "mask");
		}

		// Token: 0x06002D43 RID: 11587 RVA: 0x0009C6D0 File Offset: 0x0009A8D0
		private unsafe static bool MaskedSequenceEqualCore(ref byte first, ref byte second, ref byte maskBytes, [NativeInteger] UIntPtr length)
		{
			if (!Unsafe.AreSame<byte>(ref first, ref second))
			{
				IntPtr intPtr = (IntPtr)0;
				if (length >= (UIntPtr)((IntPtr)sizeof(UIntPtr)))
				{
					IntPtr intPtr2 = (IntPtr)(length - (UIntPtr)((IntPtr)sizeof(UIntPtr)));
					UIntPtr uintPtr;
					while (intPtr2 > intPtr)
					{
						uintPtr = Unsafe.ReadUnaligned<UIntPtr>(Unsafe.AddByteOffset<byte>(ref maskBytes, intPtr));
						if ((Unsafe.ReadUnaligned<UIntPtr>(Unsafe.AddByteOffset<byte>(ref first, intPtr)) & uintPtr) != (Unsafe.ReadUnaligned<UIntPtr>(Unsafe.AddByteOffset<byte>(ref second, intPtr)) & uintPtr))
						{
							return false;
						}
						intPtr += (IntPtr)sizeof(UIntPtr);
					}
					uintPtr = Unsafe.ReadUnaligned<UIntPtr>(Unsafe.AddByteOffset<byte>(ref maskBytes, intPtr));
					return (Unsafe.ReadUnaligned<UIntPtr>(Unsafe.AddByteOffset<byte>(ref first, intPtr2)) & uintPtr) == (Unsafe.ReadUnaligned<UIntPtr>(Unsafe.AddByteOffset<byte>(ref second, intPtr2)) & uintPtr);
				}
				while (length > (UIntPtr)intPtr)
				{
					byte b = *Unsafe.AddByteOffset<byte>(ref maskBytes, intPtr);
					if ((*Unsafe.AddByteOffset<byte>(ref first, intPtr) & b) != (*Unsafe.AddByteOffset<byte>(ref second, intPtr) & b))
					{
						return false;
					}
					intPtr += (IntPtr)1;
				}
				return true;
			}
			return true;
		}

		// Token: 0x06002D44 RID: 11588 RVA: 0x0009C798 File Offset: 0x0009A998
		public static byte[] ReadAllBytes(string path)
		{
			byte[] array;
			using (FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 1))
			{
				long length = fileStream.Length;
				if (length > 2147483647L)
				{
					throw new IOException("File is too long (more than 2GB)");
				}
				if (length == 0L)
				{
					array = Helpers.ReadAllBytesUnknownLength(fileStream);
				}
				else
				{
					int num = 0;
					int i = (int)length;
					byte[] array2 = new byte[i];
					while (i > 0)
					{
						int num2 = fileStream.Read(array2, num, i);
						if (num2 == 0)
						{
							throw new IOException("Unexpected end of stream");
						}
						num += num2;
						i -= num2;
					}
					array = array2;
				}
			}
			return array;
		}

		// Token: 0x06002D45 RID: 11589 RVA: 0x0009C834 File Offset: 0x0009AA34
		private static byte[] ReadAllBytesUnknownLength(FileStream fs)
		{
			byte[] array = ArrayPool<byte>.Shared.Rent(256);
			byte[] array3;
			try
			{
				int num = 0;
				for (;;)
				{
					if (num == array.Length)
					{
						uint num2 = (uint)(array.Length * 2);
						if ((ulong)num2 > (ulong)((long)ArrayEx.MaxLength))
						{
							num2 = (uint)Math.Max(ArrayEx.MaxLength, array.Length + 1);
						}
						byte[] array2 = ArrayPool<byte>.Shared.Rent((int)num2);
						Array.Copy(array, array2, array.Length);
						if (array != null)
						{
							ArrayPool<byte>.Shared.Return(array, false);
						}
						array = array2;
					}
					int num3 = fs.Read(array, num, array.Length - num);
					if (num3 == 0)
					{
						break;
					}
					num += num3;
				}
				array3 = array.AsSpan<byte>(0, num).ToArray();
			}
			finally
			{
				if (array != null)
				{
					ArrayPool<byte>.Shared.Return(array, false);
				}
			}
			return array3;
		}

		// Token: 0x0200089E RID: 2206
		[NullableContext(0)]
		private static class FuncInvokeHolder<[Nullable(2)] T>
		{
			// Token: 0x04003A70 RID: 14960
			[Nullable(1)]
			public static readonly Func<Func<T>, T> InvokeFunc = (Func<T> f) => f();
		}
	}
}
