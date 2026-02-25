using System; 
namespace mientras  
{
  class program
    {
        static void Main (string[] args)
        {
            int edad=0; 

            while (edad!=20)
            {
                Console.WriteLine("inserte su edad");
                 edad=int.Parse(Console.ReadLine());
                Console.WriteLine("la edad es:"+edad);
            }

        }
  }
}
