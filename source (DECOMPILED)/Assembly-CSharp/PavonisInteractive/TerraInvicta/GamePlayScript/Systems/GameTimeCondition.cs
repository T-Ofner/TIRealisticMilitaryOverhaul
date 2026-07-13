using System;

namespace PavonisInteractive.TerraInvicta.GamePlayScript.Systems
{
	// Token: 0x02000A01 RID: 2561
	public class GameTimeCondition
	{
		// Token: 0x06006366 RID: 25446 RVA: 0x002E78EA File Offset: 0x002E5AEA
		public static GameTimeCondition Daily0000(DateTime now)
		{
			return new GameTimeCondition(GameTimeCondition.Condition.Daily0000, now);
		}

		// Token: 0x06006367 RID: 25447 RVA: 0x002E78F3 File Offset: 0x002E5AF3
		public static GameTimeCondition Daily0300(DateTime now)
		{
			return new GameTimeCondition(GameTimeCondition.Condition.Daily0300, now);
		}

		// Token: 0x06006368 RID: 25448 RVA: 0x002E78FC File Offset: 0x002E5AFC
		public static GameTimeCondition Daily0600(DateTime now)
		{
			return new GameTimeCondition(GameTimeCondition.Condition.Daily0600, now);
		}

		// Token: 0x06006369 RID: 25449 RVA: 0x002E7905 File Offset: 0x002E5B05
		public static GameTimeCondition Daily0900(DateTime now)
		{
			return new GameTimeCondition(GameTimeCondition.Condition.Daily0900, now);
		}

		// Token: 0x0600636A RID: 25450 RVA: 0x002E790E File Offset: 0x002E5B0E
		public static GameTimeCondition Daily1030(DateTime now)
		{
			return new GameTimeCondition(GameTimeCondition.Condition.Daily1030, now);
		}

		// Token: 0x0600636B RID: 25451 RVA: 0x002E7917 File Offset: 0x002E5B17
		public static GameTimeCondition Daily1200(DateTime now)
		{
			return new GameTimeCondition(GameTimeCondition.Condition.Daily1200, now);
		}

		// Token: 0x0600636C RID: 25452 RVA: 0x002E7920 File Offset: 0x002E5B20
		public static GameTimeCondition Daily1500(DateTime now)
		{
			return new GameTimeCondition(GameTimeCondition.Condition.Daily1500, now);
		}

		// Token: 0x0600636D RID: 25453 RVA: 0x002E7929 File Offset: 0x002E5B29
		public static GameTimeCondition Daily1800(DateTime now)
		{
			return new GameTimeCondition(GameTimeCondition.Condition.Daily1800, now);
		}

		// Token: 0x0600636E RID: 25454 RVA: 0x002E7932 File Offset: 0x002E5B32
		public static GameTimeCondition Daily2100(DateTime now)
		{
			return new GameTimeCondition(GameTimeCondition.Condition.Daily2100, now);
		}

		// Token: 0x0600636F RID: 25455 RVA: 0x002E793B File Offset: 0x002E5B3B
		public static GameTimeCondition Daily2300(DateTime now)
		{
			return new GameTimeCondition(GameTimeCondition.Condition.Daily2300, now);
		}

		// Token: 0x06006370 RID: 25456 RVA: 0x002E7945 File Offset: 0x002E5B45
		public static GameTimeCondition Monthly(DateTime now)
		{
			return new GameTimeCondition(GameTimeCondition.Condition.Monthly, now);
		}

		// Token: 0x06006371 RID: 25457 RVA: 0x002E794F File Offset: 0x002E5B4F
		public static GameTimeCondition MidMonthly(DateTime now)
		{
			return new GameTimeCondition(GameTimeCondition.Condition.MidMonthly, now);
		}

		// Token: 0x06006372 RID: 25458 RVA: 0x002E795C File Offset: 0x002E5B5C
		private GameTimeCondition(GameTimeCondition.Condition condition, DateTime now)
		{
			this.condition = condition;
			switch (condition)
			{
			case GameTimeCondition.Condition.Daily0000:
				this.nextUpdate = new DateTime(now.Year, now.Month, now.Day, 0, 0, 0);
				break;
			case GameTimeCondition.Condition.Daily0300:
				this.nextUpdate = new DateTime(now.Year, now.Month, now.Day, 3, 0, 0);
				break;
			case GameTimeCondition.Condition.Daily0600:
				this.nextUpdate = new DateTime(now.Year, now.Month, now.Day, 6, 0, 0);
				break;
			case GameTimeCondition.Condition.Daily0900:
				this.nextUpdate = new DateTime(now.Year, now.Month, now.Day, 9, 0, 0);
				break;
			case GameTimeCondition.Condition.Daily1030:
				this.nextUpdate = new DateTime(now.Year, now.Month, now.Day, 10, 30, 0);
				break;
			case GameTimeCondition.Condition.Daily1200:
				this.nextUpdate = new DateTime(now.Year, now.Month, now.Day, 12, 0, 0);
				break;
			case GameTimeCondition.Condition.Daily1500:
				this.nextUpdate = new DateTime(now.Year, now.Month, now.Day, 15, 0, 0);
				break;
			case GameTimeCondition.Condition.Daily1800:
				this.nextUpdate = new DateTime(now.Year, now.Month, now.Day, 18, 0, 0);
				break;
			case GameTimeCondition.Condition.Daily2100:
				this.nextUpdate = new DateTime(now.Year, now.Month, now.Day, 21, 0, 0);
				break;
			case GameTimeCondition.Condition.Daily2300:
				this.nextUpdate = new DateTime(now.Year, now.Month, now.Day, 23, 0, 0);
				break;
			case GameTimeCondition.Condition.Monthly:
				this.nextUpdate = new DateTime(now.Year, now.Month, 1);
				break;
			case GameTimeCondition.Condition.MidMonthly:
				this.nextUpdate = new DateTime(now.Year, now.Month, 15);
				break;
			}
			this.Satisfied(now);
		}

		// Token: 0x06006373 RID: 25459 RVA: 0x002E7B84 File Offset: 0x002E5D84
		public bool Satisfied(DateTime now)
		{
			if (!(now > this.nextUpdate))
			{
				return false;
			}
			GameTimeCondition.Condition condition = this.condition;
			if (condition <= GameTimeCondition.Condition.Daily2300)
			{
				this.nextUpdate = this.nextUpdate.AddDays(1.0);
				return true;
			}
			if (condition - GameTimeCondition.Condition.Monthly > 1)
			{
				throw new Exception("unhandled SimTime Condition");
			}
			this.nextUpdate = this.nextUpdate.AddMonths(1);
			return true;
		}

		// Token: 0x04004612 RID: 17938
		private GameTimeCondition.Condition condition;

		// Token: 0x04004613 RID: 17939
		private DateTime nextUpdate;

		// Token: 0x04004614 RID: 17940
		public const int MIDMONTHDAY = 15;

		// Token: 0x02001396 RID: 5014
		private enum Condition
		{
			// Token: 0x04007160 RID: 29024
			Daily0000,
			// Token: 0x04007161 RID: 29025
			Daily0300,
			// Token: 0x04007162 RID: 29026
			Daily0600,
			// Token: 0x04007163 RID: 29027
			Daily0900,
			// Token: 0x04007164 RID: 29028
			Daily1030,
			// Token: 0x04007165 RID: 29029
			Daily1200,
			// Token: 0x04007166 RID: 29030
			Daily1500,
			// Token: 0x04007167 RID: 29031
			Daily1800,
			// Token: 0x04007168 RID: 29032
			Daily2100,
			// Token: 0x04007169 RID: 29033
			Daily2300,
			// Token: 0x0400716A RID: 29034
			Monthly,
			// Token: 0x0400716B RID: 29035
			MidMonthly
		}
	}
}
