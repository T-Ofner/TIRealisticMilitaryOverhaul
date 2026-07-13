using System;

namespace UnityEngine.Playables
{
	// Token: 0x020003FE RID: 1022
	public static class PlayableExtensions
	{
		// Token: 0x060022C4 RID: 8900 RVA: 0x0003A70C File Offset: 0x0003890C
		public static bool IsNull<U>(this U playable) where U : struct, IPlayable
		{
			return playable.GetHandle().IsNull();
		}

		// Token: 0x060022C5 RID: 8901 RVA: 0x0003A734 File Offset: 0x00038934
		public static bool IsValid<U>(this U playable) where U : struct, IPlayable
		{
			return playable.GetHandle().IsValid();
		}

		// Token: 0x060022C6 RID: 8902 RVA: 0x0003A75C File Offset: 0x0003895C
		public static void Destroy<U>(this U playable) where U : struct, IPlayable
		{
			playable.GetHandle().Destroy();
		}

		// Token: 0x060022C7 RID: 8903 RVA: 0x0003A780 File Offset: 0x00038980
		public static PlayableGraph GetGraph<U>(this U playable) where U : struct, IPlayable
		{
			return playable.GetHandle().GetGraph();
		}

		// Token: 0x060022C8 RID: 8904 RVA: 0x0003A7A8 File Offset: 0x000389A8
		[Obsolete("SetPlayState() has been deprecated. Use Play(), Pause() or SetDelay() instead", false)]
		public static void SetPlayState<U>(this U playable, PlayState value) where U : struct, IPlayable
		{
			bool flag = value == PlayState.Delayed;
			if (flag)
			{
				throw new ArgumentException("Can't set Delayed: use SetDelay() instead");
			}
			if (value != PlayState.Paused)
			{
				if (value == PlayState.Playing)
				{
					playable.GetHandle().Play();
				}
			}
			else
			{
				playable.GetHandle().Pause();
			}
		}

		// Token: 0x060022C9 RID: 8905 RVA: 0x0003A808 File Offset: 0x00038A08
		public static PlayState GetPlayState<U>(this U playable) where U : struct, IPlayable
		{
			return playable.GetHandle().GetPlayState();
		}

		// Token: 0x060022CA RID: 8906 RVA: 0x0003A830 File Offset: 0x00038A30
		public static void Play<U>(this U playable) where U : struct, IPlayable
		{
			playable.GetHandle().Play();
		}

		// Token: 0x060022CB RID: 8907 RVA: 0x0003A854 File Offset: 0x00038A54
		public static void Pause<U>(this U playable) where U : struct, IPlayable
		{
			playable.GetHandle().Pause();
		}

		// Token: 0x060022CC RID: 8908 RVA: 0x0003A878 File Offset: 0x00038A78
		public static void SetSpeed<U>(this U playable, double value) where U : struct, IPlayable
		{
			playable.GetHandle().SetSpeed(value);
		}

		// Token: 0x060022CD RID: 8909 RVA: 0x0003A8A0 File Offset: 0x00038AA0
		public static double GetSpeed<U>(this U playable) where U : struct, IPlayable
		{
			return playable.GetHandle().GetSpeed();
		}

		// Token: 0x060022CE RID: 8910 RVA: 0x0003A8C8 File Offset: 0x00038AC8
		public static void SetDuration<U>(this U playable, double value) where U : struct, IPlayable
		{
			playable.GetHandle().SetDuration(value);
		}

		// Token: 0x060022CF RID: 8911 RVA: 0x0003A8F0 File Offset: 0x00038AF0
		public static double GetDuration<U>(this U playable) where U : struct, IPlayable
		{
			return playable.GetHandle().GetDuration();
		}

		// Token: 0x060022D0 RID: 8912 RVA: 0x0003A918 File Offset: 0x00038B18
		public static void SetTime<U>(this U playable, double value) where U : struct, IPlayable
		{
			playable.GetHandle().SetTime(value);
		}

		// Token: 0x060022D1 RID: 8913 RVA: 0x0003A940 File Offset: 0x00038B40
		public static double GetTime<U>(this U playable) where U : struct, IPlayable
		{
			return playable.GetHandle().GetTime();
		}

		// Token: 0x060022D2 RID: 8914 RVA: 0x0003A968 File Offset: 0x00038B68
		public static double GetPreviousTime<U>(this U playable) where U : struct, IPlayable
		{
			return playable.GetHandle().GetPreviousTime();
		}

		// Token: 0x060022D3 RID: 8915 RVA: 0x0003A990 File Offset: 0x00038B90
		public static void SetDone<U>(this U playable, bool value) where U : struct, IPlayable
		{
			playable.GetHandle().SetDone(value);
		}

		// Token: 0x060022D4 RID: 8916 RVA: 0x0003A9B8 File Offset: 0x00038BB8
		public static bool IsDone<U>(this U playable) where U : struct, IPlayable
		{
			return playable.GetHandle().IsDone();
		}

		// Token: 0x060022D5 RID: 8917 RVA: 0x0003A9E0 File Offset: 0x00038BE0
		public static void SetPropagateSetTime<U>(this U playable, bool value) where U : struct, IPlayable
		{
			playable.GetHandle().SetPropagateSetTime(value);
		}

		// Token: 0x060022D6 RID: 8918 RVA: 0x0003AA08 File Offset: 0x00038C08
		public static bool GetPropagateSetTime<U>(this U playable) where U : struct, IPlayable
		{
			return playable.GetHandle().GetPropagateSetTime();
		}

		// Token: 0x060022D7 RID: 8919 RVA: 0x0003AA30 File Offset: 0x00038C30
		public static bool CanChangeInputs<U>(this U playable) where U : struct, IPlayable
		{
			return playable.GetHandle().CanChangeInputs();
		}

		// Token: 0x060022D8 RID: 8920 RVA: 0x0003AA58 File Offset: 0x00038C58
		public static bool CanSetWeights<U>(this U playable) where U : struct, IPlayable
		{
			return playable.GetHandle().CanSetWeights();
		}

		// Token: 0x060022D9 RID: 8921 RVA: 0x0003AA80 File Offset: 0x00038C80
		public static bool CanDestroy<U>(this U playable) where U : struct, IPlayable
		{
			return playable.GetHandle().CanDestroy();
		}

		// Token: 0x060022DA RID: 8922 RVA: 0x0003AAA8 File Offset: 0x00038CA8
		public static void SetInputCount<U>(this U playable, int value) where U : struct, IPlayable
		{
			playable.GetHandle().SetInputCount(value);
		}

		// Token: 0x060022DB RID: 8923 RVA: 0x0003AAD0 File Offset: 0x00038CD0
		public static int GetInputCount<U>(this U playable) where U : struct, IPlayable
		{
			return playable.GetHandle().GetInputCount();
		}

		// Token: 0x060022DC RID: 8924 RVA: 0x0003AAF8 File Offset: 0x00038CF8
		public static void SetOutputCount<U>(this U playable, int value) where U : struct, IPlayable
		{
			playable.GetHandle().SetOutputCount(value);
		}

		// Token: 0x060022DD RID: 8925 RVA: 0x0003AB20 File Offset: 0x00038D20
		public static int GetOutputCount<U>(this U playable) where U : struct, IPlayable
		{
			return playable.GetHandle().GetOutputCount();
		}

		// Token: 0x060022DE RID: 8926 RVA: 0x0003AB48 File Offset: 0x00038D48
		public static Playable GetInput<U>(this U playable, int inputPort) where U : struct, IPlayable
		{
			return playable.GetHandle().GetInput(inputPort);
		}

		// Token: 0x060022DF RID: 8927 RVA: 0x0003AB70 File Offset: 0x00038D70
		public static Playable GetOutput<U>(this U playable, int outputPort) where U : struct, IPlayable
		{
			return playable.GetHandle().GetOutput(outputPort);
		}

		// Token: 0x060022E0 RID: 8928 RVA: 0x0003AB98 File Offset: 0x00038D98
		public static void SetInputWeight<U>(this U playable, int inputIndex, float weight) where U : struct, IPlayable
		{
			playable.GetHandle().SetInputWeight(inputIndex, weight);
		}

		// Token: 0x060022E1 RID: 8929 RVA: 0x0003ABC0 File Offset: 0x00038DC0
		public static void SetInputWeight<U, V>(this U playable, V input, float weight) where U : struct, IPlayable where V : struct, IPlayable
		{
			playable.GetHandle().SetInputWeight(input.GetHandle(), weight);
		}

		// Token: 0x060022E2 RID: 8930 RVA: 0x0003ABF4 File Offset: 0x00038DF4
		public static float GetInputWeight<U>(this U playable, int inputIndex) where U : struct, IPlayable
		{
			return playable.GetHandle().GetInputWeight(inputIndex);
		}

		// Token: 0x060022E3 RID: 8931 RVA: 0x0003AC1C File Offset: 0x00038E1C
		public static void ConnectInput<U, V>(this U playable, int inputIndex, V sourcePlayable, int sourceOutputIndex) where U : struct, IPlayable where V : struct, IPlayable
		{
			playable.ConnectInput(inputIndex, sourcePlayable, sourceOutputIndex, 0f);
		}

		// Token: 0x060022E4 RID: 8932 RVA: 0x0003AC30 File Offset: 0x00038E30
		public static void ConnectInput<U, V>(this U playable, int inputIndex, V sourcePlayable, int sourceOutputIndex, float weight) where U : struct, IPlayable where V : struct, IPlayable
		{
			playable.GetGraph<U>().Connect<V, U>(sourcePlayable, sourceOutputIndex, playable, inputIndex);
			playable.SetInputWeight(inputIndex, weight);
		}

		// Token: 0x060022E5 RID: 8933 RVA: 0x0003AC5C File Offset: 0x00038E5C
		public static void DisconnectInput<U>(this U playable, int inputPort) where U : struct, IPlayable
		{
			playable.GetGraph<U>().Disconnect<U>(playable, inputPort);
		}

		// Token: 0x060022E6 RID: 8934 RVA: 0x0003AC7C File Offset: 0x00038E7C
		public static int AddInput<U, V>(this U playable, V sourcePlayable, int sourceOutputIndex, float weight = 0f) where U : struct, IPlayable where V : struct, IPlayable
		{
			int inputCount = playable.GetInputCount<U>();
			playable.SetInputCount(inputCount + 1);
			playable.ConnectInput(inputCount, sourcePlayable, sourceOutputIndex, weight);
			return inputCount;
		}

		// Token: 0x060022E7 RID: 8935 RVA: 0x0003ACAC File Offset: 0x00038EAC
		[Obsolete("SetDelay is obsolete; use a custom ScriptPlayable to implement this feature", false)]
		public static void SetDelay<U>(this U playable, double delay) where U : struct, IPlayable
		{
			playable.GetHandle().SetDelay(delay);
		}

		// Token: 0x060022E8 RID: 8936 RVA: 0x0003ACD4 File Offset: 0x00038ED4
		[Obsolete("GetDelay is obsolete; use a custom ScriptPlayable to implement this feature", false)]
		public static double GetDelay<U>(this U playable) where U : struct, IPlayable
		{
			return playable.GetHandle().GetDelay();
		}

		// Token: 0x060022E9 RID: 8937 RVA: 0x0003ACFC File Offset: 0x00038EFC
		[Obsolete("IsDelayed is obsolete; use a custom ScriptPlayable to implement this feature", false)]
		public static bool IsDelayed<U>(this U playable) where U : struct, IPlayable
		{
			return playable.GetHandle().IsDelayed();
		}

		// Token: 0x060022EA RID: 8938 RVA: 0x0003AD24 File Offset: 0x00038F24
		public static void SetLeadTime<U>(this U playable, float value) where U : struct, IPlayable
		{
			playable.GetHandle().SetLeadTime(value);
		}

		// Token: 0x060022EB RID: 8939 RVA: 0x0003AD4C File Offset: 0x00038F4C
		public static float GetLeadTime<U>(this U playable) where U : struct, IPlayable
		{
			return playable.GetHandle().GetLeadTime();
		}

		// Token: 0x060022EC RID: 8940 RVA: 0x0003AD74 File Offset: 0x00038F74
		public static PlayableTraversalMode GetTraversalMode<U>(this U playable) where U : struct, IPlayable
		{
			return playable.GetHandle().GetTraversalMode();
		}

		// Token: 0x060022ED RID: 8941 RVA: 0x0003AD9C File Offset: 0x00038F9C
		public static void SetTraversalMode<U>(this U playable, PlayableTraversalMode mode) where U : struct, IPlayable
		{
			playable.GetHandle().SetTraversalMode(mode);
		}

		// Token: 0x060022EE RID: 8942 RVA: 0x0003ADC4 File Offset: 0x00038FC4
		internal static DirectorWrapMode GetTimeWrapMode<U>(this U playable) where U : struct, IPlayable
		{
			return playable.GetHandle().GetTimeWrapMode();
		}

		// Token: 0x060022EF RID: 8943 RVA: 0x0003ADEC File Offset: 0x00038FEC
		internal static void SetTimeWrapMode<U>(this U playable, DirectorWrapMode value) where U : struct, IPlayable
		{
			playable.GetHandle().SetTimeWrapMode(value);
		}
	}
}
