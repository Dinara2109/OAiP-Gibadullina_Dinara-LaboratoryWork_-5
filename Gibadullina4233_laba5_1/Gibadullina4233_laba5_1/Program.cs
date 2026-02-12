using System;

class Salary
{
	public int first;
	public int second;
	public int daysInMonth;

	public Salary(int salary, int workedDays, int daysInMonth)
	{
		first = salary;
		second = workedDays;
		this.daysInMonth = daysInMonth;
	}

	public double summa()
	{
		return first / daysInMonth * second;
	}
}

class Programm
{
	static void Main()
	{
		Salary salary = new Salary(50000, 30, 15);
		Console.WriteLine($"Начисление заработной платы: {salary.first / salary.daysInMonth * salary.second}");
	}
}