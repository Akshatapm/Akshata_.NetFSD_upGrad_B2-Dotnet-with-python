namespace mainapplication
   
{
    internal class Program
    {
        static void Main(string[] args)
        {
           commonfunctions.Numericfun fn=new commonfunctions.Numericfun();
            Console.WriteLine(fn.add(10, 20));

            int num=10,den=2;

            try
            {
                Console.WriteLine("enter your name : ");
                string name = Console.ReadLine();
                if (name.Length < 10)
               
                    throw new Userdefinedexception("name should be atleast 10 characters");
                Console.WriteLine("value od division is " + (num / den));
            }
         
            catch (Exception ex)
            {
                Console.WriteLine("some error occured");
                Console.WriteLine(ex.Message);
            }
        }
    }
}
