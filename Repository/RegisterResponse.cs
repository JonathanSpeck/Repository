using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository
{
    public class RegisterResponse
    {
        public List<RegisterError> _errorList;
        public int _speakerId;

        public RegisterResponse(List<RegisterError> errorList)
        {
            _errorList = errorList;
        }
        public RegisterResponse(int speakerId)
        {
            _speakerId = speakerId;
        }

    }
}
