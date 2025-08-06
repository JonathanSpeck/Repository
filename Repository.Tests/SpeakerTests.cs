using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Tests
{
    public class SpeakerTests : RepositoryContext
    {
        [Test]
        public void If_valid_Speaker_When_Register_Is_Called_Then_Speaker_Is_Saved()
        {
            IfRepositoryReturnsSpeakerID();
            WhenRegisterSpeakerIsCalled();
            ThenSpeakerIsSaved();
        }

        [Test]
        public void If_Invalid_Speaker_Model_Used_When_Register_Is_Called_Then_Model_Errors_Returned()
        {
            IfSpeakerModelIsInvalid();
            WhenRegisterSpeakerIsCalled();
            ThenErrorsAreReturned(new List<RegisterError> { RegisterError.FirstNameRequired, RegisterError.LastNameRequired, RegisterError.EmailRequired, RegisterError.NoSessionsProvided});
        }

        [Test]
        public void If_Uncertified_Speaker_Used_When_Register_Is_Called_Then_Credential_Errors_Returned()
        {
            IfSpeakerIsUnCredited();
            WhenRegisterSpeakerIsCalled();
            ThenErrorsAreReturned(new List<RegisterError> { RegisterError.SpeakerDoesNotMeetStandards,RegisterError.NoSessionsApproved});
        }

        [Test]
        public void If_Speaker_Failed_To_Register_Used_When_Register_Is_Called_Then_Exception_Is_Thrown()
        {
            WhenRepositoryErrors();
            ThenRegisterThrowsError();
        }


        [TestCase(1)]
        [TestCase(2)]
        [TestCase(4)]
        [TestCase(6)]
        [TestCase(8)]
        [TestCase(10)]
        public void If_Speaker_Experiance_Is_X_When_Register_Is_Called_Then_Registration_Fee_Is_Updated_Correctly(int exp)
        {
            IfSpeakerExperianceIs(exp);
            WhenRegisterSpeakerIsCalled();
            ThenRegistrationFeeIsUpdated(exp);
        }

       
    }
}
