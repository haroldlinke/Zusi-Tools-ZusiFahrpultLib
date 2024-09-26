using System;

namespace ZusiFahrpultLib.ZusiRemote
{
    public enum ParserError
    {
        NoError,
        EndOfNodeExpected,
        AttributeTypeMismatch_
    }

    public class ParserException_ : Exception
    {
        private readonly ParserError _error;

        public ParserError ErrorCode => _error;

        public ParserException_(ParserError error)
            : base(FormatMessage(error))
        {
            _error = error;
        }

        private static string FormatMessage(ParserError error)
        {
            return error switch
            {
                0 => "No error occurred.",
                ParserError.EndOfNodeExpected => "End of node expected",
                ParserError.AttributeTypeMismatch_ => "What ever",
                _ => $"No description available for parsing error #{error}.",
            };
        }
    }
}
