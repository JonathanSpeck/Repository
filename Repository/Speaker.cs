using System;
using System.Collections.Generic;
using System.Linq;

namespace Repository
{
	/// <summary>
	/// Represents a single speaker
	/// </summary>
	public class Speaker
	{
		public string FirstName { get; set; }
		public string LastName { get; set; }
		public string Email { get; set; }
		public int? Exp { get; set; }
		public bool HasBlog { get; set; }
		public string BlogURL { get; set; }
		public WebBrowser Browser { get; set; }
		public List<string> Certifications { get; set; }
		public string Employer { get; set; }
		public int RegistrationFeeInPounds { get; set; }
		public List<Session> Sessions { get; set; }

        private static IReadOnlyList<string> OldTech = new List<string>() { "Cobol", "Punch Cards", "Commodore", "VBScript" };
        private static IReadOnlyList<string> Domains = new List<string>() { "aol.com", "prodigy.com", "compuserve.com" };
        private static IReadOnlyList<string> Employers = new List<string>() { "Pluralsight", "Microsoft", "Google" };

        /// <summary>
        /// Register a speaker
        /// Params 
        /// IRepository: the repository to save the speaker to
        /// </summary>
        /// <returns>
        /// RegisterResponse(speakerID) on success
        /// or
        /// RegisterResponse(List<RegisterError>) list of errors that occured when attempting to register speaker
        /// </returns>
        public RegisterResponse Register(IRepository repository) {

			int? speakerId = null;

            var modelErrors = ValidateSpeakerModel();
            if (modelErrors.Any())
            {
                return new RegisterResponse(modelErrors);
            }

            var speakerCredentialErrors = CheckSpeakerCredentials();
            if (speakerCredentialErrors.Any())
            {
                return new RegisterResponse(speakerCredentialErrors);
            }

            UpdateRegistrationFee();

            try
            {
                speakerId = repository.SaveSpeaker(this);
            }
            catch (Exception e)
            {
                throw new Exception("Failed to save speaker to the database, Exception: " + e);
            }

            return new RegisterResponse((int)speakerId);
		}
        private List<RegisterError> ValidateSpeakerModel()
        {
            List<RegisterError> errors = new List<RegisterError>();

            if (String.IsNullOrEmpty(FirstName))
            {
                errors.Add(RegisterError.FirstNameRequired);
            }

            if (String.IsNullOrEmpty(LastName))
            {
                errors.Add(RegisterError.LastNameRequired);
            }

            if (String.IsNullOrEmpty(Email))
            {
                errors.Add(RegisterError.EmailRequired);
            }

            if (Sessions.Count() == 0)
            {
                errors.Add(RegisterError.NoSessionsProvided);
            }


            return errors;
        }
        private List<RegisterError> CheckSpeakerCredentials()
        {
            List<RegisterError> errors = new List<RegisterError>();

            string emailDomain = Email.Split('@').Last();
            bool speakerMeetsStandard = false;
            bool hasApprovedSession = false;

            speakerMeetsStandard = Exp > 10 
                || HasBlog
                || Certifications.Count() > 3 
                || Employers.Contains(Employer)
                || (!Domains.Contains(emailDomain) && (!(Browser.Name == WebBrowser.BrowserName.InternetExplorer && Browser.MajorVersion < 9)));

            if (!speakerMeetsStandard)
            {
                errors.Add(RegisterError.SpeakerDoesNotMeetStandards);
            }

            foreach (var session in Sessions)
            {
                if (OldTech.Any(tech => session.Title.Contains(tech) || session.Description.Contains(tech)))
                {
                    session.Approved = false;
                }
                else
                {
                    session.Approved = true;
                    hasApprovedSession = true;
                }
            }

            if (!hasApprovedSession)
            {
                errors.Add(RegisterError.NoSessionsApproved);
            }

            return errors;
        }

        private void UpdateRegistrationFee()
        {
            //Calculate the registration fee. 
            //More experienced speakers pay a lower fee.
            if (Exp <= 1)
            {
                RegistrationFeeInPounds = 500;
            }
            else if (Exp >= 2 && Exp <= 3)
            {
                RegistrationFeeInPounds = 250;
            }
            else if (Exp >= 4 && Exp <= 5)
            {
                RegistrationFeeInPounds = 100;
            }
            else if (Exp >= 6 && Exp <= 9)
            {
                RegistrationFeeInPounds = 50;
            }
            else
            {
                RegistrationFeeInPounds = 0;
            }
        }
    }
}