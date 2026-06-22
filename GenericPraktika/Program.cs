using GenericPraktika.Controller;
using System.Linq.Expressions;



while (true)
{
    Console.WriteLine("1-Book 2-Employee");
	string choise = Console.ReadLine();
	switch (choise)
	{
		case "1":
            BookContoller contoller = new();
            while (true)
            {
                Console.WriteLine("1-Create Book 2-Get All Books 3-Get By Id Book");
                string ch = Console.ReadLine();
                switch (ch)
                {
                    case"1":
                        contoller.Create();
                        break;
                    case "2":
                        contoller.ShowAll();
                        break;
                    case "3":
                        contoller.ShowById();
                        break;
                    default:
                        Console.WriteLine("Not correct operation");
                        break;
                }
            }
            break;
        case "2":
            
            while (true)
            {
                EmployeeControll empControll = new();
                Console.WriteLine("1-Create Employee 2-Get All Employees 3-Get By Name Employee");
                string ch = Console.ReadLine();
                switch (ch)
                {
                    case "1":
                        empControll.Create();
                        break;
                    case "2":
                        empControll.ShowAll();
                        break;
                    case "3":
                        empControll.ShowByName();
                        break;
                    default:
                        Console.WriteLine("Not correct operation");
                        break;
                }
            }
            break;

        default:
            Console.WriteLine("Not correct choise try again!");
			break;
	}
}