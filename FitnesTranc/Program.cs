namespace FitnesTranc
{
    internal class Program
    {
        static void Main(string[] args)
        {
            FitnessTracker_ basic= new FitnessTracker_("BasicFit", 24);
            basic .AddUser("Murad");
            basic.AddUser("Aysel");
            basic .AddUser("Kamran");
            basic. TrackSteps(50000);
            basic. TrackSteps(60000);
            basic.TrackSteps(30000);
            Console.WriteLine("-----");
            Console.WriteLine($"numbersofUsers,TrackSteps");



            FitTrackPro pro = new FitTrackPro("ProFit", 48);
            pro.AddUser("Elvin");
            pro.AddUser("Nigar");
            pro.AddUser("Tural");
            pro.AddUser("Leyla");
            pro.TrackSteps(80000);
            pro.TrackSteps(120000);
            pro.TrackSteps(50000);
            pro.TrackSteps(30000);

        }
    }
}
