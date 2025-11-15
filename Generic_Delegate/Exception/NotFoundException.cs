namespace Generic_Delegate.Exception;
using Exception;
using System;
public class NotFoundException: Exception
{
    public NotFoundException(string message) : base(message) { }
}
