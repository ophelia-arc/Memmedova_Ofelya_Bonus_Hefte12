using System;

namespace StudentImporterApp
{
    public class InvalidAgeException : Exception
    {
        public InvalidAgeException(string message) : base(message) { }
    }

    public class DuplicateEmailException : Exception
    {
        public DuplicateEmailException(string email)
            : base("E-poçt artıq var: " + email) { }
    }
}
