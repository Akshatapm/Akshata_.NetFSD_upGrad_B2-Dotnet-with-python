using System;
using System.Collections.Generic;
using System.Text;

namespace oops
{
    class Batch
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public int StartDate { get; set; }
    }
    internal class Program2
    {
        static void Main(string[] args)
        {
            // List initializer
            List<Batch> batches = new List<Batch>()
           {
               new Batch() { Id = 1, Name ="N001", StartDate= 12},
               new Batch() { Id = 2, Name ="N002", StartDate= 12},
               new Batch() { Id = 3, Name ="N001", StartDate= 10},
               new Batch() { Id = 4, Name ="N001", StartDate= 11},
               new Batch() { Id = 5, Name ="N001", StartDate= 09}

           };
            Console.WriteLine("Batch Details:");
            foreach (Batch batch in batches)
            {
                Console.WriteLine(batch.Name);
                Console.WriteLine(batch.StartDate);
            }
        }

    }
}
