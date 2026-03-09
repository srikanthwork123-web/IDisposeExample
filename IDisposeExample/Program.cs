using System;

namespace IDisposeExample
{
    class Class1 : IDisposable
    {
        public Class1()//Normal constructor
        {
            Console.WriteLine("object created");
            //db connection opened
        }
        public void method1()//Normal Method
        {
            Console.WriteLine("method1");
        }
        public void Dispose()//Dispose method Implemeted from Idispose interface.
        {
            //objname=null;
            Console.WriteLine("disposed");
            //db connection closed
        }
        ~Class1()
        {
            //destructor
            Console.WriteLine("destructor");
        }
    }
    class Program
    {
        static void Main()
        {
            using (Class1 c1 = new Class1())
            {  //c1 object life start here
                c1.method1();
            }  //c1 object life time ends here 
            //Dispose
            //we are destroying object automatically
            
          
            Console.ReadKey();
        } //Destructor
    }
}
/*output:
 *===========
 object created
method1
disposed
======================

