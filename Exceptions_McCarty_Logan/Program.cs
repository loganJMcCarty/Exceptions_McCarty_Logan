namespace Exceptions_McCarty_Logan
{
    internal class Program
    {
        // divide the iputed number by zero
        static void Main(string[] args)
        {
            float myFloat = 65.4f;
            float myOtherFloat = 0.0f;
            float result = 0f;
            
           //divides useing a random rnumber in between 2, 30.
            Random rand = new Random();
            int myInt = rand.Next(2, 30);
            
            try
            {
                result = Divide(myFloat, myOtherFloat);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                Console.WriteLine("Please enter a number other then zero.");
                myOtherFloat = (float)Convert.ToDouble(Console.ReadLine());

                try
                {
                    result = Divide(myFloat, myOtherFloat);
                }
                catch (Exception e2)
                {
                    Console.WriteLine(e2.Message);
                }
            }
            //IF the caculated number is under the disiers age the console will wight a message telling the user
            //they are not old enouth to play mature games.
            finally
            {
                Console.WriteLine("Calculations completed with a result of" + result);
            }

            try
            {
                CheckAge(myInt);
            }
            catch
            {
                Console.WriteLine($"You are {myInt} you are not old enough!");
            }
        }

        /// <summary>
        /// Divides the inputed numer and chects if its the caculated sum is above 17 
        /// if so it will wright in the console that the user is old enouth for mature games
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <returns></returns>
        /// <exception cref="DivideByZeroException"></exception>
        static float Divide(float x, float y)
        {
            if (y == 0)
            { 
                throw new DivideByZeroException();
            }
            else 
            {
                return x / y;
            }
        }

        static void CheckAge(int age)
        {
            if(age >=17)
            {
                Console.WriteLine($"You are {age}, you can play mature games!");
            }
            else 
            {
                throw new ArgumentException();
            }
        }
    }
}
