using System;
using System.Collections.Generic;
using System.Text;

namespace Class1
{
    interface IInteractable
    {
        void Interact();
    }
    class Dog : IInteractable
    {
        public void Interact()
        {
            Console.WriteLine("woof");
        }
    }
    class Cat : IInteractable
    {
        public void Interact()
        {
            Console.WriteLine("meow");
        }
    }
    class Cow : IInteractable
    {
        public void Interact()
        {
            Console.WriteLine("muu");
        }
    }
}

