public class main
{
    public static void Main(String[] args)
    {
        Student a = new Student();
        a.NhapTen(" Hoai ");
        a.NhapTuoi(20);

        Console.WriteLine("Ten:" + a.hienthiTen());
        Console.WriteLine("Tuoi: " + a.hienthiTuoi());
    }
}