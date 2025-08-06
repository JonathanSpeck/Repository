using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository
{
    public enum RegisterError
    {
        NoSessionsApproved = 0,
        SpeakerDoesNotMeetStandards = 1,
        EmailRequired = 2,
        LastNameRequired = 3,
        FirstNameRequired = 4,
        NoSessionsProvided = 5
    }
}
