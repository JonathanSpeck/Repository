using NSubstitute;
using NSubstitute.Core.Arguments;
using NSubstitute.ExceptionExtensions;

namespace Repository.Tests
{
    public class RepositoryContext
    {
        IRepository _speakerRepository;
        RegisterResponse _registerResponse;
        Speaker _speaker;
        int _speakerId;

        [SetUp]
        public void Setup()
        {
            _speakerId = 123;

            _speakerRepository = Substitute.For<IRepository>();

            var sessions = new List<Session>();
            sessions.Add(new Session() { Approved = false, Description = "Punch Cards", Title = "" });
            sessions.Add(new Session() { Approved = false, Description = "", Title = "" });
            sessions.Add(new Session() { Approved = false, Description = "", Title = "Commodore" });

            _speaker = new Speaker
            {
                FirstName = "Jim",
                LastName = "Bob",
                Email = "JB@test.com",
                Exp = 10,
                BlogURL = "TestBlog",
                HasBlog = true,
                Browser = new WebBrowser() { MajorVersion = 9, Name = WebBrowser.BrowserName.FireFox },
                Certifications = new List<string>(),
                Employer = "Microsoft",
                RegistrationFeeInPounds = 0,
                Sessions = sessions
            };


        }
        #region If
        

        public void IfRepositoryReturnsSpeakerID()
        {
            _speakerRepository.SaveSpeaker(_speaker).Returns(_speakerId);
        }

        public void IfSpeakerModelIsInvalid()
        {
            _speaker.FirstName = "";
            _speaker.LastName = "";
            _speaker.Email = "";
            _speaker.Sessions = new List<Session>();
        }

        public void IfSpeakerIsUnCredited()
        {
            List<Session> sessions = new List<Session>();
            sessions.Add(new Session() { Approved = true, Description = "", Title = "Cobol" });
            sessions.Add(new Session() { Approved = true, Description = "Punch Cards", Title = "" });
            sessions.Add(new Session() { Approved = true, Description = "", Title = "Commodore" });

            _speaker.Exp = 10;
            _speaker.HasBlog = false;
            _speaker.Email = "JB@prodigy.com";
            _speaker.Browser.Name = WebBrowser.BrowserName.InternetExplorer;
            _speaker.Browser.MajorVersion = 8;
            _speaker.Employer = "Neverland";
            _speaker.Sessions = sessions;
        }

        public void IfSpeakerExperianceIs(int exp)
        {
            _speaker.Exp = exp;
        }

        #endregion

        #region When
        public void WhenRegisterSpeakerIsCalled()
        {
            _registerResponse = _speaker.Register(_speakerRepository);
        }
        public void WhenRepositoryErrors()
        {
            _speakerRepository.SaveSpeaker(Arg.Any<Speaker>()).ThrowsForAnyArgs(new Exception("Test Error"));
        }

        #endregion


        #region Then
        public void ThenSpeakerIsSaved()
        {
            _speakerRepository.Received(1).SaveSpeaker(_speaker);
            Assert.AreEqual(123, _registerResponse._speakerId);
        }

        public void ThenRegisterThrowsError()
        {
            Assert.Throws<Exception>(() => _speaker.Register(_speakerRepository));
        }

        public void ThenErrorsAreReturned(List<RegisterError> errors)
        {
            Assert.AreEqual(_registerResponse._errorList, errors);
        }

        public void ThenRegistrationFeeIsUpdated(int exp)
        {
            if (exp <= 1)
            {
                Assert.AreEqual(_speaker.RegistrationFeeInPounds, 500);
            }
            else if (exp >= 2 && exp <= 3)
            {
                Assert.AreEqual(_speaker.RegistrationFeeInPounds, 250);
            }
            else if (exp >= 4 && exp <= 5)
            {
                Assert.AreEqual(_speaker.RegistrationFeeInPounds, 100);
            }
            else if (exp >= 6 && exp <= 9)
            {
                Assert.AreEqual(_speaker.RegistrationFeeInPounds, 50);
            }
            else
            {
                Assert.AreEqual(_speaker.RegistrationFeeInPounds, 0);
            }
        }
        #endregion

    }
}