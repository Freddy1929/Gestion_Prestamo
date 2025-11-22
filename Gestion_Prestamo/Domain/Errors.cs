using System;

namespace Gestion_Proyecto.Domain
{
    public class SystemFailureException : Exception
    {
        public SystemFailureException(string message) : base(message) { }
    }
}
