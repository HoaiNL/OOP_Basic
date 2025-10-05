class Student
{
    private string Name;
    private int Age;

    public string name
    {
        get => Name;
        set => Name = (value ?? "").Trim();
    }

    public int age
    {
        get => Age;
        set
        {
            if (value > 0) Age = value;
            else Console.WriteLine("Error!!!");

        }
    }

    public void NhapTen(string a)
    {
        this.name = a;
    }

    public void NhapTuoi(int b)
    {
        this.age = b;
    }

    public string hienthiTen()
    {
        return this.name;
    }

    public int hienthiTuoi()
    {
        return this.age;
    }
}
