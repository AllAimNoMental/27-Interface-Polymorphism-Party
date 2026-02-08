using Class1;
public class Program()
{
    static void Main()
    {
        List<IInteractable> interactables = new List<IInteractable>()
        {
            new Dog(),
            new Cat(),
            new Cow(),


        };
        foreach (IInteractable i  in interactables)
        {
            i.Interact();
        }

    }
}