using System;
using System.Threading;

namespace Parallel1Sharp
{
    class Program
    {
        static void Main(string[] args)
        {
            new Program().Start();
        }

        void Start()
        {
            int n = 5;
            Worker[] workers = new Worker[n];
            
            for (int i = 0; i < n; i++)
            {
                workers[i] = new Worker(i + 1);
                new Thread(workers[i].Calculate).Start();
            }
            
            Shuffle(workers);
            
            new Thread(() => Stopper(workers)).Start();
        }
        
        void Shuffle(Worker[] array)
        {
            Random rand = new Random();

            for (int i = array.Length - 1; i > 0; i--)
            {
                int j = rand.Next(i + 1);

                (array[i], array[j]) = (array[j], array[i]);
            }
        }

        void Stopper(Worker[] workers)
        {
            Random rand = new Random();

            for (int i = 0; i < workers.Length; i++)
            {
                Thread.Sleep(rand.Next(0, 2000));
                workers[i].Stop();
            }
        }
    }

    class Worker
    {
        private readonly int id;
        private bool canStop = false;

        public Worker(int id)
        {
            this.id = id;
        }

        public void Stop()
        {
            canStop = true;
        }

        public void Calculate()
        {
            long sum = 0;
            long current = 0;
            long count = 0;
            int step = id;

            while (!canStop)
            {
                sum += current;
                current += step;
                count++;
            }

            Console.WriteLine($"Thread {id} | sum = {sum} | count = {count}");
        }
    }
}