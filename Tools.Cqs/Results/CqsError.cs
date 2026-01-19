using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tools.Cqs.Results
{
    public class CqsError
    {
        public static CqsError Create(string message)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(message);
            return new CqsError(message); 
        }

        public string ErrorMessage { get; }

        private CqsError(string errorMessage) 
        { 
            ErrorMessage = errorMessage;
        }
    }
}
