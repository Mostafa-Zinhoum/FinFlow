using FinFlow.BuildingBlocks.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinFlow.BuildingBlocks.Results
{
    public class Result<T> : Result
    {
        private readonly T? _value;

        public T Value => IsSuccess
            ? _value!
            : throw new InvalidOperationException("No value for failure.");

        private Result(T value)
            : base(true, Error.None)
        {
            _value = value;
        }

        private Result(Error error)
            : base(false, error)
        {
        }

        public static Result<T> Success(T value)
            => new(value);

        public static new Result<T> Failure(Error error)
            => new(error);
    }
}
