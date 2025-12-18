using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace лаб_3_нерук
{
    public interface IReproducible
    {
        void Reproduce();
    }

    public interface IPredator
    {
        void Hunt(LivingOrganism target);
    }

    public abstract class LivingOrganism
    {
        public double Energy { get; set; }
        public int Age { get; set; }
        public double Size { get; set; }

        public LivingOrganism(double energy, int age, double size)
        {
            Energy = energy;
            Age = age;
            Size = size;
        }

        public abstract void Live();
    }

    public class Animal : LivingOrganism, IReproducible, IPredator
    {
        public string Species { get; set; }

        public Animal(double energy, int age, double size, string species)
            : base(energy, age, size)
        {
            Species = species;
        }

        public override void Live() => Energy -= 5;

        public void Reproduce() => Console.WriteLine($"{Species} розмножується.");

        public void Hunt(LivingOrganism target)
        {
            if (target != this && target.Energy > 0 && target.Size < this.Size)
            {
                this.Energy += target.Energy * 0.5;
                target.Energy = 0;
                Console.WriteLine($"{Species} вполював здобич.");
            }
        }
    }

    public class Plant : LivingOrganism, IReproducible
    {
        public Plant(double energy, int age, double size)
            : base(energy, age, size) { }

        public override void Live() => Energy += 10;

        public void Reproduce() => Console.WriteLine("Рослина поширює насіння.");
    }

    public class Microorganism : LivingOrganism, IReproducible
    {
        public Microorganism(double energy, int age, double size)
            : base(energy, age, size) { }

        public override void Live() => Energy -= 1;

        public void Reproduce() => Console.WriteLine("Мікроорганізм ділиться.");
    }

    public class Ecosystem
    {
        private List<LivingOrganism> organisms = new List<LivingOrganism>();

        public void AddOrganism(LivingOrganism organism) => organisms.Add(organism);

        public void SimulateCycle()
        {
            foreach (var predator in organisms.OfType<IPredator>().ToList())
            {
                var victim = organisms.FirstOrDefault(o => o.Energy > 0 && o != predator);
                if (victim != null) predator.Hunt(victim);
            }

            foreach (var organism in organisms.ToList())
            {
                organism.Live();
                if (organism is IReproducible repro && organism.Energy > 50)
                {
                    repro.Reproduce();
                }
            }

            organisms.RemoveAll(o => o.Energy <= 0);
            Console.WriteLine($"Організмів у системі: {organisms.Count}");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Ecosystem ecosystem = new Ecosystem();
            ecosystem.AddOrganism(new Plant(100, 1, 0.5));
            ecosystem.AddOrganism(new Animal(60, 2, 5.0, "Лев"));
            ecosystem.AddOrganism(new Microorganism(10, 0, 0.01));

            ecosystem.SimulateCycle();

            Console.ReadKey();
        }
    }
}