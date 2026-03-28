using Assignment01.Classes;
using Assignment01.Complete_Example;
using Assignment01.Interfaces;

namespace Assignment01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            #region Q1 What is a generic class? Why use generics?
            //Geniric class is a class with different type parameters that are replaced with actual types when you create an instance
            //Generic do not have boxing ,have type saifty ,have one implementation  ,and have better IDE support

            #endregion

            #region Q2 Write a generic class Container<T> with Add and Get methods.

            //Generic01<string> FItem = new Generic01<string>();
            //FItem.Get("Hello");

            #endregion

            #region Q3 What are multiple type parameters? Write Pair<TKey, TValue>.
            //Generic classes can have multiple type parameters

            //Generic02<int, string> SItem = new Generic02<int, string>();
            //SItem.Print(1, "item");
            #endregion

            #region Q4  What is a generic method? Write Swap<T> method.
            //// generic method is method with own type parameter
            //string a = "first";
            //string b = "secound";
            //Console.WriteLine($"a = {a},b = {b}");
            //Generic03.Swap<string>(ref a, ref b);

            //Console.WriteLine($"a = {a},b = {b}");

            #endregion

            #region Q5 Write a generic method FindMax<T> that finds maximum value
            //int [] array = { 1, 9, 5, 2, 32, 2, 3, 4, 5, 6, 7 };
            //Console.Write("Array:");
            //foreach (int i in array)
            //{
            //    Console.Write($"{i} ");
            //}
            //Console.WriteLine();
            //int maxValue = Generic03.FindMax<int>( array );
            //Console.WriteLine( $"MaxValue = {maxValue}" );

            #endregion

            #region Q6  What is a generic interface? Write IRepository<T>. 

            //Generic interfaces define contracts with type parameters. Classes implementing them specify the actual types.


            #endregion

            #region Q7 What is the 'struct' constraint? Write an example.
            ////strucr is T must taking only value type
            //Struct<int> s1 = new Struct<int>();
            //// Struct<string> s2 = new Struct<string>; //is unavailable

            #endregion

            #region Q8 What is the 'class' constraint? Write an example.
            //class construct means T must be a referance type
            // Class1<String> Class1 = new Class1<String>();
            // Class1 < int[]> Class2 = new Class1<int[]>();
            //// Class1<int> Class3 = new Class1<int>; //is unavailable
            //Class1<Generic03> Class3 = new Class1<Generic03>();

            #endregion

            #region Q9 What is the 'new()' constraint? Write an example.
            // T is class must have a parameterless constractor

            //  New<Generic03> n = new New<Generic03>();

            ////  New<String> n2 = new New<string>(); //unavailable

            #endregion

            #region Q10 What is the interface constraint? Write an example.
            //////requires T to implement a specific interface. This enables calling interface methods on type parameter.
            //Class2<Implement> c = new Class2<Implement>();   //?


            #endregion

            #region Q11 What is the base class constraint? Write an example.
            ////T must be a class have a child class (base class)
            //Client<Student> s1 = new Client<Student>();
            //s1.printClient("first");

            #endregion

            #region Q12 How do you apply multiple constraints? Write an example. 
            //by using ' , ' between constrains ,EX: Client class

            #endregion

            #region Q13 What does the 'default' keyword do in generics?
            //returns the defult value of type T

            #endregion

            #region Q14 Write a SafeList<T> that returns default when the index is invalid.
            //int[] numbers = { 1, 2, 3, 4 };
            //SafeList<int> num = new SafeList<int>(numbers);

            //Console.WriteLine(num[2]); 
            //Console.WriteLine(num[10]); 


            #endregion

            #region Q15 What is covariance? Explain the 'out' keyword.

            //allows you to use a more derived type than originally specified. Marked with out keyword. T can only appear in output positions.
            //going from specific to general safely
            //out :It allows a generic type to be substituted with a more derived type,and can only be used for return types
            #endregion

            #region Q16 What is contravariance? Explain the 'in' keyword

            //allows a less derived type to be used where a more derived type is expected.
            //going from general to specific
            //in:is used to indicate contravariance in generics,It allows a generic type to be substituted with a less derived type.
            #endregion

            #region Q17 What is the difference between covariance and contravariance?

            //covariance direction from base and use 'out' keyword (child to parent)
            //contravariance direction to the base and use 'in' keyword (parent to child)

            #endregion

            #region Q18  How do static members work in generic types?
            //every closed static type has its own copy of static feilds

            #endregion

            #region Q19 How can you inherit from a generic class?
            //by using the same generic type or use a spasific type

            #endregion

            #region Q20 Complete Exercise - Create a generic Cache<TKey, TValue>with Add, Get, Remove, Contains, and expiration support.

            //Cache<int,string> cache = new Cache<int,string>();
            //cache.Add(1, "p1", 4);
            //cache.Add(2, "p2", 8);
            //cache.Contains(1);
            //Console.WriteLine(cache.Get(1));
            //Console.WriteLine(cache.Get(2));
            //Console.WriteLine(cache.Contains(3));
            //Console.WriteLine(cache.Contains(1));
            //cache.Remove(1);
            //Console.WriteLine(cache.Get(1));
            #endregion

        }



    }
}
