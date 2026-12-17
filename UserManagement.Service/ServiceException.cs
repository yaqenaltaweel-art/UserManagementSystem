namespace UserManagement.Service;

public class ServiceException : Exception
{
    public int Status { get; }

    public ServiceException(int status, string message) : base(message)
    {
        Status = status;
    }
}
