namespace C50_GSatTue_OOP03
{
    internal class Program
    {
        #region Part 01 — Theoretical Questions 
        #region Question 01
        //a)  What is the difference between Method Overloading and Method Overriding? 
        //Overloading: same method name, different parameters,
        //resolved at compile time.
        //Overriding: a derived class redefines a virtual base method with the same signature,
        //resolved at run time.

        //b)  What is the difference between Static Binding and Dynamic Binding? 
        //Static: the compiler picks the method based on the declared type.
        //Dynamic: the method is picked at run time based on the object's
        //actual type (virtual/override).
        #endregion
        #endregion
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }
}
