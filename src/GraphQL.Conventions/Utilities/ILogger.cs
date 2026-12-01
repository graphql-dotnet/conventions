using System;

// ReSharper disable once CheckNamespace
namespace GraphQL.Conventions
{
    public interface ILogger
    {
        public void Trace(string message);

        public void Info(string message);

        public void Warning(string message, Exception exception = null);

        public void Error(string message, Exception exception = null);
    }
}
