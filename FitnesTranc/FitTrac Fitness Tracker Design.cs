using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitnesTranc
{
   public  class FitnessTracker_
    {
        public string DeviceName { get; set; }
        public int BatteryLife { get; set; }
        public int TotalSteps { get; set; }
        public List<string> Users { get; set; }

        public  FitnessTracker_(string deviceName, int batteryLife)
        {
            DeviceName = deviceName;
            BatteryLife = 24;
            TotalSteps = 0;
            Users = new List<string>();

        }
        public void TrackSteps(int steps)
        {
            if (steps >=1 && steps <= 50000)
            {

                TotalSteps += steps;
                Console.WriteLine($"{steps} steps tracked. Total steps: {TotalSteps}");
            }


            else Console.WriteLine("Error: Step count must be between 1 and 50000.");
        }

        public void AddUser(string userName)
        {
            if (Users.Count < 3) 
            {
                Users.Add(userName);
                Console.WriteLine($"User {userName} added.");
            }
            else
            
                Console.WriteLine("Error: Maximum of 3 user allowed.");
            
        }

        
    }
}
