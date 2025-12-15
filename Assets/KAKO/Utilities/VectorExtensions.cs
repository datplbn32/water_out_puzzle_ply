using DatdevUlts.Ults;
using UnityEngine;

namespace Kako.Utilities
{
	public static class VectorExtensions
	{
		public static Vector3 GetProjectionPoint(Vector3 position, Transform plane)
		{
			return GetProjectionPoint(position, plane.position, plane.forward);
		}

		public static Vector3 GetProjectionPoint(Vector3 position, Vector3 planeCenter, Vector3 planeNormal)
		{
			Plane plane = new Plane(planeNormal, planeCenter);
			return TransformUlts.ClosestPointOnPlane(plane, position);
		}
		public static Bounds GetBounds(Vector3[] positions)
		{
			Bounds positionBounds = new Bounds(positions[0], Vector3.zero);

			for (int i = 1; i < positions.Length; i++)
			{
				positionBounds.Encapsulate(positions[i]);
			}

			return positionBounds;
		}

		public static Vector3 GetAbsolute(Vector3 vector)
		{
			return new Vector3(Mathf.Abs(vector.x), Mathf.Abs(vector.y), Mathf.Abs(vector.z));
		}

		public static Vector2 GetAbsolute(Vector2 vector)
		{
			return new Vector2(Mathf.Abs(vector.x), Mathf.Abs(vector.y));
		}
	}
}