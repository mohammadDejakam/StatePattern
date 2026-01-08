namespace LoanManagement;

public class LoanRequest
{
    public decimal Amount { get;private set; }
    public LoanStatus Status { get;private set; }
    public TimeSpan Duration { get;private set; }

    public void Update(decimal amount, TimeSpan duration)
    {
        if (Status.CanUpdate())
        {
            Amount = amount;
            Duration = duration;
        }
        else
        {
            Console.WriteLine("you cant update this obj!!!");
        }
    }
}


