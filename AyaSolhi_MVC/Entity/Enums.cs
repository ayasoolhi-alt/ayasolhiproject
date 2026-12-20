namespace AyaSolhi_MVC.Entity
{
    public enum CopyStatus
    {
        Available = 0,
        Borrowed = 1,
        Reserved = 2,
        Damaged = 3,
        Lost = 4
    }

    public enum RequestStatus
    {
        Pending = 0,
        Approved = 1,
        Rejected = 2,
        Cancelled = 3
    }

    public enum LoanStatus
    {
        Active = 0,
        Returned = 1,
        Overdue = 2
    }

    public enum ReservationStatus
    {
        Pending = 0,
        Ready = 1,
        Fulfilled = 2,
        Cancelled = 3,
        Expired = 4
    }
}