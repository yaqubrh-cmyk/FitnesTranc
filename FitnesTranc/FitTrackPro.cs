using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace FitnesTranc
{
    public class FitTrackPro : FitnessTracker_
    {
        public FitTrackPro(string deviceName, int batteryLife) : base(deviceName, batteryLife)
        {
            batteryLife = 48;
        }
        public void AddUser(string userName)
        {
            if (Users.Count < 5)
            {
                Users.Add(userName);
                Console.WriteLine($"User {userName} added to FitTrackPro.");
            }
            else
            {
                Console.WriteLine("Error: Maximum of 5 users allowed for FitTrackPro.");
            }
        }
                
            

            
            public void TrackSteps(int steps)
            {
                if (steps >= 1 && steps <= 100000)
                {
                    TotalSteps += steps;
                    Console.WriteLine($"{steps} steps tracked on FitTrackPro. Total steps: {TotalSteps}");
                }
                else
                {
                    Console.WriteLine("Error: Step count must be between 1 and 100000 for FitTrackPro.");
                }
        }
    }
    
}






