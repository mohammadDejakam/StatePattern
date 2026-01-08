using System.Data;

namespace LoanManagement;

public abstract class LoanStatus
{
    public virtual bool CanAccept() => false;
    public virtual bool CanUpdate() => false;

}

public class DraftStatus : LoanStatus
{
    public override bool CanAccept() => true;

    public override bool CanUpdate() => true;
}

public class AcceptStatus : LoanStatus
{
}

public class InprogressStatus : LoanStatus
{
    public override bool CanAccept() => true;
}

public class RejectedStatus : LoanStatus
{
}