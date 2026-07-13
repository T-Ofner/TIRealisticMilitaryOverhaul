using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020007CC RID: 1996
	public struct GameStateID : IEquatable<GameStateID>, IEquatable<GameStateID?>, IEquatable<int>, IComparable<GameStateID>
	{
		// Token: 0x06004793 RID: 18323 RVA: 0x001D9198 File Offset: 0x001D7398
		public GameStateID(int value)
		{
			this.value = value;
		}

		// Token: 0x06004794 RID: 18324 RVA: 0x001D91A1 File Offset: 0x001D73A1
		public override int GetHashCode()
		{
			return this.value.GetHashCode();
		}

		// Token: 0x06004795 RID: 18325 RVA: 0x001D91AE File Offset: 0x001D73AE
		public TIGameState GetState()
		{
			return GameStateManager.FindGameState<TIGameState>(this, true);
		}

		// Token: 0x06004796 RID: 18326 RVA: 0x001D91BC File Offset: 0x001D73BC
		public T GetState<T>(bool allowChild = false) where T : TIGameState
		{
			if (this.value == 0)
			{
				throw new InvalidOperationException("Cannot get GameState for ID 0. Use TryGetState instead.");
			}
			T t = GameStateManager.FindGameState<T>(this, allowChild);
			if (t == null)
			{
				throw new GameStateNotFound(this.value, typeof(T));
			}
			return t;
		}

		// Token: 0x06004797 RID: 18327 RVA: 0x001D9211 File Offset: 0x001D7411
		public bool TryGetState<T>(out T state, bool allowChild = false) where T : TIGameState
		{
			state = GameStateManager.FindGameState<T>(this, allowChild);
			return state != null;
		}

		// Token: 0x06004798 RID: 18328 RVA: 0x001D9236 File Offset: 0x001D7436
		public bool Equals(GameStateID other)
		{
			return this.value.Equals(other.value);
		}

		// Token: 0x06004799 RID: 18329 RVA: 0x001D9249 File Offset: 0x001D7449
		public bool Equals(GameStateID? other)
		{
			return other != null && this.value.Equals(other.Value.value);
		}

		// Token: 0x0600479A RID: 18330 RVA: 0x001D926D File Offset: 0x001D746D
		public bool Equals(int otherValue)
		{
			return this.value == otherValue;
		}

		// Token: 0x0600479B RID: 18331 RVA: 0x001D9278 File Offset: 0x001D7478
		public override bool Equals(object obj)
		{
			return false;
		}

		// Token: 0x0600479C RID: 18332 RVA: 0x001D927B File Offset: 0x001D747B
		public int CompareTo(GameStateID other)
		{
			return this.value.CompareTo(other.value);
		}

		// Token: 0x0600479D RID: 18333 RVA: 0x001D928E File Offset: 0x001D748E
		public override string ToString()
		{
			return this.value.ToString();
		}

		// Token: 0x0600479E RID: 18334 RVA: 0x001D929B File Offset: 0x001D749B
		public static bool operator ==(GameStateID lhs, GameStateID rhs)
		{
			return lhs.Equals(rhs);
		}

		// Token: 0x0600479F RID: 18335 RVA: 0x001D92A5 File Offset: 0x001D74A5
		public static bool operator ==(GameStateID lhs, GameStateID? rhs)
		{
			return lhs.Equals(rhs);
		}

		// Token: 0x060047A0 RID: 18336 RVA: 0x001D92AF File Offset: 0x001D74AF
		public static bool operator ==(GameStateID lhs, int rhs)
		{
			return lhs.value == rhs;
		}

		// Token: 0x060047A1 RID: 18337 RVA: 0x001D92BA File Offset: 0x001D74BA
		public static bool operator !=(GameStateID lhs, GameStateID rhs)
		{
			return !lhs.Equals(rhs);
		}

		// Token: 0x060047A2 RID: 18338 RVA: 0x001D92C7 File Offset: 0x001D74C7
		public static bool operator !=(GameStateID lhs, GameStateID? rhs)
		{
			return !lhs.Equals(rhs);
		}

		// Token: 0x060047A3 RID: 18339 RVA: 0x001D92D4 File Offset: 0x001D74D4
		public static bool operator !=(GameStateID lhs, int rhs)
		{
			return lhs.value != rhs;
		}

		// Token: 0x060047A4 RID: 18340 RVA: 0x001D92E2 File Offset: 0x001D74E2
		public static bool operator <(GameStateID lhs, GameStateID rhs)
		{
			return lhs.value < rhs.value;
		}

		// Token: 0x060047A5 RID: 18341 RVA: 0x001D92F2 File Offset: 0x001D74F2
		public static bool operator >(GameStateID lhs, GameStateID rhs)
		{
			return lhs.value > rhs.value;
		}

		// Token: 0x060047A6 RID: 18342 RVA: 0x001D9302 File Offset: 0x001D7502
		public static int operator +(GameStateID lhs, int rhs)
		{
			return lhs.value + rhs;
		}

		// Token: 0x060047A7 RID: 18343 RVA: 0x001D930C File Offset: 0x001D750C
		public static GameStateID operator ++(GameStateID id)
		{
			return new GameStateID(id.value + 1);
		}

		// Token: 0x060047A8 RID: 18344 RVA: 0x001D931B File Offset: 0x001D751B
		public static explicit operator int(GameStateID id)
		{
			return id.value;
		}

		// Token: 0x060047A9 RID: 18345 RVA: 0x001D9323 File Offset: 0x001D7523
		public static implicit operator GameStateID(int newValue)
		{
			return new GameStateID(newValue);
		}

		// Token: 0x04002925 RID: 10533
		[SerializeField]
		private int value;
	}
}
