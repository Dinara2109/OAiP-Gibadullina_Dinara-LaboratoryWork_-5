using System;

public class Vector3D : IEquatable<Vector3D>
{
	public double X { get; }
	public double Y { get; }
	public double Z { get; }

	public Vector3D(double x, double y, double z) => (X, Y, Z) = (x, y, z);

	public double Length => Math.Sqrt(X * X + Y * Y + Z * Z);

	public static Vector3D operator +(Vector3D a, Vector3D b) => new Vector3D(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
	public static Vector3D operator -(Vector3D a, Vector3D b) => new Vector3D(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
	public static Vector3D operator *(Vector3D v, double s) => new Vector3D(v.X * s, v.Y * s, v.Z * s);
	public static Vector3D operator *(double s, Vector3D v) => v * s;

	public static double operator *(Vector3D a, Vector3D b) => a.X * b.X + a.Y * b.Y + a.Z * b.Z;

	public static bool operator ==(Vector3D a, Vector3D b) => a?.X == b?.X && a?.Y == b?.Y && a?.Z == b?.Z;
	public static bool operator !=(Vector3D a, Vector3D b) => !(a == b);

	public static bool operator <(Vector3D a, Vector3D b) => a?.Length < b?.Length;
	public static bool operator >(Vector3D a, Vector3D b) => a?.Length > b?.Length;
	public static bool operator <=(Vector3D a, Vector3D b) => a?.Length <= b?.Length;
	public static bool operator >=(Vector3D a, Vector3D b) => a?.Length >= b?.Length;

	public bool Equals(Vector3D other) => this == other;
	public override bool Equals(object obj) => obj is Vector3D v && this == v;
	public override int GetHashCode() => X.GetHashCode() ^ Y.GetHashCode() ^ Z.GetHashCode();
	public override string ToString() => $"({X}, {Y}, {Z})";
}

class Program
{
	static void Main()
	{
		var v1 = new Vector3D(1, 2, 3);
		var v2 = new Vector3D(4, 5, 6);

		Console.WriteLine($"v1 = {v1}, Длина: {v1.Length:F2}");
		Console.WriteLine($"v2 = {v2}, Длина: {v2.Length:F2}");
		Console.WriteLine($"v1 + v2 = {v1 + v2}");
		Console.WriteLine($"v1 - v2 = {v1 - v2}");
		Console.WriteLine($"v1 * 2 = {v1 * 2}");
		Console.WriteLine($"v1 * v2 = {v1 * v2}");
		Console.WriteLine($"v1 == v2: {v1 == v2}");
		Console.WriteLine($"v1 < v2: {v1 < v2}");
		Console.WriteLine($"v1 > v2: {v1 > v2}");
	}
}