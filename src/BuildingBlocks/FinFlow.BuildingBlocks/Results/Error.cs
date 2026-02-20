using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinFlow.BuildingBlocks.Results
{
    public sealed class Error
    {
        public string Code { get; }
        public string Message { get; }

        private Error(string code, string message)
        {
            Code = code;
            Message = message;
        }

        public static Error Create(string code, string message)
            => new(code, message);

        public static readonly Error None = new(string.Empty, string.Empty);
    }
}
