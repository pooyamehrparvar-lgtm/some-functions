namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            static bool UserName(string user)
            {
                if (user == "admin")
                    return true;
                else
                    return (false);
            }
            static bool Password(string password)
            {
                if (password == "12345678")
                    return true;
                else return (false);
            }

            static int facto(int x)
            {
                if (x == 1) return 1;
                else if (x == 0) return 0;
                else
                    return x * facto(x - 1);
            }
            static int fibo(int x)
            {
                if (x == 1)
                    return 0;
                else if (x == 2)
                    return 1;
                else
                    return fibo(x - 1) + fibo(x - 2);
            }

            static int plus2(int x)
            {
                return (x + 2);
            }
            static int power2(int x)
            {
                return x * x;
            }

            static string zooj(int x)
            {
                if (x % 2 == 0)
                {

                    return ("zooj");
                }
                else
                    return ("fard");
            }
            
            static void Main(string[] args)
            {


                Console.WriteLine("PLEASE enter username");

                string username = Console.ReadLine();

                Console.WriteLine("enter your password");

                string pass = Console.ReadLine();


            }
        }
    }
}