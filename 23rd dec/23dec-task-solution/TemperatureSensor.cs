using System;
using System.Collections.Generic;
using System.Text;

namespace _23dec_task_solution
{
    public delegate void TempHandler(int Temperature);
    internal class TemperatureSensor
    {
        public int Temperature { get; set; }

        public event TempHandler? TemperatureExceeded;
        public void UpdateTemperature(int temp)
        {
            Temperature = temp;
            if(Temperature > 40)
            {
                TemperatureExceeded?.Invoke(Temperature);
            }
        }

        public void SendAlert(int temp)
        {
            Console.WriteLine($"WARNING:Current temperature {temp}, exceeded 40 degrees");
        }

        public void LogTemperature(int temp)
        {
            Console.WriteLine($"High temperature: The temperature is {temp}");
        }

    }
}
