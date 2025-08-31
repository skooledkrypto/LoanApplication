// CEIS209 Course Project
// Module 7-8
// Exceptions and File Processing
// Topics: Exceptions and File Processing
#nullable disable
#pragma warning disable
using System.Text.Json;
using LoanTracker; // Ensure this namespace is included


// Define constants
const string userName = "First Last"; // Replace with your name
const string userSession = "Month Year"; // Replace with the session month and year




// Declare Lists for storing loan information
List<ILoan> loans = new List<ILoan>();


// Call Main Menu function, passing list by reference
MainMenu(ref loans);

static void MainMenu(ref List<ILoan> loans)
{
    string menuInput="0";
    while (!menuInput.Equals("5"))
    {
        Console.Clear();
        Console.WriteLine("===| Main Menu |===");
        Console.WriteLine("1. Add Loan");
        Console.WriteLine("2. Amortization Report");
        Console.WriteLine("3. Save to File");
        Console.WriteLine("4. Load from File");
        Console.WriteLine("5. Exit");
        Console.Write("Select an option: ");

        menuInput = Console.ReadLine();
        switch (menuInput)
        {
            case "1":
                // Add Loan
                LoanAdd(ref loans);
                break;
            case "2":
                // Display loan details and amortization schedule
                LoanReport(ref loans);
                break;
            case "3":
                // Save to file
                LoanSave(ref loans);
                break;
            case "4":
                // Load from file
                LoanLoad(ref loans);
                break;
            case "5":
                Console.WriteLine("Exiting ...");
                return;

            default:
                Console.WriteLine("Invalid selection. Please try again.");
                Console.WriteLine("Press Enter to continue ...");
                Console.ReadLine();
                break;
        }
    }

}




// TODO: Save Loan Information to File Function
static void LoanSave(ref List<ILoan> loans)
{
  Console.Clear();
  try
  {
    foreach(ILoan loan in loans)
    {
        string loanType = loan.GetType().Name;
        //save  the information to a csv file
        string record = loanType +","+loan.Lender.Name+","+loan.Lender.Phone+","+loan.Lender.Email+","+loan.Purpose+","+loan.Amount+","+loan.InterestRate+","+loan.Term;
        File.AppendAllText("loans.csv",record+Environment.NewLine);
    }
    Console.WriteLine("Loan information saved to file. ");
    Console.WriteLine("Press Enter to continue ...");
    Console.ReadLine();

  }
  catch(Exception ex)
  {
    Console.WriteLine("An error occured while saving the file.");
    Console.WriteLine("Error: "+ex.Message);
    Console.WriteLine("Press Enter to continue ...");
    Console.ReadLine();


  }
}


// TODO: Load Loan Information from File Function
static void LoanLoad(ref List<ILoan> loans)
{
    Console.Clear();
    //read the data from the loans.csv file
    try
    {
        string[] records = File.ReadAllLines("loans.csv");
        foreach(string record in records)
        {
            string[] fields = record.Split(',');
            ILoan loan = null;
            if(fields[0] == "InstallmentLoan")
            {
                loan = new InstallmentLoan();
            }
            else if (fields[0] =="BalloonLoan")
            {
                loan = new BalloonLoan();
            }
            loan.Lender.Name = fields[1];
            loan.Lender.Phone = fields[2];
            loan.Lender.Email = fields[3];
            loan.Purpose = fields[4];
            loan.Amount = Convert.ToDecimal(fields[5]);
            loan.InterestRate = Convert.ToDecimal(fields[6]);
            loan.Term = Convert.ToDecimal(fields[7]);
            loans.Add(loan);
        }
        Console.WriteLine("Loan information loaded from file.");
        Console.WriteLine("Press Enter to continue ...");
        Console.ReadLine();

    }
    catch (Exception ex)
    {
    Console.WriteLine("An error occured while loading the file.");
    Console.WriteLine("Error: "+ex.Message);
    Console.WriteLine("Press Enter to continue ...");
    Console.ReadLine();

    }
}






static void LoanAdd(ref List<ILoan> loans)
{
    // Declare new loan variable
    ILoan newLoan = null;
    
    // Get Loan Type
    Console.Clear();

        Console.WriteLine("Loan Type ---");
        Console.WriteLine("1. Installment Loan");
        Console.WriteLine("2. Balloon Loan");
        Console.Write("Select a loan type: ");
        string input = Console.ReadLine();
        
        // Declare variable for new loan based on user selection
        if (input.Equals("1"))
        {
            // Add Installment Loan
            newLoan = new InstallmentLoan();
        }
        else if (input.Equals("2"))
        {
            // Add Balloon Loan
            newLoan = new BalloonLoan();
         
        }
        else
        {
            Console.WriteLine("Invalid selection. Please try again.");
        }
    
    
    
    

    // Get Lender Information
    Console.Clear();
    Console.WriteLine("Lender Information ---");
    Console.Write("Please enter the name of the lender (Example \"ABC Bank\"): ");
    newLoan.Lender.Name = Console.ReadLine();
    Console.Write("Please enter the phone number of the lender: ");
    newLoan.Lender.Phone = Console.ReadLine();
    Console.Write("Please enter the email address of the lender: ");
    newLoan.Lender.Email = Console.ReadLine();


    // Get Loan Information
    Console.Clear();
    Console.WriteLine("Loan Information ---");
    Console.Write("Please enter the purpose of the loan (Example \"Pickup Truck 1\"):");
    newLoan.Purpose = Console.ReadLine();
    decimal loanAmount = -1;
    decimal loanInterestRate = -1;
    decimal loanTerm = -1;
    while (loanAmount < 0 ||loanAmount > 250000)
    {
        Console.Write("Please enter the loan amount (Example \"75000\"): ");
        loanAmount = Convert.ToDecimal(Console.ReadLine());
        if (loanAmount < 0 ||loanAmount > 250000)
        {
            Console.WriteLine("Invalid input. Please enter a value greater than zero and less than or equal to 250,000.");
        }

    }
    newLoan.Amount= loanAmount;

    while (loanInterestRate < 0 || loanInterestRate > 25)
    {
        Console.Write("Please enter the interest rate (Example: 5.25 for 5.25%):");
        loanInterestRate = Convert.ToDecimal(Console.ReadLine());
        if (loanInterestRate < 0 || loanInterestRate > 25)
        {
            Console.WriteLine("Invalid input. Please enter a value greater than zero and less than or equal to 25.");
        }

    }
    newLoan.InterestRate = loanInterestRate;

    while (loanTerm < 0 || loanTerm > 30)
    {
        Console.Write("Please enter the loan term in years:");
        loanTerm = Convert.ToDecimal(Console.ReadLine());
        if (loanTerm < 0 || loanTerm > 30)
        {
        Console.WriteLine("Invalid input. Please enter a value greater than zero and less than or equal to 30.");
        }
    }
    newLoan.Term = loanTerm;
        
    // Add loan to list
    loans.Add(newLoan);

    Console.WriteLine("Loan added successfully.");
    Console.WriteLine("Press Enter to continue ...");
    Console.ReadLine();

}

// Display Loan Report Function
static void LoanReport(ref List<ILoan> loans)
{
    Console.Clear();
    // List loans for user to select
    for (int i = 0; i < loans.Count; i++)
    {
        Console.WriteLine((i + 1) + ". " + loans[i].Lender.Name + " - " + loans[i].Purpose + " - " + loans[i].Amount.ToString("C"));
    }
    // Get user selection
    Console.Write("Select a loan to display: ");
    int selection = Convert.ToInt16(Console.ReadLine());
    // Display loan details and amortization schedule
    Console.WriteLine("Loan Report ---");
    Console.WriteLine("Loan Details ---");
    Console.WriteLine(loans[selection - 1].ToString());
    Console.WriteLine();
    Console.WriteLine("Amortization Schedule ---");
    Console.WriteLine(loans[selection - 1].Amortize());
    Console.WriteLine();
    Console.WriteLine("Press Enter to continue ...");
    Console.ReadLine();

}


