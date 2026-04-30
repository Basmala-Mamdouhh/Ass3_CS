namespace Ass3_CS;

class Program
{
    static void Main(string[] args)
    {
        #region  QUESTION 1
        // It will print 9, because the explicit conversion and trimming the float part 
        double d = 9.99;
        int x = (int)d;
        Console.WriteLine(x);
        #endregion
        
        #region  QUESTION 2
        int n = 5;
        double d2 = (double)n / 2;
        Console.WriteLine(d2);
        #endregion
        
        #region  QUESTION 3
        int age = int.Parse(Console.ReadLine());
        
        
        if (int.TryParse(Console.ReadLine(), out int age))
        {
            Console.WriteLine("Valid input.");
        }
        else
        {
            Console.WriteLine("Invalid input.");
        }
        #endregion
    
        //#region  QUESTION 4
        // Throw format exception, because string "s" has a letter 'a' and fail to convert it
        //string s = "12a";
        //int x = int.Parse(s);
        //Console.WriteLine(x);
        //#endregion
        
        #region  QUESTION 5
        string s = "12a";
        if (int.TryParse(s, out int number))
        {
            Console.WriteLine(number);
        }
        else
        {
            Console.WriteLine("Invalid");
        }
        #endregion
        
        //#region  QUESTION 6
        // Print 11, make explicit casting to o from object to int
        //object o = 10;
        //int a = (int)o;
        //Console.WriteLine(a + 1);
        //#endregion
        
        //#region  QUESTION 7
        // Throw exception InvalidCast, 10 was boxed as an int and the convert type must match the box type 
        //object o = 10;
        //long x = (long)o;
        //Console.WriteLine(x);
        
        // Solution
        //try
        //{
            //long x = (long)(int)o;   
            //Console.WriteLine(x);    
        //}
        //catch (InvalidCastException)
        //{
            //Console.WriteLine("Invalid cast!");
        //}
        //#endregion
        
        //#region  QUESTION 8
        //object o = 10;
        //long x;

        //try
        //{
          //  x = Convert.ToInt64(o);
        //}
        //catch
        //{
          //  x = -1;
        //}

        //Console.WriteLine(x);
        //#endregion
        
        #region  QUESTION 9
        // blank line, the name can be null and his length as well
        string? name = null;
        Console.WriteLine(name?.Length);
        #endregion
        
        #region  QUESTION 10
        // ?. => Null-conditional operator,   ?? => Null-coalescing operator
        // name2 allow to be null so if null don't access .Length just use 0
        string? name2 = null;
        int length = name2?.Length ?? 0
        Console.WriteLine(length);
        #endregion
        
        //#region  QUESTION 11
        // It is unsafe because ?? only handles null values, not invalid formats,
        // so int.TryParse should be used to avoid exceptions.
        //string? s = null;
        //int x = int.Parse(s ?? "0");
        //Console.WriteLine(x);
        //#endregion
        
        //#region  QUESTION 12
        // throws a NullReferenceException, because ! ignores null safety at compile time but does not prevent a runtime
        //string? s = null;
        //Console.WriteLine(s!.Length);
        //Console.WriteLine(s?.Length ?? 0);  // handled
        //#endregion
        
        //#region  QUESTION 13
        // print 0
        //string? s = null;
        //int x = int.Parse(s ?? "0");
        //Console.WriteLine(x);
        //#endregion
        
        //#region  QUESTION 14
        //string? s = null;
        // A => Throws ArgumentNullException, does not accept null
        // int a = int.Parse(s);
        // B => Prints 0, safely handles null and returns the default value 0.
        //int b = Convert.ToInt32(s);
        //Console.WriteLine(b);
        //#endregion
        
        #region  QUESTION 15
        string? user = null;
        Console.WriteLine(user?.ToUpper() ?? "Guest");
        #endregion
    }
}
