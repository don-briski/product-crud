using System;

namespace Product_crud.Exceptions;

public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message)
    {

    }

    public NotFoundException(string message, Exception innerException) : base(message, innerException)
    {
        
    }

}
