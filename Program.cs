using MathNet.Numerics;

namespace zadacha4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<double> nums = Console.ReadLine().Split(' ').Select(double.Parse).ToList();
            Polynomial p1 = new Polynomial(nums.ToArray());
            Polynomial p2 = new Polynomial(nums.ToArray());
            var p3 = p1 * p2;
            var p4 = p2 * p3;
            var pol = new Polynomial(nums.ToArray());
            var ans = pol.Roots().ToList();
            Console.WriteLine("Корените са: ");
            foreach (var x in ans)
            {
                Console.WriteLine(x.Real);
            }
        }
    }
}

