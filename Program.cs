using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// step one statics methods on side the class of type 




public class Cls_Human
{
    private string FirstName { get; set; }
    private string LastName { get; set; }
    private string Email { get; set; }
    private Int16 Age { get; set; }

    private int ID { get; set; }
    private string USerName { get; set; }
    private string Password { get; set; }
    /// <summary>
    ///  here I'm Did't Benfit for Geter And Seter  
    /// </summary>


  private Cls_Human( Int16 Id , string Username , string Password )
    {
        this.ID = Id;
        this.USerName = Username;
        this.Password = Password;
        
    }

    // Find BY ID 
    public static Cls_Human Find_ID (Int16 Id )// Why ?? This To Return In Type The class Tihs Return OBject
    {
        return (Id == 12)? new Cls_Human(12, "Sam054@", "01248452165") : null;// here Is True To Return The  Adderss OF OBject Heap momary else null
    }
     public static Cls_Human Find_User_PAss(string Username , string Password  )
    {

        return (Username == "Sam054" && Password == "01248452165") ? new Cls_Human(12, "Sam054", "01248452165") : null;//here Is True To Return The  Adderss OF OBject Heap momary else null

    }
    public void Print()
    {
        Console.WriteLine("ID{0} , UserName{1}  , Password{2}",this.ID , this.USerName , this.Password);
    }

}

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {




            Cls_Human Person1 = Cls_Human.Find_User_PAss( "Sam054", "01248452165");



            if (Person1 == null) Console.WriteLine(" Empty Data");
            Person1.Print();
          




        }
    }
}
