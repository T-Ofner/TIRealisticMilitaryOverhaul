using System;
using UnityEngine;

namespace TMPro.Examples
{
	// Token: 0x020004FA RID: 1274
	public class ObjectSpin : MonoBehaviour
	{
		// Token: 0x06001F86 RID: 8070 RVA: 0x000A3D78 File Offset: 0x000A1F78
		private void Awake()
		{
			this.m_transform = base.transform;
			this.m_initial_Rotation = this.m_transform.rotation.eulerAngles;
			this.m_initial_Position = this.m_transform.position;
			Light component = base.GetComponent<Light>();
			this.m_lightColor = ((component != null) ? component.color : Color.black);
		}

		// Token: 0x06001F87 RID: 8071 RVA: 0x000A3DE4 File Offset: 0x000A1FE4
		private void Update()
		{
			if (this.Motion == ObjectSpin.MotionType.Rotation)
			{
				this.m_transform.Rotate(0f, this.SpinSpeed * Time.deltaTime, 0f);
				return;
			}
			if (this.Motion == ObjectSpin.MotionType.BackAndForth)
			{
				this.m_time += this.SpinSpeed * Time.deltaTime;
				this.m_transform.rotation = Quaternion.Euler(this.m_initial_Rotation.x, Mathf.Sin(this.m_time) * (float)this.RotationRange + this.m_initial_Rotation.y, this.m_initial_Rotation.z);
				return;
			}
			this.m_time += this.SpinSpeed * Time.deltaTime;
			float num = 15f * Mathf.Cos(this.m_time * 0.95f);
			float num2 = 10f;
			float num3 = 0f;
			this.m_transform.position = this.m_initial_Position + new Vector3(num, num3, num2);
			this.m_prevPOS = this.m_transform.position;
			this.frames++;
		}

		// Token: 0x040017F3 RID: 6131
		public float SpinSpeed = 5f;

		// Token: 0x040017F4 RID: 6132
		public int RotationRange = 15;

		// Token: 0x040017F5 RID: 6133
		private Transform m_transform;

		// Token: 0x040017F6 RID: 6134
		private float m_time;

		// Token: 0x040017F7 RID: 6135
		private Vector3 m_prevPOS;

		// Token: 0x040017F8 RID: 6136
		private Vector3 m_initial_Rotation;

		// Token: 0x040017F9 RID: 6137
		private Vector3 m_initial_Position;

		// Token: 0x040017FA RID: 6138
		private Color32 m_lightColor;

		// Token: 0x040017FB RID: 6139
		private int frames;

		// Token: 0x040017FC RID: 6140
		public ObjectSpin.MotionType Motion;

		// Token: 0x02000C6A RID: 3178
		public enum MotionType
		{
			// Token: 0x04004DD2 RID: 19922
			Rotation,
			// Token: 0x04004DD3 RID: 19923
			BackAndForth,
			// Token: 0x04004DD4 RID: 19924
			Translation
		}
	}
}
